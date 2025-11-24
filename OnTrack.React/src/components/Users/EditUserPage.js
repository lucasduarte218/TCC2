import { useEffect, useState } from "react";
import { useLocation, useNavigate, useParams } from "react-router-dom";
import { useMediaQuery } from "react-responsive";
import { Controller, useForm } from "react-hook-form";
import {
    Building24Regular,
} from "@fluentui/react-icons";
import {
    Button,
    Caption1,
    Checkbox,
    Combobox,
    Dialog,
    DialogActions,
    DialogBody,
    DialogContent,
    DialogSurface,
    DialogTitle,
    DialogTrigger,
    Divider,
    Field,
    MenuButton,
    MenuItem,
    MessageBar,
    MessageBarBody,
    MessageBarTitle,
    Option,
    OptionGroup,
    Radio,
    RadioGroup,
    Skeleton,
    SkeletonItem,
    Spinner,
    Tab,
    TabList,
    Title3
} from "@fluentui/react-components";
import {
    ArrowLeft20Regular,
} from "@fluentui/react-icons";
import {
    ErrorState,
    AddressForm,
    TextBox,
    PermissionsGrid,
    CustomDialog,
    PopupMenu,
    BackButton
} from "components/export";
import utils from "utils/Utils";
import api from "services/api";

import 'styles/EditUserPage.css'

export default function EditUserPage() {

    const tabOptions = Object.freeze({
        INFO: 0,
        ADDRESS: 1,
        PERMISSIONS: 2
    });


    const courierPermission = [
        {
            resource: "Users",
            read: false,
            create: false,
            edit: false,
            delete: false
        },
        {
            resource: "Orders",
            read: true,
            create: false,
            edit: false,
            delete: false
        },
        {
            resource: "Companies",
            read: false,
            create: false,
            edit: false,
            delete: false
        },
        {
            resource: "DeliveryWindows",
            read: true,
            create: false,
            edit: false,
            delete: false
        },
        {
            resource: 'Financial',
            read: false,
        },
        {
            resource: "UserPosition",
            read: false
        }
    ];

    const operatorPermission = [{
        resource: "Users",
        read: true,
        create: true,
        edit: false,
        delete: false
    },
    {
        resource: "Orders",
        read: true,
        create: true,
        edit: true,
        delete: false
    },
    {
        resource: "Companies",
        read: true,
        create: false,
        edit: true,
        delete: false
    },
    {
        resource: "DeliveryWindows",
        read: true,
        create: true,
        edit: true,
        delete: true
    },
    {
        resource: 'Financial',
        read: false,
    },
    {
        resource: "UserPosition",
        read: true
    }];

    const administratorPermission = [
        {
            resource: "Users",
            read: true,
            create: true,
            edit: true,
            delete: true
        },
        {
            resource: "Orders",
            read: true,
            create: true,
            edit: true,
            delete: true
        },
        {
            resource: "Companies",
            read: true,
            create: true,
            edit: true,
            delete: true
        },
        {
            resource: "DeliveryWindows",
            read: true,
            create: true,
            edit: true,
            delete: true
        },
        {
            resource: 'Financial',
            read: true,
        },
        {
            resource: "UserPosition",
            read: true
        }
    ];

    const navigate = useNavigate();
    const location = useLocation();
    const { username } = useParams();

    const [isFetchLoading, setIsFetchLoading] = useState(true);
    const [fetchError, setFetchError] = useState(null);

    const [submitError, setSubmitError] = useState(null);
    const [submitIsLoading, setSubmitIsLoading] = useState(false);
    const [showToast, setShowToast] = useState(false);
    const [companies, setCompanies] = useState(null);

    const [selectedTab, setSelectedTab] = useState(tabOptions.INFO);

    const userTypesArray = Object.keys(utils.userTypeMap).filter(item => item != "Root");

    const isUpdate = (location.state?.user || username);

    const user = location.state?.user ?? {
        name: '',
        cpf: '',
        email: '',
        phone: '',
        type: 'Courier',
        username: '',
        company: {
            companyId: '-1'
        },
        address: {
        },
        permissions: []
    };
    const { control, handleSubmit, setValue, getValues, watch } = useForm({
        defaultValues: user
    });

    const fetchUserDetails = async () => {
        setIsFetchLoading(true);
        try {
            if (isUpdate) {
                let awaiter = new Promise(resolve => setTimeout(resolve, 150));
                var response = await api.get(`/users/${username}`);
                Object.keys(response.data.data).forEach(k => setValue(k, response.data.data[k]));
                await awaiter
            }

        } catch (err) {
            setFetchError(err);

            if (err.response?.status === 401) {
                navigate('/login');
            }
        }
        finally {
            setIsFetchLoading(false);
        }
    }

    const fetchCompanies = async () => {
        //setIsFetchLoading(true);
        try {
            const response = await api.get('/companies');
            const sortedCompanies = response.data.data.sort((a, b) => {
                // Compara os valores de 'name' para ordenar em ordem crescente
                return a.name.localeCompare(b.name);
            });
            setCompanies(sortedCompanies);
        } catch (error) {

        }
        finally {

        }
    }


    useEffect(() => {
        fetchUserDetails();
        fetchCompanies();
    }, []);

    const _356p = useMediaQuery({ query: '(max-width: 405px)' })

    const onSubmit = async (data) => {
        setSubmitError(null);
        setSubmitIsLoading(true);
        try {
            let resposta;

            if (isUpdate) {
                resposta = await api.patch(`/users/${user.username}`, data);
            } else {
                resposta = await api.post('/users', data);
            }

            if (resposta.status >= 200 && resposta.status <= 299) {
                setShowToast(true);
            }

            setTimeout(() => {
                setShowToast(false);
                navigate(-1);
            }, 3000);
        }
        catch (err) {
            setSubmitError({
                code: utils.getOrFallback(() => err.response.status, 500),
                message: utils.getOrFallback(() => err.response.data.message, err.message)
            });
        }
        finally {
            setSubmitIsLoading(false);
        }
    }

    if (fetchError) {
        return <ErrorState error={fetchError} />
    }

    return (
        <>
            <Dialog open={submitIsLoading} modalType="alert">
                <DialogSurface>
                    <DialogBody>
                        <DialogTitle>Aguarde</DialogTitle>
                        <DialogContent>
                            Salvando dados do usuário...
                        </DialogContent>
                        <DialogActions>
                            <DialogTrigger disableButtonEnhancement>
                                <Button><Spinner /></Button>
                            </DialogTrigger>
                        </DialogActions>
                    </DialogBody>
                </DialogSurface>
            </Dialog>

            <CustomDialog
                isOpen={submitError}
                closeButtonText={"Fechar"}
                onOpenChange={() => setSubmitError(null)}>
                <ErrorState title={'Algo deu errado'} errorCode={submitError?.code} subtitle={submitError?.message} />
            </CustomDialog>

            {showToast && (
                <div className="toast">
                    <p>{isUpdate ? 'Usuário atualizado com sucesso!' : 'Usuário criado com sucesso!'}</p>
                </div>
            )}

            {isFetchLoading
                ? (
                    <div style={{
                        padding: '40px'
                    }}>
                        {utils.range(3).map(x => (
                            <Skeleton key={x} animation="wave">
                                <div style={{
                                    margin: '12px 0'
                                }}>
                                    <SkeletonItem size={32} />
                                </div>
                            </Skeleton>))}
                    </div>
                )
                : (
                    <div>
                        <form className="edit-user-page-root-container" onSubmit={handleSubmit(onSubmit)}>
                            <div style={{
                                display: 'flex',
                                gap: '6px',
                                alignContent: 'center'
                            }}>
                                <BackButton />
                                <Title3>{isUpdate ? "Editar" : "Criar novo"} usuário</Title3>
                            </div>

                            <TabList onTabSelect={(_, data) => setSelectedTab(data.value)} selectedValue={selectedTab}>
                                <Tab value={tabOptions.INFO}>Info</Tab>
                            </TabList>

                            {selectedTab === tabOptions.INFO && (
                                <div style={{
                                    display: 'grid',
                                    alignItems: 'center',
                                    gap: '6px'
                                }}>
                                    <Controller
                                        name="name"
                                        control={control}
                                        render={({ field }) =>
                                            <TextBox
                                                {...field}
                                                required
                                                label='Nome'
                                                placeholder='Exemplo: João da Silva'
                                                type='text'
                                                validationMessage="O nome é obrigatório"
                                            />}
                                    />

                                    {/* <Controller
                                        name="cpf"
                                        control={control}
                                        render={({ field }) =>
                                            <TextBox
                                                {...field}
                                                label='CPF'
                                                placeholder='000.000.000-00'
                                                type='number'
                                                validationMessage="O CPF é obrigatório"
                                            />} /> */}


                                    <Controller
                                        name="phone"
                                        control={control}
                                        render={({ field, fieldState: { error } }) => (
                                            <div>
                                                <TextBox
                                                    {...field}
                                                    label="Telefone"
                                                    value={field.value}
                                                    onChange={(e) => {
                                                        let value = e.target.value.replace(/\D/g, '');  // Remove tudo que não é número
                                                        if (value.length > 11) value = value.slice(0, 11);  // Limita o valor a 11 dígitos

                                                        // Aplica a máscara
                                                        value = value.replace(/^(\d{2})(\d)/g, '($1) $2');  // Adiciona o DDD
                                                        value = value.replace(/(\d{5})(\d)/, '$1-$2');  // Coloca o traço

                                                        field.onChange(value);  // Atualiza o valor do campo
                                                    }}
                                                    maxLength={15}  // Apenas para segurança adicional
                                                />
                                                {error && (
                                                    <p className="error-message">{error.message}</p>
                                                )}
                                            </div>
                                        )}
                                    />


                                    {!isUpdate && <Controller
                                        name="type"
                                        control={control}
                                        render={({ field }) =>
                                            <Field label='Tipo'
                                                required>
                                                <RadioGroup
                                                    {...field}
                                                    required
                                                    layout={_356p ? "horizontal-stacked" : "horizontal"}>
                                                    {userTypesArray.map(obj => <Radio disabled={["Admin", "Root"].includes(obj)} key={obj} value={obj} label={utils.userTypeMap[obj]} />)}
                                                </RadioGroup>
                                            </Field>
                                        } />
                                    }

                                    {watch('type') === 'Merchant' && <Controller
                                        name="company"
                                        control={control}
                                        render={({ field }) => (<Field label={'Empresa'}
                                            required={watch('type') === 'Merchant'}>
                                            <Combobox
                                                disabled={!companies}
                                                defaultSelectedOptions={[field.value?.companyId]}
                                                defaultValue={field.value?.name}
                                                onOptionSelect={(_, o) => {
                                                    const c = companies.find(c => c.companyId === o.optionValue);
                                                    field.onChange(c)
                                                    setValue("companyId", c?.companyId ?? null);

                                                }}
                                                type="text">
                                                <OptionGroup label={'Empresas disponíveis'}>
                                                    {companies && companies.map(c => (
                                                        <Option
                                                            key={c.companyId}
                                                            value={c.companyId}
                                                            text={c.name}>
                                                            <Building24Regular />
                                                            <div style={{ display: 'grid' }}>
                                                                {c.name}
                                                                <Caption1><span style={{ opacity: '0.6' }}>{utils.formatCnpj(c.cnpj)}</span></Caption1>
                                                            </div>
                                                        </Option>
                                                    ))}
                                                </OptionGroup>
                                            </Combobox>
                                        </Field>)
                                        }
                                    />}

                                    <Controller
                                        name="email"
                                        control={control}
                                        rules={{
                                            required: 'O e-mail é obrigatório para ativar o usuário',
                                            pattern: {
                                                value: /^[^\s@]+@[^\s@]+\.[^\s@]+$/,
                                                message: 'Formato de e-mail inválido'
                                            }
                                        }}
                                        render={({ field, fieldState: { error } }) => (
                                            <div>
                                                <TextBox
                                                    label='Email'
                                                    required
                                                    {...field}
                                                />
                                                {error && (
                                                    <p className="error-message">{error.message}</p>
                                                )}
                                            </div>
                                        )}
                                    />

                                    <Controller
                                        name="username"
                                        control={control}
                                        rules={{
                                            required: 'O nome de usuário é obrigatório',
                                            validate: (value) =>
                                                !/\s/.test(value) || 'O nome de usuário não pode conter espaços'
                                        }}
                                        render={({ field }) => (
                                            <TextBox
                                                readOnly={isUpdate}
                                                disabled={isUpdate}
                                                required
                                                hint={!isUpdate
                                                    ? `Uma mensagem de ativação de conta será enviada para o e-mail ${watch('email')}`
                                                    : ''}
                                                {...field}
                                                onChange={(e) => {
                                                    field.onChange(e.target.value.replace(/\s/g, ''));
                                                }}
                                                label='Usuário'
                                            />
                                        )}
                                    />
                                    <Divider>Endereço</Divider>
                                    <Controller
                                        name="address"
                                        control={control}
                                        render={({ field }) =>
                                            <AddressForm {...field} />}>
                                    </Controller>

                                </div>
                            )}

                            <Button appearance="primary" style={{
                                width: '180px',
                                marginBottom: '32px',
                                marginLeft: 'auto',
                            }} type='submit'> {isUpdate ? 'Atualizar' : 'Criar'}</Button>
                        </form>
                    </div>
                )
            }
        </>
    )
}
