import React, {
    useState,
    useEffect,
    forwardRef,
    useImperativeHandle
} from "react";
import {
    Dialog,
    DialogSurface,
    DialogBody,
    DialogTitle,
    DialogContent,
    DialogActions,
    Button,
    MessageBar,
    MessageBarBody,
    Spinner,
    Tab,
    TabList,
    Caption1,
    Subtitle1,
    Input,
    Field,
    RadioGroup,
    Radio,
    MessageBarTitle,
} from '@fluentui/react-components';
import { Collapse } from '@fluentui/react-motion-components-preview';
import { useMutation, useQuery } from "@tanstack/react-query";
import api from "services/api";
import { Address, ApiResponse, User, UserType } from "types";
import { Controller, useForm } from "react-hook-form";
import { queryClient } from "services/queryClient";
import { AddressForm } from "components/export";
import utils from "utils/Utils";

interface EditUserData {
    name: string;
    username: string;
    email: string;
    phone: string;
    type: UserType;
    address: Address;
}

interface UserEditingModalProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    username: string | null;
    onSave: () => void;
}

interface UserEditingModalRef {
    save: () => Promise<{ success: boolean; data?: User; message?: string }>
}

const userTypesArray = Object.keys(utils.userTypeMap).filter(item => item != "Root");

const UserEditingModal = forwardRef<UserEditingModalRef, UserEditingModalProps>(
    ({ open, onOpenChange, username, onSave }, ref) => {

        const [error, setError] = useState<string | null>(null);
        const [selectedTab, setSelectedTab] = useState<any>('basic');
        const [isBusy, setIsBusy] = useState(false);

        const {
            control,
            getValues,
            setValue,
            handleSubmit,
            reset: resetForm,
            formState: { errors, isValid }
        } = useForm<EditUserData>({
            defaultValues: {
                name: "",
                username: "",
                email: "",
                phone: "",
                type: "Operator",
                address: {
                    city: "",
                    state: "",
                    complement: "",
                    street: "",
                    number: "",
                    district: "",
                    latitude: null,
                    longitude: null,
                    postalCode: "",
                    reference: "",
                }
            },
            mode: "onBlur",
            reValidateMode: "onBlur"
        });

        const {
            refetch: fetchUserData,
            data: user,
            isFetching: fetching,
            error: fetchError,
            isStale: isUserQueryStale,
        } = useQuery({

            queryKey: ["getUserByUsername", username],
            queryFn: async ({ signal }) => {
                try {
                    if (!username) return null;

                    const response = await api.get<ApiResponse<User>>(`/users/${username}`, { signal });
                    const user = response.data.data;
                    return user;
                } catch (error: any) {
                    throw new Error(error.response?.data?.message || "Erro ao buscar dados do usuário");
                }
            },
            enabled: !!username && open,
            staleTime: 1000 * 60 * 5,
            retry: false,
        });

        const { mutateAsync: submitDataMutation, isPending: submitting, error: submitError } = useMutation<ApiResponse<User>, Error, EditUserData>({
            mutationFn: async (data) => {
                try {
                    let response;
                    if (username) {
                        response = await api.patch<ApiResponse<User>>(`/users/${username}`, data);
                    } else {
                        response = await api.post<ApiResponse<User>>("/users", data);
                    }
                    return response.data;
                } catch (error: any) {
                    throw new Error(error.response?.data?.message || "Erro ao salvar usuário");
                }
            }
        });

        useEffect(() => {
            if (user) {
                setValue("name", user.name || "");
                setValue("username", user.username || "");
                setValue("email", user.email || "");
                setValue("phone", utils.formatPhoneNumber(user.phone || ""));
                setValue("type", user.type);
                setValue('address', user.address || {
                    street: '',
                    number: '',
                    district: '',
                    city: '',
                    state: '',
                    complement: '',
                    latitude: null,
                    longitude: null,
                    postalCode: '',
                    reference: '',
                });
            }
        }, [user, open]);

        useEffect(() => {
            if (fetchError)
                setError(fetchError.message || "Erro ao buscar dados do usuário.");
            else if (submitError)
                setError(submitError.message || "Erro ao salvar dados do usuário.");
            else
                setError(null);
        }, [fetchError, submitError]);

        useEffect(() => {
            setIsBusy(fetching || submitting);
        });

        useEffect(() => {
            if (!open) {
                resetForm();
                setSelectedTab('basic');
                return;
            }
            if (username && ((!user || isUserQueryStale))) {
                fetchUserData();
            }

            return () => {
                queryClient.cancelQueries({
                    queryKey: ["getUserByUsername", username]
                });
            }
        }, [open, username, fetchUserData, resetForm]);

        useImperativeHandle(ref, () => ({
            save: async () => {
                try {
                    const data = {
                        ...getValues(),
                        phone: getValues("phone").replace(/\D/g, '') // Remove non-numeric characters
                    }

                    await submitDataMutation(data);

                    queryClient.removeQueries({
                        queryKey: ['getUserByUsername', username],
                        stale: true
                    });

                    queryClient.resetQueries({
                        queryKey: ['getUserByUsername', username],
                        exact: true
                    });

                    return {
                        success: true,
                        message: username ? "Usuário atualizado com sucesso." : "Usuário criado com sucesso.",
                    };
                } catch (error: any) {
                    return {
                        success: false,
                        message: error.response?.data?.message || 'Erro ao salvar empresa',
                    }
                }
            }
        }));

        const BasicInfoTab = () => (
            <div style={{ display: 'flex', flexDirection: 'column', gap: '4px' }}>
                <Controller
                    name="name"
                    control={control}
                    rules={{
                        required: "Nome é obrigatório",
                        validate: {
                            notEmpty: (value) => value.trim() !== "" || "Nome não pode ser vazio",
                        }
                    }}
                    render={({ field }) => (
                        <Field
                            label="Nome"
                            validationMessage={errors.name?.message}
                            required
                        >
                            <Input
                                {...field}
                                placeholder="Digite o nome do usuário"
                            />
                        </Field>
                    )}
                />

                <Controller
                    name="username"
                    control={control}
                    rules={{
                        required: "Nome de usuário é obrigatório",
                        validate: {
                            notEmpty: (value) => value.trim() !== "" || "Nome de usuário não pode ser vazio",
                            noSpaces: (value) => !/\s/.test(value) || "Nome de usuário não pode conter espaços",
                            minLength: (value) => value.length >= 6 || "Nome de usuário deve ter pelo menos 6 caracteres",
                            maxLength: (value) => value.length <= 20 || "Nome de usuário deve ter no máximo 20 caracteres",
                            // o nome de usuário só pode conter letras, números e pontos
                            validCaracters: (value) => /^[a-zA-Z0-9.]+$/.test(value) || "Nome de usuário deve conter apenas letras, números e pontos",
                            startsWithLetter: (value) => /^[a-zA-Z]/.test(value) || "Nome de usuário deve começar com uma letra"
                        }
                    }}
                    render={({ field }) => (
                        <Field
                            label="Usuário"
                            validationMessage={errors.username?.message}
                            required
                        >
                            <Input
                                {...field}
                                disabled={!!username}
                                placeholder="Digite o username"
                            />
                        </Field>
                    )}
                />

                {/* email */}
                <Controller
                    name="email"
                    control={control}
                    rules={{
                        required: "Email é obrigatório",
                        pattern: {
                            value: /^[^\s@]+@[^\s@]+\.[^\s@]+$/,
                            message: "Email inválido"
                        }
                    }}
                    render={({ field }) => (
                        <Field
                            label="Email"
                            validationMessage={errors.email?.message}
                            required
                        >
                            <Input
                                {...field}
                                placeholder="Digite o email do usuário"
                            />
                        </Field>
                    )} />

                {/* phone */}

                <Controller
                    name="phone"
                    control={control}
                    render={({ field }) => (
                        <Field
                            label="Telefone"
                            validationMessage={errors.phone?.message}
                        >
                            <Input
                                {...field}
                                placeholder="Digite o telefone do usuário"
                                onBlur={(e) => {
                                    const rawValue = e.target.value.replace(/\D/g, '');
                                    const paddedValue = rawValue.padStart(11, '0');
                                    field.onChange(utils.formatPhoneNumber(paddedValue));
                                }}
                            />
                        </Field>
                    )} />

                <Controller
                    name="type"
                    control={control}
                    render={({ field }) =>
                        <Field label='Tipo'
                            required>
                            <RadioGroup
                                {...field}
                                disabled={!!username}
                                required
                                layout={"horizontal-stacked"}>
                                <Radio value={'Admin'} label={utils.userTypeMap['Admin']} />
                                <Radio value={'Courier'} label={utils.userTypeMap['Courier']} />
                                <Radio value={'Merchant'} label={utils.userTypeMap['Merchant']} />
                                <Radio value={'Operator'} label={utils.userTypeMap['Operator']} />
                            </RadioGroup>
                        </Field>
                    } />


            </div>);

        const AddressTab = () => (
            <div style={{
                display: 'flex', flexDirection: 'column', gap: '8px', marginTop: '16px'
            }}>
                <Controller
                    name="address"
                    control={control}
                    render={({ field }) =>
                        <AddressForm {...field} />}>
                </Controller>
            </div>);

        const DebugTab = () => (
            <div style={{ display: 'flex', flexDirection: 'column', gap: '8px', marginTop: '16px' }}>
                <Caption1>Dados do usuário (para debug):</Caption1>
                <pre style={{ whiteSpace: 'pre-wrap', wordBreak: 'break-word' }}>
                    {JSON.stringify(getValues(), null, 2)}
                </pre>
                <Subtitle1>Erro:</Subtitle1>
                {error && <MessageBar intent="error">{error}</MessageBar>}
                <Subtitle1>Resultado da última operação:</Subtitle1>
            </div>
        );
        return (
            <Dialog
                open={open}
                modalType={submitting ? 'alert' : 'modal'}
                onOpenChange={(_, { open }) => onOpenChange(open)}>
                <DialogSurface>
                    <DialogBody>
                        <DialogTitle>{username ? 'Editar usuário' : 'Novo usuário'}</DialogTitle>
                        <DialogContent>
                            {isBusy ? (
                                <div style={{ display: 'flex', justifyContent: 'center', padding: '20px' }}>
                                    <Spinner label={fetching ? 'Carregando dados do usuário' : 'Salvando dados do usuário'} />
                                </div>
                            )
                                : (
                                    <form id="user-form" onSubmit={handleSubmit(() => { })}>

                                        <TabList
                                            onTabSelect={(_, data) => setSelectedTab(data.value)}
                                            selectedValue={selectedTab}>
                                            <Tab value="basic">Informações básicas</Tab>
                                            <Tab value="address">Endereço</Tab>
                                            {/* <Tab value="permissions">Permissões</Tab> */}
                                            {/* <Tab value="debug">Debug</Tab> */}
                                        </TabList>

                                        <Collapse visible={selectedTab === 'basic'} >
                                            <div>
                                                <BasicInfoTab />
                                            </div>
                                        </Collapse>

                                        <Collapse visible={selectedTab === 'address'}>
                                            <div>
                                                <AddressTab />
                                            </div>
                                        </Collapse>

                                        <Collapse visible={selectedTab === 'debug'}>
                                            <div>
                                                <DebugTab />
                                            </div>
                                        </Collapse>

                                        {error && (
                                            <MessageBar intent="error" style={{ marginTop: '16px' }}>
                                                <MessageBarBody>
                                                    <MessageBarTitle>Algo deu errado</MessageBarTitle>
                                                    {" "}
                                                    {error}
                                                </MessageBarBody>
                                            </MessageBar>
                                        )}
                                    </form>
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
                </DialogSurface>
            </Dialog>
        );
    });

UserEditingModal.displayName = "UserEditingModal";

export default UserEditingModal;
