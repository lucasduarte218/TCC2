import { v4 as uuidv4 } from 'uuid';
import {
    Button,
    Dialog,
    DialogActions,
    DialogBody,
    DialogContent,
    DialogSurface,
    DialogTitle,
    DialogTrigger,
    Divider,
    Field,
    Skeleton,
    SkeletonItem,
    Spinner,
    Title3,
    Input,
    Subtitle2,
    CardHeader,
    Card
} from "@fluentui/react-components";
import {

    Save20Regular,

    Box20Filled,
    Flash20Filled,
    Globe16Filled,
    Call16Filled,
    MailRead16Filled,
} from "@fluentui/react-icons";

import { AddressForm, BackButton, CustomDialog, ErrorState, PriceInterval } from "components/export";
import { useMediaQuery } from 'react-responsive';
import utils from "utils/Utils";
//
import { useForm, Controller } from 'react-hook-form';
import { useParams, useLocation, useNavigate } from 'react-router-dom';
import api from "services/api";
import { useEffect, useState } from "react";

const NewCompanyPage = () => {
    const { companyId } = useParams();
    const location = useLocation();
    const navigate = useNavigate();
    const locationState = location.state;

    const [isFetchLoading, setIsFetchLoading] = useState(true);
    const [fetchError, setFetchError] = useState(null);
    const [loading, setLoading] = useState(false);
    const [submitError, setSubmitError] = useState(null);
    const [showToast, setShowToast] = useState(false);


    const [priceRanges, setPricesRanges] = useState([{
        id: uuidv4(), // ID único gerado
        endInMeters: 10_000,
        price: 12
    }]);

    const isUpdate = !!(locationState?.company || companyId);

    const { control, handleSubmit, setValue, reset, watch } = useForm({
        defaultValues: {
            name: '',
            cnpj: '',
            phone: '',
            email: '',
            socialMedia: '',
            pixKey: '',
            address: {
                street: '',
                number: '',
                complement: '',
                district: '',
                postalCode: '',
                city: '',
                state: '',
                reference: '',
            },
            contract: {
                contractId: 0,
                totalStandardDeliveries: 0,
                totalExpressDeliveries: 0,
                prices: [
                    {
                        endInMeters: 10000,
                        price: 12,
                    },
                ],
            },
        },
    });

    const fetchCompanyDetails = async () => {
        setFetchError(null);
        setIsFetchLoading(true);
        try {
            if (isUpdate) {
                const response = await api.get(`/companies/${companyId}`);
                const data = response.data.data;

                // Adicionar IDs únicos às faixas de preço
                const pricesWithIds = data.contract.prices.map((price) => ({
                    ...price,
                    id: price.id || uuidv4(), // Adiciona um ID único se não existir
                }));

                // Atualizar os dados com as faixas de preço ajustadas
                reset({
                    ...data,
                    contract: {
                        ...data.contract,
                        prices: pricesWithIds,
                    },
                });

                setPricesRanges(pricesWithIds); // Atualiza o estado local com os preços com IDs
            }
        } catch (err) {
            setFetchError(err);
            if (err.response?.status === 401) {
                navigate('/login');
            }
        } finally {
            setIsFetchLoading(false);
        }
    };


    useEffect(() => {
        fetchCompanyDetails();
    }, []);

    const isScreenSizeHD = useMediaQuery({ query: '(min-width: 950px)' })

    const onSubmit = async (data) => {
        setSubmitError(null);
        setLoading(true);
        try {
            let resposta;

            if (isUpdate) {
                resposta = await api.patch(`/companies/${companyId}`, data);
            } else {
                resposta = await api.post('/companies', data);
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
            setLoading(false);
        }
    }

    const SkeletonLoad = () => (
        <div style={{
            padding: '40px'
        }}>
            {utils.range(10).map(x => (
                <Skeleton key={x} animation="wave">
                    <div style={{
                        margin: '12px 0'
                    }}>
                        <SkeletonItem size={32} />
                    </div>
                </Skeleton>),
            )}
        </div>
    )

    if (fetchError) {
        return <ErrorState error={fetchError} />
    }

    return (
        <>
            <Dialog open={loading} modalType="alert">
                <DialogSurface>
                    <DialogBody>
                        <DialogTitle>Aguarde</DialogTitle>
                        <DialogContent>
                            Salvando dados da empresa...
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
                    <p>{isUpdate ? 'Empresa atualizada com sucesso!' : 'Empresa criada com sucesso!'}</p>
                </div>
            )}

            {
                isFetchLoading
                    ? <SkeletonLoad />
                    : <form
                        onSubmit={handleSubmit(onSubmit)}
                        style={{
                            padding: '12px 32px',
                            maxWidth: '1120px',
                            marginLeft: 'auto',
                            marginRight: 'auto',
                        }}>

                        <div style={{
                            display: 'flex',
                            gap: '4px'
                        }}>
                            <BackButton appearance={'subtle'} />
                            <Title3>{isUpdate ? 'Editar' : 'Cadastrar nova'} empresa</Title3>
                        </div>
                        <div
                            style={{
                                marginTop: '4px',
                                display: 'grid',
                                gridTemplateColumns: isScreenSizeHD ? '1fr 400px' : '1fr',
                                alignItems: 'start',
                                gap: '8px',
                            }}>

                            <Card appearance='filled-alternative'>
                                <Divider style={{
                                    margin: '6px 0px'
                                }}>
                                    Informações basicas
                                </Divider>

                                <div
                                    style={{
                                        margin: '0px -12px'
                                    }}>
                                    <Divider />
                                </div>

                                <Controller
                                    control={control}
                                    name='name'
                                    disabled={isUpdate}
                                    render={({ field }) => <Field label={'Nome da empresa'} required>
                                        <Input
                                            placeholder='Digite o nome da empresa'
                                            {...field}
                                            size="large" />
                                    </Field>}
                                />
                                <div
                                    style={{
                                        display: 'grid',
                                        gridTemplateColumns: 'repeat(auto-fit, minmax(320px, 1fr))',
                                        gap: '8px',
                                    }}>

                                    <Controller
                                        control={control}
                                        name="cnpj"
                                        render={({ field }) => (
                                            <Field label={'CNPJ'}>
                                                <Input
                                                    {...field}
                                                    placeholder="00.000.000/0000-00"
                                                    maxLength={18} // Limita o tamanho do input formatado
                                                    onChange={(_, data) => {
                                                        // Remove caracteres não permitidos e permite apenas números
                                                        const rawValue = data.value.replace(/\D/g, '').slice(0, 14);

                                                        // Aplica a formatação do CNPJ
                                                        const cnpj = rawValue
                                                            .replace(/^(\d{2})(\d)/, '$1.$2') // Primeiro ponto
                                                            .replace(/^(\d{2})\.(\d{3})(\d)/, '$1.$2.$3') // Segundo ponto
                                                            .replace(/\.(\d{3})(\d)/, '.$1/$2') // Barra
                                                            .replace(/(\d{4})(\d)/, '$1-$2'); // Hífen

                                                        field.onChange(rawValue); // Passa o valor sem formatação para o controlador
                                                        field.value = cnpj; // Atualiza o valor formatado no input
                                                    }}
                                                />
                                            </Field>
                                        )}
                                    />

                                    <Controller
                                        control={control}
                                        name='email'
                                        render={({ field }) => <Field label={'E-mail'}>
                                            <Input
                                                contentBefore={<MailRead16Filled color="var(--colorBrandForeground1)" />}
                                                placeholder={`Exemplo: contato@email.com.br`}
                                                {...field}
                                            />
                                        </Field>}
                                    />
                                    <Controller
                                        control={control}
                                        name='phone'
                                        render={({ field }) => <Field label={'Telefone'}>
                                            <Input
                                                placeholder='(00) 12345-6789'
                                                contentBefore={<Call16Filled color="var(--colorBrandForeground1)" />}
                                                {...field}
                                                onChange={(_, data) => {
                                                    const phone = data.value
                                                        .replace(/\D/g, '') // Remove caracteres não numéricos 
                                                        .replace(/^(\d{2})(\d)/, '($1) $2') // Adiciona parênteses ao DDD
                                                        .replace(/(\d{5})(\d)/, '$1-$2') // Adiciona o hífen após os cinco primeiros dígitos
                                                        .slice(0, 15); // Limita o tamanho máximo do telefone
                                                    field.onChange(phone)
                                                }}
                                            />
                                        </Field>}
                                    />

                                    <Controller
                                        control={control}
                                        name='socialMedia'
                                        render={({ field }) => <Field label={'socialMedia'}>
                                            <Input
                                                contentBefore={<Globe16Filled color="var(--colorBrandForeground1)" />}
                                                placeholder={`Exemplo:@Fulano123`}
                                                {...field}
                                            />
                                        </Field>}
                                    />

                                    <Controller
                                        control={control}
                                        name='pixKey'
                                        render={({ field }) => <Field label={'Chave PIX'}>
                                            <Input
                                                placeholder='Digite uma chave pix'
                                                contentBefore={<svg width="16" height="16" viewBox="0 0 512 512" xmlns="http://www.w3.org/2000/svg">
                                                    <defs />
                                                    <g fill="var(--colorBrandForeground1)" fillRule="evenodd">
                                                        <path d="M393.072 391.897c-20.082 0-38.969-7.81-53.176-22.02l-77.069-77.067c-5.375-5.375-14.773-5.395-20.17 0l-76.784 76.786c-14.209 14.207-33.095 22.019-53.179 22.019h-9.247l97.521 97.52c30.375 30.375 79.614 30.375 109.988 0l97.239-97.238h-15.123zm-105.049 74.327c-8.55 8.53-19.93 13.25-32.05 13.25h-.02c-12.12 0-23.522-4.721-32.05-13.25l-56.855-56.855c7.875-4.613 15.165-10.248 21.758-16.84l63.948-63.948 64.23 64.23c7.637 7.66 16.188 14.013 25.478 18.952l-54.439 54.46zM310.958 22.78c-30.374-30.374-79.613-30.374-109.988 0l-97.52 97.52h9.247c20.082 0 38.97 7.834 53.178 22.02l76.784 76.785c5.57 5.592 14.622 5.57 20.17 0l77.069-77.068c14.207-14.187 33.094-22.02 53.176-22.02h15.123l-97.239-97.237zm6.028 96.346l-64.23 64.23-63.97-63.97c-6.593-6.592-13.86-12.206-21.736-16.818l56.853-56.877c17.69-17.645 46.476-17.668 64.121 0l54.44 54.461c-9.292 4.961-17.842 11.315-25.479 18.974h.001z" />
                                                        <path d="M489.149 200.97l-58.379-58.377h-37.706c-13.838 0-27.394 5.635-37.185 15.426l-77.068 77.069c-7.202 7.18-16.623 10.77-26.067 10.77-9.443 0-18.885-3.59-26.066-10.77l-76.785-76.785c-9.792-9.814-23.346-15.427-37.207-15.427h-31.81L22.78 200.97c-30.374 30.375-30.374 79.614 0 109.988l58.095 58.074 31.81.021c13.86 0 27.416-5.635 37.208-15.426l76.784-76.764c13.925-13.947 38.208-13.924 52.133-.02l77.068 77.066c9.791 9.792 23.346 15.405 37.185 15.405h37.706l58.379-58.356c30.374-30.374 30.374-79.613 0-109.988zm-362.19 129.724c-3.763 3.786-8.942 5.917-14.273 5.917H94.302l-48.59-48.564c-17.689-17.69-17.689-46.476 0-64.143L94.3 175.296h18.385c5.331 0 10.51 2.154 14.295 5.918l74.74 74.74-74.761 74.74zm339.257-42.647l-48.848 48.87h-24.305c-5.309 0-10.508-2.155-14.251-5.92l-75.023-75.043 75.023-75.023c3.743-3.764 8.942-5.918 14.252-5.918h24.304l48.847 48.891c8.573 8.551 13.273 19.93 13.273 32.05 0 12.141-4.7 23.52-13.273 32.093z" />
                                                    </g>
                                                </svg>}
                                                {...field}
                                            />
                                        </Field>}
                                    />
                                </div>

                                <div
                                    style={{
                                        margin: '0px -12px'
                                    }}>
                                    <Divider>Endereço</Divider>
                                </div>

                                <Controller
                                    name={'address'}
                                    control={control}
                                    render={({ field }) =>
                                        <AddressForm {...field} />}>
                                </Controller>
                            </Card>
                            <div
                                style={{
                                    display: 'grid',
                                    gap: '12px',
                                }}>
                                <Card appearance='filled-alternative'>
                                    <CardHeader header={<Subtitle2>Contrato</Subtitle2>} />
                                    <div
                                        style={{
                                            margin: '0px -12px'
                                        }}>
                                        <Divider />
                                    </div>

                                    <div
                                        style={{
                                            display: 'grid',
                                            gap: '4px',
                                        }}>
                                        <Divider style={{
                                            margin: '6px 0px'
                                        }}>Entregas por mês</Divider>

                                        <div
                                            style={{
                                                display: 'grid',
                                                gridTemplateColumns: 'repeat(auto-fit, minmax(300px, 1fr))',
                                                gap: '12px',
                                            }}>

                                            <Controller
                                                name="contract.totalStandardDeliveries"
                                                control={control}
                                                render={({ field }) => (<Field>
                                                    <Input
                                                        {...field}
                                                        contentBefore={<div
                                                            style={{
                                                                display: 'flex',
                                                                alignItems: 'center'
                                                            }}>
                                                            <Box20Filled color='var(--colorPaletteBlueBorderActive)' /> Padrão:
                                                        </div>}
                                                        contentAfter={'por mês'}
                                                        type="number"
                                                        min={0}
                                                        placeholder="Digite um valor"
                                                    />
                                                </Field>)} />

                                            <Controller
                                                name="contract.totalExpressDeliveries"
                                                control={control}
                                                render={({ field }) => (<Field>
                                                    <Input
                                                        {...field}
                                                        contentBefore={<div
                                                            style={{
                                                                display: 'flex',
                                                                alignItems: 'center'
                                                            }}>
                                                            <Flash20Filled color='var(--colorPaletteDarkOrangeBorderActive)' /> Expressa:
                                                        </div>}
                                                        contentAfter={'por mês'}
                                                        type="number"
                                                        min={0}
                                                        placeholder="Digite um valor"
                                                        onChange={(e) => {
                                                            let onlyNums = e.target.value.replace(/\D/g, '');
                                                            field.onChange(onlyNums);
                                                        }}
                                                    />
                                                </Field>)} />

                                        </div>
                                        <Divider style={{
                                            margin: '6px 0px'
                                        }}>
                                            Faixa de preços por kilômetro
                                        </Divider>
                                        <PriceInterval
                                            prices={priceRanges}
                                            setPricesInForm={(updatedPrices) => setValue('contract.prices', updatedPrices)}
                                            disabled={false}
                                        />
                                    </div>
                                </Card>

                                <Field>
                                    <Button
                                        appearance='primary'
                                        icon={<Save20Regular />}
                                        shape='circular'
                                        type='submit'
                                    >Concluir cadastro</Button>
                                </Field>
                            </div>
                        </div>
                    </form >}
        </>)
};



//     return (
//         <form onSubmit={handleSubmit(onSubmit)}>
//             <h1>{isUpdate ? 'Editar Empresa' : 'Criar Empresa'}</h1>

//             {/* Campos básicos */}
//             <Controller
//                 control={control}
//                 name="name"
//                 render={({ field }) => (
//                     <div>
//                         <label>Nome da empresa</label>
//                         <input
//                             {...field}
//                             placeholder="Digite o nome da empresa"
//                             disabled={isUpdate} // Exemplo de campo desabilitado em edição
//                         />
//                     </div>
//                 )}
//             />

//             <Controller
//                 control={control}
//                 name="cnpj"
//                 render={({ field }) => (
//                     <div>
//                         <label>CNPJ</label>
//                         <input
//                             {...field}
//                             placeholder="Digite o CNPJ"
//                             disabled={isUpdate} // Exemplo de campo desabilitado em edição
//                         />
//                     </div>
//                 )}
//             />

//             {/* Exemplo de lista de preços */}
//             <Controller
//                 control={control}
//                 name="contract.prices"
//                 render={({ field }) => (
//                     <div>
//                         <label>Lista de preços</label>
//                         {field.value.map((price, index) => (
//                             <div key={index}>
//                                 <input
//                                     placeholder="Até (metros)"
//                                     value={price.endInMeters}
//                                     onChange={(e) =>
//                                         setValue(
//                                             `contract.prices.${index}.endInMeters`,
//                                             Number(e.target.value)
//                                         )
//                                     }
//                                 />
//                                 <input
//                                     placeholder="Preço"
//                                     value={price.price}
//                                     onChange={(e) =>
//                                         setValue(`contract.prices.${index}.price`, Number(e.target.value))
//                                     }
//                                 />
//                             </div>
//                         ))}
//                     </div>
//                 )}
//             />

//             <button type="submit">
//                 {isUpdate ? 'Atualizar Empresa' : 'Criar Empresa'}
//             </button>
//         </form>
//     );
// };

export default NewCompanyPage;
