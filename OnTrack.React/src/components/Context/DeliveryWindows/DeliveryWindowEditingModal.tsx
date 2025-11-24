import React, { forwardRef, useImperativeHandle, useState, useEffect } from "react";
import {
    Avatar,
    Dialog,
    DialogBody,
    DialogSurface,
    DialogTitle,
    DialogContent,
    DialogActions,
    Button,
    Field,
    Input,
    MessageBar,
    MessageBarBody,
    MessageBarTitle,
    Menu,
    MenuTrigger,
    MenuButton,
    MenuPopover,
    MenuList,
    MenuGroup,
    MenuItemRadio,
    MenuGroupHeader,
    Spinner,
} from "@fluentui/react-components";
import api from "services/api";
import { Controller, useForm } from "react-hook-form";
import { ApiResponse, DeliveryWindow, User } from "types";
import { useMutation, useQuery } from "@tanstack/react-query";
import utils from "utils/Utils";
import { queryClient } from "services/queryClient";

interface EditDeliveryWindowData {
    deliveryWindowId: number;
    description: string;
    courier?: User;
}

interface EditingModalProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    id: number | null;
    onSave: () => void;
}

interface EditingModalRef {
    save: () => Promise<{ success: boolean; message?: string; data?: any }>;
}

const DeliveryWindowEditingModal = forwardRef<EditingModalRef, EditingModalProps>(
    ({ open, onOpenChange, id, onSave }, ref) => {

        const [error, setError] = useState<string | null>(null);
        const [isBusy, setIsBusy] = useState<boolean>(false);

        const {
            control,
            getValues,
            watch,
            handleSubmit,
            setValue,
            reset: resetForm,
            formState: { errors, isValid } }
            = useForm<EditDeliveryWindowData>({
                defaultValues: {
                    deliveryWindowId: id ?? 0,
                    description: '',
                    courier: {
                        username: '',
                        name: 'Nenhum',
                    },
                },
                mode: 'onBlur',
                reValidateMode: 'onBlur',
            });


        const {
            refetch: fetchDeliveryWindowData,
            data: deliveryWindow,
            isFetching: fetching,
            error: fetchDeliveryWindowError,
            isStale: isDeliveryWindowQueryStale,
        } = useQuery<DeliveryWindow>({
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

        const {
            refetch: fetchCourierData,
            data: couriers,
            isFetching: fetchingCouriers,
            error: fetchCouriersError,
            isStale: isCouriersQueryStale
        } = useQuery<User[]>({
            queryKey: ['getCouriers'],
            queryFn: async ({ signal }) => {
                const params = {
                    type: 'courier',
                    offset: 0,
                    limit: 10000,
                    status: 'active',
                };
                try {
                    const response = await api.get<ApiResponse<User[]>>(`/users`, {
                        params,
                        signal
                    });
                    return response.data.data;
                }
                catch (error: any) {
                    throw new Error(utils.getOrFallback(() => error.response.data.message, "Erro ao buscar entregadores"));
                }
            },
            enabled: !!id && open,
            staleTime: 1000 * 60 * 5,
            retry(failureCount, error) {
                return false;
            },
        });

        const {
            mutateAsync: submitDataMutation,
            isPending: submitting,
            error: submitError,
        } = useMutation({
            mutationFn: async (data: any) => {
                try {
                    let response;
                    if (id) {
                        response = await api.patch<ApiResponse<DeliveryWindow>>(`/deliverywindows/${id}`, data);
                    } else {
                        response = await api.post<ApiResponse<DeliveryWindow>>('/deliverywindows', data);
                    }
                    return response.data;
                }
                catch (error: any) {
                    throw new Error(utils.getOrFallback(() => error.response.data.message, "Erro ao salvar rota"));
                }
            },
            retry: false,
        });

        useEffect(() => {
            if (deliveryWindow) {
                setValue('deliveryWindowId', deliveryWindow.deliveryWindowId, { shouldValidate: true });
                setValue('description', deliveryWindow.description, { shouldValidate: true });
                if (deliveryWindow.courier) {
                    setValue('courier', deliveryWindow.courier, { shouldValidate: true });
                } else {
                    setValue('courier', undefined);
                }
            }
            else {
                resetForm();
            }
        }, [deliveryWindow]);

        useEffect(() => {
            if (fetchDeliveryWindowError)
                setError(fetchDeliveryWindowError.message || 'Erro ao buscar dados da rota');
            else if (fetchCouriersError)
                setError(fetchCouriersError.message || 'Erro ao buscar entregadores');
            else if (submitError)
                setError(submitError.message || 'Erro ao salvar rota');
            else
                setError(null);
        }, [fetchDeliveryWindowError, fetchCouriersError, submitError, setError]);

        useEffect(() => {
            setIsBusy(fetching || fetchingCouriers || submitting);
        }, [fetching, fetchingCouriers, submitting]);


        useEffect(() => {
            if (!open) {
                setError(null);
                return;
            }
            // Se o ID for fornecido e a rota for nula ou a consulta estiver obsoleta, buscar os dados da rota
            if (id && ((!deliveryWindow || isDeliveryWindowQueryStale))) {
                fetchDeliveryWindowData();
            }
            // Se a consulta de entregadores estiver obsoleta ou os dados não estiverem carregados, buscar os entregadores
            if (isCouriersQueryStale || !couriers)
                fetchCourierData();

            // Cancela as queries em mudanças de estado
            return () => {
                queryClient.cancelQueries({
                    queryKey: ['getDeliveryWindowById', id]
                });

                queryClient.cancelQueries({
                    queryKey: ['getCouriers', id]
                });
            };

        }, [id, open, setError, fetchDeliveryWindowData, fetchCourierData]);

        useImperativeHandle(ref, () => ({
            save: async () => {
                try {
                    const data: any = getValues();
                    data.courierUsername = data.courier?.username;
                    const response = await submitDataMutation(data);

                    //reset queries to avoid caching issues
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
                        message: id ? "Rota atualizada com sucesso!" : "Rota criada com sucesso!",
                        data: response.data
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
                onOpenChange={(_, data) => onOpenChange(data.open)}
                modalType={submitting ? "alert" : "modal"}>
                <DialogSurface>
                    <form onSubmit={handleSubmit(onSave)}>
                        <DialogBody>
                            <DialogTitle>{id ? `Editar rota ${id}` : "Nova rota"}</DialogTitle>

                            <DialogContent>
                                {isBusy ? (
                                    <div style={{ display: "flex", justifyContent: "center", padding: "20px" }}>
                                        <Spinner label="Carregando..." />
                                    </div>
                                ) : (
                                    <div style={{
                                        display: 'grid',
                                        gap: '6px'
                                    }}>
                                        <Controller
                                            name="description"
                                            control={control}
                                            rules={{
                                                required: "O nome da rota é obrigatório.",
                                                minLength: {
                                                    value: 3,
                                                    message: "O nome da rota deve ter pelo menos 3 caracteres."
                                                },
                                                validate: (value) => value.trim().length > 2
                                            }}
                                            render={({ field, fieldState: { error } }) =>
                                                <Field
                                                    required
                                                    label="Nome da rota"
                                                    validationMessage={error?.message}
                                                >
                                                    <Input
                                                        placeholder='Escreva um nome para a rota'
                                                        {...field}
                                                    />
                                                </Field>}
                                        />

                                        <Field label={'Entregador'}>
                                            {couriers && (
                                                <Menu positioning={{
                                                    align: 'center',
                                                    position: 'below',
                                                }}
                                                    checkedValues={{
                                                        courierRadioGroup: [watch('courier.username')]
                                                    }}
                                                    onCheckedValueChange={(_, data) => {
                                                        if (data.name === 'courierRadioGroup') {
                                                            const selectedCourier = couriers.find(c => c.username === data.checkedItems[0]);
                                                            if (selectedCourier) {
                                                                setValue('courier.name', selectedCourier.name);
                                                                setValue('courier.username', selectedCourier.username);
                                                            }
                                                            else {

                                                                setValue('courier.name', 'Nenhum');
                                                                setValue('courier.username', '');
                                                            }
                                                        }
                                                    }}
                                                >
                                                    <MenuTrigger disableButtonEnhancement>
                                                        <MenuButton
                                                            appearance="secondary"
                                                            icon={watch('courier.username') && <Avatar size={20} color="colorful" name={watch('courier.name')} />}
                                                        >
                                                            {watch('courier.name')}</MenuButton>
                                                    </MenuTrigger>

                                                    <MenuPopover>
                                                        <MenuList>
                                                            <MenuItemRadio

                                                                name="courierRadioGroup"
                                                                value=""
                                                            >Nenhum</MenuItemRadio>
                                                            <MenuGroup>
                                                                <MenuGroupHeader>Entregadores</MenuGroupHeader>


                                                                {couriers.map((courier) => (
                                                                    <MenuItemRadio
                                                                        icon={<Avatar size={20}
                                                                            color="colorful"
                                                                            name={courier.name} />}
                                                                        key={courier.username}
                                                                        name="courierRadioGroup"
                                                                        value={courier.username}>{courier.name}</MenuItemRadio>
                                                                ))}
                                                            </MenuGroup>
                                                        </MenuList>
                                                    </MenuPopover>
                                                </Menu>
                                            )}
                                        </Field>
                                    </div>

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
                                <Button
                                    disabled={submitting}
                                    appearance="secondary"
                                    onClick={() => onOpenChange(false)}>
                                    Cancelar
                                </Button>
                                <Button
                                    appearance="primary"
                                    onClick={onSave}
                                    disabled={isBusy || !isValid}
                                >
                                    Salvar
                                </Button>
                            </DialogActions>
                        </DialogBody>
                    </form>
                </DialogSurface>
            </Dialog>
        );
    });

export default DeliveryWindowEditingModal;
