import { useMutation, useQuery } from '@tanstack/react-query';
import { useAppDispatch, useAppSelector } from 'services/hooks/useAppDispatch';
import api from 'services/api';
import {
    AvailableDeliveryWindow,
    AvailableShipment,
    populateDeliveryManagementData,
    updateShipmentDeliveryWindow
} from 'services/slices/deliveryWindowManagementSlice';
import { ApiResponse, ShipmentType } from 'types';
import { useCallback, useRef } from 'react';
import { useToast } from 'components/export';

interface AvailableAssignmentsResponse {
    shipments: AvailableShipment[];
    deliveryWindows: AvailableDeliveryWindow[];
}

interface MutationContext<T> {
    toastId: string;
    data: T;
}

interface ShipmentAssignment {
    orderId: number;
    type: ShipmentType;
    newDeliveryWindowId: number | null;
    oldDeliveryWindowId: number | null;
}

export function useDeliveryWindowAssignmentsState() {
    const dispatch = useAppDispatch();

    const { showToast, updateToast } = useToast();

    const pendingChanges = useRef<Map<string, ShipmentAssignment>>(new Map());
    const originalState = useRef<Map<string, number | null>>(new Map());

    const availableDeliveryWindows = useAppSelector(state => state.deliveryWindowManager.availableDeliveryWindows);
    const unassignedShipments = useAppSelector(state => state.deliveryWindowManager.unassignedShipments);

    function groupShipmentsByWindowId(shipments: AvailableShipment[]): Map<number | null, AvailableShipment[]> {
        const grouped = new Map<number | null, AvailableShipment[]>();
        for (const shipment of shipments) {
            const id = shipment.deliveryWindowId;
            if (!grouped.has(id)) {
                grouped.set(id, []);
            }
            grouped.get(id)!.push(shipment);
        }
        return grouped;
    }

    function mapDeliveryWindows(
        rawWindows: AvailableDeliveryWindow[],
        shipmentMap: Map<number | null, AvailableShipment[]>
    ): AvailableDeliveryWindow[] {
        return rawWindows.map(dw => ({
            ...dw,
            shipments: shipmentMap.get(dw.deliveryWindowId) ?? []
        }));
    }

    const availableAssignmentsQuery = useQuery({
        refetchOnWindowFocus: false,
        staleTime: 1000 * 60,
        queryKey: ['availableAssignments'],
        retry(failureCount, _) {
            return failureCount < 3;
        },
        queryFn: async (): Promise<AvailableAssignmentsResponse> => {
            try {
                const content = (await api.get<ApiResponse<AvailableAssignmentsResponse>>('/shipments/available-assignments')).data;

                if (!content?.data?.shipments || !content?.data?.deliveryWindows) {
                    throw new Error('Dados incompletos na resposta da API.');
                }

                const shipments = content.data.shipments.map(s => ({
                    ...s,
                    deliveryWindowId: s.deliveryWindowId ?? null
                }));

                const assignedShipments = shipments.filter(s => s.deliveryWindowId !== null && s.deliveryWindowId !== undefined);
                const unassigned = shipments.filter(s => s.deliveryWindowId === null || s.deliveryWindowId === undefined);

                const groupedShipments = groupShipmentsByWindowId(assignedShipments);
                const deliveryWindows = mapDeliveryWindows(content.data.deliveryWindows, groupedShipments);

                dispatch(populateDeliveryManagementData({
                    availableDeliveryWindows: deliveryWindows,
                    unassignedShipments: unassigned,
                }));

                return content.data;
            } catch (error: any) {
                if (error?.response) {
                    throw error;
                } else {
                    throw new Error('Não foi possível carregar os dados. Tente novamente mais tarde.');
                }
            }
        }
    });
    const updateShipmentsAssignmentsMutation = useMutation({
        mutationFn: async ({ toastId, data }: MutationContext<ShipmentAssignment[]>) => {
            if (data.length === 0) return;

            const payload = data.map(assignment => ({
                deliveryWindowId: assignment.newDeliveryWindowId,
                shipments: [
                    {
                        orderId: assignment.orderId,
                        type: assignment.type
                    }
                ]
            }));

            showToast({
                toastId: toastId,
                title: "Confirmando alterações",
                subtitle: "As alterações estão sendo processadas.",
                intent: "info",
                timeout: -1,
            });

            const endPoint: string = '/shipments/assign';
            const response = await api.post(endPoint, payload);

            if (response.data.data.assignedFailureCount > 0) {
                updateToast({
                    toastId: toastId,
                    title: "Não foi possível confirmar todas as alterações",
                    subtitle: `Falha ao atribuir ${response.data.data.assignedFailureCount} entregas.`,
                    intent: "warning",
                    timeout: 5000
                });
            } else {
                updateToast({
                    toastId: toastId,
                    title: "Alterações confirmadas",
                    subtitle: `Foram atribuídas ${response.data.data.assignedSuccessCount} entrega(s) com sucesso.`,
                    intent: "success",
                    timeout: 5000
                });
            }

        },
        onError: (_, variables) => {
            updateToast({
                toastId: variables.toastId,
                title: "Erro ao confirmar alterações",
                subtitle: "As alterações foram revertidas.",
                intent: "error",
                timeout: 5000,
                closeable: true
            });
            variables.data.forEach(assignment => {
                dispatch(updateShipmentDeliveryWindow({
                    newDeliveryWindowId: assignment.oldDeliveryWindowId,
                    orderId: assignment.orderId,
                    type: assignment.type,
                }));
            });
        }
    });

    const getShipmentKey = useCallback((orderId: number, type: ShipmentType): string => {
        return `${orderId}-${type}`;
    }, []);

    const initializeOriginalState = useCallback(() => {
        originalState.current.clear();

        availableDeliveryWindows.forEach(window => {
            window.shipments.forEach(shipment => {
                const key = getShipmentKey(shipment.orderId, shipment.type);
                originalState.current.set(key, window.deliveryWindowId);
            });
        });

        unassignedShipments.forEach(shipment => {
            const key = getShipmentKey(shipment.orderId, shipment.type);
            originalState.current.set(key, null);
        });
    }, [availableDeliveryWindows, unassignedShipments, getShipmentKey]);

    const findCurrentWindowId = useCallback((orderId: number, type: ShipmentType): number | null => {
        for (const window of availableDeliveryWindows) {
            const shipment = window.shipments.find(s => s.orderId === orderId && s.type === type);
            if (shipment) {
                return window.deliveryWindowId;
            }
        }
        return null;
    }, [availableDeliveryWindows, unassignedShipments]);

    const isValidChange = useCallback((
        orderId: number,
        type: ShipmentType,
        newWindowId: number | null
    ): boolean => {
        const shipmentKey = getShipmentKey(orderId, type);

        if (originalState.current.size === 0) {
            initializeOriginalState();
        }
        const originalWindowId = originalState.current.get(shipmentKey);
        const currentWindowId = findCurrentWindowId(orderId, type);

        if (currentWindowId === newWindowId) {
            // Ele quer retornar para o estado original
            pendingChanges.current.delete(shipmentKey);
            return true; // É uma alteração válida que remove a pendência            
        }

        const existingChange = pendingChanges.current.get(shipmentKey);

        if (existingChange) {
            // Se estiver voltando para o estado original, remova a alteração pendente
            if (existingChange.oldDeliveryWindowId === newWindowId) {
                pendingChanges.current.delete(shipmentKey);
                return true; // É uma alteração válida que remove a pendência
            }

            // Se estiver voltando ao estado original (comparando com originalWindowId)
            if (originalWindowId === newWindowId) {
                pendingChanges.current.delete(shipmentKey);
                return true; // É uma alteração válida que remove a pendência
            }

            // Se estiver indo para um novo destino, atualize a alteração            
            existingChange.newDeliveryWindowId = newWindowId;
            return true;
        }

        // Se estiver voltando ao estado original diretamente, não adiciona à lista de pendências
        if (originalWindowId === newWindowId) {
            return true;
        }

        return true;
    }, [getShipmentKey, initializeOriginalState, findCurrentWindowId]);

    const assignShipmentToWindow = useCallback((
        orderId: number,
        type: ShipmentType,
        newDeliveryWindowId: number | null
    ) => {
        const currentWindowId = findCurrentWindowId(orderId, type);

        if (!isValidChange(orderId, type, newDeliveryWindowId)) {
            return false;
        }

        const shipmentKey = getShipmentKey(orderId, type);
        const originalWindowId = originalState.current.get(shipmentKey);

        // Se estiver voltando ao estado original, não precisamos adicionar
        // à lista de pendências, apenas atualizar o Redux
        if (originalWindowId === newDeliveryWindowId) {
            pendingChanges.current.delete(shipmentKey);
        } else {
            // Caso contrário, adicione à lista de pendências
            const assignment: ShipmentAssignment = {
                orderId,
                type,
                newDeliveryWindowId,
                oldDeliveryWindowId: currentWindowId
            };

            pendingChanges.current.set(shipmentKey, assignment);
        }

        // Sempre atualiza o Redux
        dispatch(updateShipmentDeliveryWindow({
            newDeliveryWindowId: newDeliveryWindowId,
            orderId,
            type,
        }));

        return true;
    }, [dispatch, findCurrentWindowId, isValidChange]);

    const discardChanges = useCallback(() => {
        if (pendingChanges.current.size === 0) {
            return;
        }

        // Convertemos os valores do Map em um array e revertemos para processar na ordem inversa
        [...pendingChanges.current.values()].reverse().forEach(assignment => {
            dispatch(updateShipmentDeliveryWindow({
                newDeliveryWindowId: assignment.oldDeliveryWindowId,
                orderId: assignment.orderId,
                type: assignment.type,
            }));
        });

        pendingChanges.current.clear();

        showToast({
            title: "Alterações descartadas",
            content: "Todas as alterações pendentes foram revertidas.",
            intent: "info",
            timeout: 3000,
            closeable: true
        });
    }, [dispatch]);

    const commitChanges = useCallback(async () => {
        if (!pendingChanges.current || pendingChanges.current.size === 0) {
            return { success: true, message: 'Nenhuma alteração para confirmar.' };
        }

        try {
            const changesToCommit = [...pendingChanges.current.values()];
            await updateShipmentsAssignmentsMutation.mutateAsync({
                toastId: Math.random().toString(36).slice(2, 11),
                data: changesToCommit
            });

            pendingChanges.current.clear();
            initializeOriginalState();

            return {
                success: true,
                message: `${changesToCommit.length} alterações confirmadas com sucesso.`
            };
        } catch (error) {
            return {
                success: false,
                error,
                message: 'Erro ao confirmar alterações. As alterações foram revertidas.'
            };
        }
    }, [updateShipmentsAssignmentsMutation, initializeOriginalState]);

    const hasPendingChanges = useCallback(() => {
        return pendingChanges.current.size > 0;
    }, []);

    const getPendingChangesCount = useCallback(() => {
        return pendingChanges.current.size;
    }, []);

    const refresh = useCallback(async (commitPendingChanges: boolean = false) => {
        if (commitPendingChanges && pendingChanges.current.size > 0) {
            const commitResult = await commitChanges();
            if (!commitResult.success) {
                return commitResult;
            }
        }

        const result = await availableAssignmentsQuery.refetch();
        initializeOriginalState();
        return result;
    }, [availableAssignmentsQuery, initializeOriginalState]);

    if (originalState.current.size === 0 &&
        (availableDeliveryWindows.length > 0 || unassignedShipments.length > 0)) {
        initializeOriginalState();
    }

    return {
        availableDeliveryWindows,
        unassignedShipments,
        isLoading: availableAssignmentsQuery.isLoading,
        isError: availableAssignmentsQuery.isError,
        error: availableAssignmentsQuery.error,

        assignShipmentToWindow,
        commitChanges,
        commitingChanges: updateShipmentsAssignmentsMutation.isPending,
        discardChanges,
        hasPendingChanges,
        getPendingChangesCount,
        refresh
    };
}
