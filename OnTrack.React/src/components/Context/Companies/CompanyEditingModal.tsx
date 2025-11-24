import React, { forwardRef, useImperativeHandle, useState, useEffect } from 'react';
import {
    Dialog,
    DialogSurface,
    DialogBody,
    DialogTitle,
    DialogContent,
    DialogActions,
    Button,
    Input,
    Field,
    MessageBar,
    MessageBarBody,
    Spinner,
    Tab,
    TabList,
    Caption1,
    Subtitle1,
    Divider,
    MessageBarTitle
} from '@fluentui/react-components';
import { Collapse } from '@fluentui/react-motion-components-preview';
import { Box20Filled, Flash20Filled } from '@fluentui/react-icons';
import { useForm, Controller } from 'react-hook-form';
import { Address, ApiResponse, Company, Contract } from 'types';

import api from 'services/api';
import { useQuery, useMutation } from '@tanstack/react-query';
import { AddressForm, PriceInterval, PriceRangePanel } from 'components/export';
import utils from 'utils/Utils';
import { queryClient } from 'services/queryClient';

interface EditCompanyData {
    name: string;
    cnpj?: string;
    email?: string;
    phone?: string;
    socialMedia?: string;
    pixKey?: string;
    address?: Address;
    contract?: Contract;
}


interface CompanyEditingModalProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    id: number | null;
    onSave: () => void;
}

interface CompanyEditingModalRef {
    save: () => Promise<{ success: boolean; data?: any; message?: string }>
}

const CompanyEditingModal = forwardRef<CompanyEditingModalRef, CompanyEditingModalProps>(
    ({ open, onOpenChange, id, onSave }, ref) => {

        const [error, setError] = useState<string | null>(null);
        const [selectedTab, setSelectedTab] = useState<any>('basic');
        const [isBusy, setIsBusy] = useState<boolean>(false);

        const {
            control,
            getValues,
            setValue,
            handleSubmit,
            reset: resetForm,
            formState: { errors, isValid }
        } = useForm<EditCompanyData>({
            defaultValues: {
                name: '',
                cnpj: '',
                email: '',
                phone: '',
                socialMedia: '',
                pixKey: '',
                address: {
                    street: '',
                    number: '',
                    district: '',
                    city: '',
                    state: '',
                    complement: '',
                    latitude: 0,
                    longitude: 0,
                    postalCode: '',
                    reference: '',
                },
                contract: {
                    contractId: 0,
                    totalStandardDeliveries: 0,
                    totalExpressDeliveries: 0,
                    prices: []
                }
            },
            mode: 'onBlur',
            reValidateMode: 'onBlur'
        });


        const {
            refetch: fetchCompanyData,
            data: company,
            isFetching: fetching,
            error: fetchError,
            isStale: isCompanyQueryStale,
        } = useQuery<Company>({
            queryKey: ['getCompanyById', id],
            queryFn: async ({ signal }) => {
                try {
                    if (!id) throw new Error('ID is required to fetch company data');

                    const response = await api.get<ApiResponse<Company>>(`/companies/${id}`, { signal });

                    const company = response.data.data;

                    return company;

                } catch (error: any) {
                    throw new Error(utils.getOrFallback(() => error.response.data.message, "Erro ao buscar empresa"));
                }
            },
            enabled: !!id && open,
            staleTime: 1000 * 60 * 5, // 5 minutes
            retry: false,
        });

        const {
            mutateAsync: submitDataMutation,
            isPending: submitting,
            error: submitError
        } = useMutation<ApiResponse<Company>, Error, EditCompanyData>({
            mutationFn: async (data) => {
                let response;
                if (id) {
                    response = await api.patch<ApiResponse<Company>>(`/companies/${id}`, data);
                }
                else {
                    response = await api.post<ApiResponse<Company>>('/companies', data);
                }
                return response.data;
            },
        });

        useEffect(() => {
            if (company) {
                setValue('name', company.name);
                setValue('cnpj', utils.formatCnpj(company.cnpj || ''));
                setValue('email', company.email || '');
                setValue('phone', utils.formatPhoneNumber(company.phone || ''));
                setValue('socialMedia', company.socialMedia || '');
                setValue('pixKey', company.pixKey || '');
                setValue('address', company.address ?? {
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
                setValue('contract', company.contract || {
                    contractId: 0,
                    totalStandardDeliveries: 0,
                    totalExpressDeliveries: 0,
                    prices: []
                });
                setValue('contract.prices', company.contract?.prices || []);
                setValue('contract.totalStandardDeliveries', company.contract?.totalStandardDeliveries || 0);
                setValue('contract.totalExpressDeliveries', company.contract?.totalExpressDeliveries || 0);
            }
            else {
                resetForm();
            }
        }, [company, setValue]);

        useEffect(() => {
            if (fetchError) {
                setError(fetchError.message || 'Erro ao buscar empresa');
            } else if (submitError) {
                setError(submitError.message || 'Erro ao salvar empresa');
            } else {
                setError(null);
            }
        }, [fetchError, submitError]);

        useEffect(() => {
            setIsBusy(fetching || submitting);
        }, [fetching, submitting]);

        useEffect(() => {
            if (!open) {
                setError(null);
                setSelectedTab('basic');
                return;
            }
            // Se o ID for fornecido e a empresa for nula ou a consulta estiver obsoleta, buscar os dados da empresa
            if (id && (!company || isCompanyQueryStale)) {
                fetchCompanyData();
            }

            return () => {
                queryClient.cancelQueries({
                    queryKey: ['companyData', id]
                });
            };
        }, [id, open, setError, setSelectedTab, fetchCompanyData]);

        useImperativeHandle(ref, () => ({
            save: async () => {
                try {
                    const data = {
                        ...getValues(),
                        cnpj: getValues('cnpj')?.replace(/\D/g, ''), // Remove non-numeric characters
                        phone: getValues('phone')?.replace(/\D/g, ''), // Remove non-numeric characters                        
                    };

                    await submitDataMutation(data);

                    queryClient.removeQueries({
                        queryKey: ['getCompanyById', id]
                    });
                    queryClient.resetQueries({
                        queryKey: ['getCompanyById', id]
                    });

                    return {
                        success: true,
                        message: id ? 'Empresa atualizada com sucesso!' : 'Empresa criada com sucesso!',
                    }
                }
                catch (error: any) {
                    return {
                        success: false,
                        message: utils.getOrFallback(() => error.response.data.message, "Não foi possível processar a sua solicitação")
                    };
                }
            }
        }));

        const BasicInfoTab = () => (
            <div style={{ display: 'flex', flexDirection: 'column', gap: '4px' }}>
                <Controller
                    name="name"
                    control={control}
                    rules={{ required: 'Nome é obrigatório' }}
                    render={({ field }) => (
                        <Field
                            label="Nome da Empresa"
                            validationMessage={errors.name?.message}
                            required
                        >
                            <Input
                                {...field}
                                placeholder="Digite o nome da empresa"
                            />
                        </Field>
                    )}
                />

                <Controller
                    name="cnpj"
                    control={control}
                    rules={{
                        required: 'CNPJ é obrigatório',
                        pattern: {
                            value: /^\d{2}\.\d{3}\.\d{3}\/\d{4}\-\d{2}$/,
                            message: 'CNPJ inválido (formato: xx.xxx.xxx/xxxx-xx)'
                        }
                    }}
                    render={({ field }) => (
                        <Field
                            label="CNPJ"
                            required
                            validationMessage={errors.cnpj?.message}
                        >
                            <Input
                                {...field}
                                placeholder="xx.xxx.xxx/xxxx-xx"
                                onBlur={(e) => {
                                    const rawValue = e.target.value.replace(/\D/g, '');
                                    const paddedValue = rawValue.padStart(14, '0');
                                    field.onChange(utils.formatCnpj(paddedValue));
                                }}
                            />
                        </Field>
                    )}
                />

                <Controller
                    name="email"
                    control={control}
                    render={({ field }) => (
                        <Field
                            label="E-mail"
                            validationMessage={errors.email?.message}
                        >
                            <Input
                                {...field}
                                type="email"
                                placeholder="email@empresa.com"
                            />
                        </Field>
                    )}
                />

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
                                onBlur={(e) => {
                                    const rawValue = e.target.value.replace(/\D/g, '');
                                    const paddedValue = rawValue.padStart(11, '0');
                                    field.onChange(utils.formatPhoneNumber(paddedValue));
                                }}
                            />
                        </Field>
                    )}
                />

                <Controller
                    name="socialMedia"
                    control={control}
                    render={({ field }) => (
                        <Field label="Redes Sociais">
                            <Input
                                {...field}
                                placeholder="https://instagram.com/empresa"
                            />
                        </Field>
                    )}
                />

                <Controller
                    name="pixKey"
                    control={control}
                    render={({ field }) => (
                        <Field label="Chave PIX">
                            <Input
                                {...field}
                                placeholder="chave@pix.com"
                            />
                        </Field>
                    )}
                />
            </div>
        );

        const ContractTab = () => (
            <div style={{
                display: 'flex',
                flexDirection: 'column',
                gap: '8px',
                marginTop: '16px'
            }}>
                <Divider>Quantidade de entregas mensais</Divider>

                <Controller
                    name="contract.totalStandardDeliveries"
                    control={control}
                    render={({ field }) => (<Field
                        label={'Entrega padrão'}>
                        <Input
                            {...field}
                            contentBefore={<Box20Filled color='var(--colorPaletteBlueBorderActive)' />}
                            contentAfter={'mensal'}
                            value={field.value?.toString() || ''}
                            min={0}
                            type='number'
                            placeholder="Digite um valor"
                        />
                    </Field>)} />

                <Controller
                    name="contract.totalExpressDeliveries"
                    control={control}
                    render={({ field }) => (<Field
                        label={'Entrega expressa'}>
                        <Input
                            {...field}
                            contentBefore={<Flash20Filled color='var(--colorPaletteDarkOrangeBorderActive)' />}
                            contentAfter={'mensal'}
                            type="number"
                            min={0}
                            placeholder="Digite um valor"
                            onChange={(e) => {
                                let onlyNums = e.target.value.replace(/\D/g, '');
                                field.onChange(onlyNums);
                            }}
                            value={field.value?.toString() || ''}
                        />
                    </Field>)} />

                <Divider>Faixa de preços por quilômetro</Divider>

                <Controller
                    name="contract.prices"
                    control={control}
                    render={({ field }) => (
                        <Field>
                            <PriceRangePanel
                                prices={field.value || []}
                                onChanged={(updatedPrices: any) => field.onChange(updatedPrices)}
                                disabled={isBusy}
                            />
                        </Field>
                    )}
                />

            </div >)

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
                <Caption1>Dados da empresa (para debug):</Caption1>
                <pre style={{ whiteSpace: 'pre-wrap', wordBreak: 'break-word' }}>
                    {JSON.stringify(getValues(), null, 2)}
                </pre>
                <Subtitle1>Erro:</Subtitle1>
                {error && <MessageBar intent="error">{error}</MessageBar>}
            </div>
        );


        return (
            <Dialog
                open={open}
                modalType={submitting ? 'alert' : 'modal'}
                onOpenChange={(_, { open }) => onOpenChange(open)}>
                <DialogSurface>
                    <DialogBody>
                        <DialogTitle>{id ? 'Editar empresa' : 'Nova empresa'}</DialogTitle>
                        <DialogContent>
                            {isBusy ? (
                                <div style={{ display: 'flex', justifyContent: 'center', padding: '20px' }}>
                                    <Spinner label={fetching ? 'Carregando dados da empresa' : 'Salvando dados da empresa'} />
                                </div>
                            ) : (
                                <form id="company-form" onSubmit={handleSubmit(() => { })}>
                                    <TabList
                                        onTabSelect={(_, data) => setSelectedTab(data.value)}
                                        selectedValue={selectedTab}>
                                        <Tab value="basic">Informações básicas</Tab>
                                        <Tab value="contract">Contrato</Tab>
                                        <Tab value="address">Endereço</Tab>
                                        {/* <Tab value="debug">Debug</Tab> */}
                                    </TabList>

                                    <Collapse visible={selectedTab === 'basic'} >
                                        <div>
                                            <BasicInfoTab />
                                        </div>
                                    </Collapse>

                                    <Collapse visible={selectedTab === 'contract'}>
                                        <div>
                                            <ContractTab />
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
            </Dialog >
        );
    }
);

export default CompanyEditingModal;
