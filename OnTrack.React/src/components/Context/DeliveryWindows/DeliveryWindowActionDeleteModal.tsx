import React, { forwardRef, useImperativeHandle, useState, useEffect } from "react";
import {
    Dialog,
    DialogBody,
    DialogSurface,
    DialogTitle,
    DialogContent,
    DialogActions,
    DialogTrigger,
    Button,
    MessageBar,
    MessageBarBody,
    MessageBarTitle,
    Text,
    Title3,
    MessageBarActions,
    Checkbox,
    Spinner,

} from "@fluentui/react-components";
import { Warning20Filled } from "@fluentui/react-icons";
import DestructiveButton from "components/UtilsComponents/DestructiveButton";
import { ApiResponse, DeliveryWindow } from "types";
import utils from "utils/Utils";
import api from "services/api";
import { useMutation, useQuery } from "@tanstack/react-query";
import { queryClient } from "services/queryClient";

interface DeleteModalProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    id: number | null;
    onDelete: () => void;
}

interface DeleteModalRef {
    delete: () => Promise<{ success: boolean; message?: string; data?: any }>;
}

const DeliveryWindowActionDeleteModal = forwardRef<DeleteModalRef, DeleteModalProps>(
    ({ open, onOpenChange, id, onDelete }, ref) => {

        const [error, setError] = useState<string | null>(null);
        const [isBusy, setIsBusy] = useState<boolean>(false);
        const [confirmDelete, setConfirmDelete] = useState<boolean>(false);

        const {
            refetch: fetchDeliveryWindow,
            data: deliveryWindow,
            isFetching: fetching,
            error: fetchDeliveryWindowError,
            isStale: isDeliveryWindowQueryStale } = useQuery<DeliveryWindow>({
                queryKey: ['getDeliveryWindowById', id],
                queryFn: async ({ signal }) => {
                    try {
                        if (!id) throw new Error('ID is required to fetch delivery window data');

                        const response = await api.get(`/deliverywindows/${id}`, { signal });
                        const deliveryWindow: DeliveryWindow = response.data.data;
                        return deliveryWindow;
                    }
                    catch (error: any) {
                        throw new Error(utils.getOrFallback(() => error.response.data.message, "Erro ao buscar dados da rota"));
                    }
                },
                enabled: !!id && open,
                staleTime: 1000 * 60 * 5,
                retry: false,
            });

        const { mutateAsync: deleteDeliveryWindow, isPending: deleting, error: deleteError, reset: resetDelete } = useMutation({
            mutationFn: async () => {
                try {
                    const response = await api.delete(`/deliverywindows/${id}`);
                    return response.data;
                }
                catch (error: any) {
                    throw new Error(utils.getOrFallback(() => error.response.data.message, "Erro ao excluir rota"));
                }
            },
            retry: false,
        });

        useEffect(() => {
            if (fetchDeliveryWindowError) {
                setError(fetchDeliveryWindowError.message || 'Erro ao buscar rota');
            } else if (deleteError) {
                setError(deleteError.message || 'Erro ao excluir rota');
            }
        }, [fetchDeliveryWindowError, deleteError, setError]);

        useEffect(() => {
            setIsBusy(fetching || deleting);
        }, [fetching, deleting]);

        useEffect(() => {
            if (deliveryWindow?.status === "InProgress") {
                setConfirmDelete(false);
            }
            else {
                setConfirmDelete(true);
            }
        }, [deliveryWindow, open]);

        useEffect(() => {
            if (!open) {
                if (!id) {
                    resetDelete();
                    setError(null);
                }
                return;
            }

            // Se o ID for fornecido e a rota for nula ou a consulta estiver obsoleta, buscar os dados da rota
            if (id && ((!deliveryWindow || isDeliveryWindowQueryStale))) {
                fetchDeliveryWindow();
            }

            return () => {
                queryClient.cancelQueries({
                    queryKey: ['getDeliveryWindowById', id]
                });
            }
        }, [id, open, resetDelete, setError]);

        useImperativeHandle(ref, () => ({
            delete: async () => {
                try {
                    await deleteDeliveryWindow();

                    queryClient.removeQueries({
                        queryKey: ['getDeliveryWindowById', id],
                        stale: true
                    });

                    queryClient.resetQueries({
                        queryKey: ['getDeliveryWindowById', id],
                        exact: true
                    });

                    return {
                        success: true,
                        message: "Rota excluída com sucesso!",
                        data: { id }
                    };
                } catch (error: any) {
                    return {
                        success: false,
                        message: utils.getOrFallback(() => error.response.data.message, "Não foi possível processar a sua solicitação")
                    };
                }
            }
        }));

        return (
            <Dialog
                open={open}
                modalType={deleting ? "alert" : "modal"}
                onOpenChange={(_, data) => onOpenChange(data.open)}>
                <DialogSurface>
                    <DialogBody>
                        <DialogTitle>
                            <div
                                style={{
                                    display: "flex",
                                    alignItems: "center",
                                    flexDirection: "row",
                                    gap: "8px"
                                }}>
                                <div style={{
                                    display: "flex",
                                    alignItems: "center",
                                    justifyContent: "center",
                                    padding: "6px",
                                    borderRadius: "50%",
                                    backgroundColor: "#f8d7da",
                                    color: "#721c24"
                                }}>
                                    <Warning20Filled />
                                </div>
                                <Title3>Exclusão de rota</Title3>
                            </div>
                        </DialogTitle>

                        <DialogContent>
                            {isBusy ? (
                                <div style={{ display: "flex", justifyContent: "center", padding: "20px" }}>
                                    <Spinner label="Carregando..." />
                                </div>
                            ) : deliveryWindow ? (
                                <div
                                    style={{
                                        display: "flex",
                                        flexDirection: "column",
                                        gap: "8px"
                                    }}>
                                    <Text>
                                        Você tem certeza de que deseja excluir a rota <strong>#{deliveryWindow.deliveryWindowId} - {deliveryWindow.description}</strong>?
                                        Nenhum pedido associado a esta rota será excluído.
                                    </Text>

                                    {deliveryWindow.status === "InProgress" && (
                                        <MessageBar intent="warning">
                                            <MessageBarBody>
                                                <MessageBarTitle>Esta rota está em progresso.</MessageBarTitle>
                                                Excluir uma rota em progresso pode causar inconsistências nos pedidos associados
                                            </MessageBarBody>
                                            <MessageBarActions>
                                                <Checkbox checked={confirmDelete} onChange={(e) => setConfirmDelete(e.target.checked)} label={'Continuar com a exclusão'} />
                                            </MessageBarActions>
                                        </MessageBar>
                                    )}
                                </div>
                            ) : (
                                <Text>Carregando informações da rota...</Text>
                            )}

                            {error && (
                                <MessageBar intent="error" style={{ marginTop: '16px' }}>
                                    <MessageBarBody>
                                        <MessageBarTitle>Algo deu errado</MessageBarTitle>
                                        {" "}
                                        {error}
                                    </MessageBarBody>
                                </MessageBar>
                            )}
                        </DialogContent>

                        <DialogActions>

                            <DialogTrigger action="close" disableButtonEnhancement>
                                <Button appearance="secondary" disabled={deleting}>
                                    Cancelar
                                </Button>
                            </DialogTrigger>

                            <DestructiveButton
                                disabled={deleting || !deleteDeliveryWindow}
                                onClick={onDelete}
                            >
                                {deleting ? "Excluindo..." : `Excluir empresa`}
                            </DestructiveButton>

                        </DialogActions>
                    </DialogBody>
                </DialogSurface>
            </Dialog>
        );
    });

export default DeliveryWindowActionDeleteModal;
