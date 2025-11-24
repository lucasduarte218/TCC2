import {
    Body1Strong,
    Button,
    Caption1,
    Card,
    CardFooter,
    CardHeader,
    CardPreview,
    Divider,
    Field,
    Input,
    Link,
    Radio,
    RadioGroup,
    Select,
    Spinner,
    Subtitle1,
    Subtitle2,
    Text,
    Textarea,
    Title3
} from "@fluentui/react-components";
import { useNewOrder } from "components/Context/NewOrderContext";
import { CurrencyInput, CustomDialog, ErrorState } from "components/export";
import { useEffect, useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { useNavigate, } from "react-router-dom";
import usePageTitle from "services/hooks/UsePageTitle";
import utils from "utils/Utils";
import {
    ArrowRouting24Filled,
    Box24Regular,
    Box24Filled,
    Flash24Regular,
    Flash24Filled,
    BuildingShop24Filled,
    DocumentSignature24Filled,
    Flag24Filled,
    Location24Filled,
    Money24Filled,
    Save20Regular,
    Add20Regular
} from "@fluentui/react-icons";
import { useMediaQuery } from "react-responsive";
import api from "services/api";

export default function NewOrderDetailsPage() {

    const navigate = useNavigate();
    const { newOrderData, setNewOrderData, resetOrderData } = useNewOrder();

    let isOrderCreated = false;

    const isScreenSizeHD = useMediaQuery({ query: '(min-width: 968px)' })

    usePageTitle("Novo pedido - Adicionar detalhes");

    const { handleSubmit, getValues, watch, control } = useForm({
        defaultValues: {
            ...newOrderData.order,
            pickup: {
                address: newOrderData.route?.origin,
            },
            delivery: {
                address: newOrderData.route?.destination
            }
        },
    });

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    const createOrder = async (data) => {
        setLoading(true);
        setError(null);
        try {
            await api.post(`/orders/${newOrderData.type}`, data);
            isOrderCreated = true;
            resetOrderData();
            navigate('/orders', { replace: true });
        }
        catch (err) {
            setError(err);
        }
        finally {
            setLoading(false);
        }
    }


    useEffect(() => {
        if (!newOrderData.order?.company?.companyId || !newOrderData.order?.contract?.contractId) {
            navigate('/orders/new', { replace: true });
        }
        else {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        return () => {
            if (isOrderCreated) {
                const currentData = getValues();
                setNewOrderData((prev) => ({
                    ...prev,
                    order: currentData,
                }));
            }
        };
    }, [getValues, setNewOrderData]);

    useEffect(() => {
        const currentData = getValues();
        setNewOrderData((prev) => ({
            ...prev,
            order: currentData
        }));
    }, [setNewOrderData]);

    const Loading = () => <div
        style={{
            display: 'grid',
            height: 'calc(100vh - var(--app-header-height)'
        }}>
        <Spinner size="extra-large" label={'Salvando pedido'} labelPosition="below" />
    </div>

    const Row = ({ icon, header, body }) => (<div
        style={{
            display: 'grid',
            gridTemplateColumns: 'auto 1fr',
            gap: '6px',
            alignItems: 'center'
        }}>
        {icon}
        <div
            style={{
                display: 'grid'
            }}>
            <Caption1
                style={{
                    opacity: '0.7'
                }}>{header}</Caption1>
            <Body1Strong>{" "}{body}</Body1Strong>
        </div>
    </div>)

    return loading
        ? <Loading />
        : (<div
            style={{
                padding: '12px 32px',
                maxWidth: '1020px',
                marginLeft: 'auto',
                marginRight: 'auto',
            }}>

            <CustomDialog
                isOpen={error}
                onOpenChange={() => setError(null)}
                closeButtonText={'Fechar'}
            >
                <ErrorState error={error} />
            </CustomDialog>

            <Title3>Detalhes da entrega</Title3>

            <div
                style={{
                    display: 'flex',
                    marginTop: '4px',
                    flexDirection: 'row-reverse',
                    alignItems: 'flex-start',
                    gap: '12px'
                }}>
                <Card appearance="outline">
                    <CardHeader
                        header={<Subtitle2>Trajeto e contrato</Subtitle2>}
                        action={<Link onClick={() => navigate(-1)} >Editar</Link>}
                    />

                    <CardPreview>
                        <div>
                            <Divider />
                        </div>
                    </CardPreview>

                    <CardHeader
                        header={<div
                            style={{
                                display: 'grid',
                                gap: '4px'
                            }}>
                            <Row
                                icon={<Location24Filled color="var(--vai-vuado-color)" />}
                                header='Origem'
                                body={utils.formatAddress(newOrderData.route.origin)}
                            />

                            <Row
                                icon={<Flag24Filled color="#34C759" />}
                                header='Destino'
                                body={utils.formatAddress(newOrderData.route.destination)}
                            />
                        </div>}
                    />

                    <CardPreview
                        style={{
                            margin: '0px -12px'
                        }}>
                        <div>
                            <Divider />
                        </div>
                    </CardPreview>

                    <CardHeader
                        header={<Row
                            icon={<Subtitle1>{newOrderData.order.companyId}</Subtitle1>}
                            header='Empresa'
                            body={newOrderData.order.company.name}
                        />}
                        action={<Subtitle1>{`R$ ${newOrderData.route.cost.toFixed(2)}`}</Subtitle1>}
                    />

                    <CardHeader
                        header={<Row
                            icon={<Subtitle1>{newOrderData.order.contractId}</Subtitle1>}
                            header='Contrato'
                            body={newOrderData.order.contract.name}
                        />}
                        action={<Subtitle1>{`${(newOrderData.route.distanceInMeters / 1000).toFixed(2)} km`}</Subtitle1>}
                    />
                    {/* <Row
                        icon={<BuildingShop24Filled color="var(--colorPaletteSteelBorderActive)" />}
                        header='Empresa'
                        body={newOrderData.order.company.name}
                    />

                    <Row
                        icon={<DocumentSignature24Filled color="var(--colorPaletteCornflowerBorderActive)" />}
                        header='Contrato'
                        body={newOrderData.order.contract.name}
                    />

                    <Row
                        icon={<ArrowRouting24Filled color="var(--colorPalettePlumBorderActive)" />}
                        header='Distância'
                        body={`${(newOrderData.route.distanceInMeters / 1000).toFixed(2)} km`}
                    />

                    <Row
                        icon={<Money24Filled color="var(--colorPalettePurpleBorderActive)" />}
                        header='Valor'
                        body={`R$ ${newOrderData.route.cost.toFixed(2)}`}
                    /> */}



                    <CardPreview
                        style={{
                            margin: '0px -12px'
                        }}>
                        <div>
                            <Divider />
                        </div>
                    </CardPreview>
                    <form onSubmit={handleSubmit(createOrder)}>
                        <Field>
                            <Button
                                appearance="primary"
                                shape="circular"
                                type="submit"
                                icon={<Add20Regular />}>Criar pedido</Button>
                        </Field>
                    </form>
                </Card>

                <div>
                    <Card appearance="outline">
                        <div
                            style={{ display: 'flex', flexWrap: 'wrap', gap: '10px' }}>
                            <div style={{ flex: '1', minWidth: '250px' }}>
                                <Controller
                                    name="description"
                                    control={control}
                                    render={({ field }) => (<Field
                                        label="Descrição"
                                        required>
                                        <Input placeholder="Exemplo: Fone de ouvido sem fio"
                                            onChange={(_, data) => field.onChange(data.value)}
                                            value={field.value} />
                                    </Field>)} />
                            </div>
                            <div
                                style={{ flex: '1', minWidth: '250px' }}>
                                <Controller
                                    name="customerName"
                                    control={control}
                                    render={({ field }) => (<Field
                                        label="Cliente"
                                        required>
                                        <Input
                                            placeholder="Ex: Didi Mocó Sonrisal Colesterol Novalgino Mufumbbo"
                                            onChange={(_, data) => field.onChange(data.value)}
                                            value={field.value} />
                                    </Field>)} />
                            </div>
                        </div>

                        <div
                            style={{
                                display: 'grid',
                                gap: '4px'
                            }}>

                            <Field
                                required
                                label='Tipo de pedido'>
                                <RadioGroup
                                    layout={isScreenSizeHD ? "horizontal" : "vertical"}
                                    value={newOrderData.type}
                                    onChange={(_, data) => {
                                        setNewOrderData(prev => ({ ...prev, type: data.value }))
                                    }}
                                    style={{

                                        gap: '2px'
                                    }}>
                                    <Radio
                                        color="red"
                                        value="Standard"
                                        style={{
                                            border: `1px solid ${newOrderData.type === 'Standard' ? 'var(--colorPaletteBlueBorderActive)' : 'transparent'}`,
                                            borderRadius: '4px'
                                        }}
                                        label={
                                            <>
                                                <div
                                                    style={{
                                                        display: 'flex',
                                                        gap: '2px',
                                                        alignItems: 'center'
                                                    }}>

                                                    {newOrderData.type === 'Standard' ? <Box24Filled color="var(--colorPaletteBlueBorderActive)" /> : <Box24Regular color="var(--colorPaletteBlueBorderActive)" />}
                                                    <Body1Strong color={newOrderData.type === 'Standard' ? 'var(--colorPaletteBlueBorderActive)' : 'transparent'}
                                                        style={{
                                                            color: newOrderData.type === 'Standard' ? 'var(--colorPaletteBlueBorderActive)' : ''
                                                        }}
                                                    >Padrão</Body1Strong>
                                                </div>
                                                <Caption1
                                                    style={{
                                                        color: newOrderData.type === 'Standard' ? 'var(--colorPaletteBlueBorderActive)' : ''
                                                    }}>Entrega padrão com prazo de até 24 horas. Entregas padrão restantes: {newOrderData.order.contract.totalStandardDeliveries - newOrderData.order.contract.currentStandardDeliveries}</Caption1>
                                            </>
                                        }
                                    />
                                    <Radio
                                        value="Express"
                                        style={{
                                            border: `1px solid ${newOrderData.type === 'Express' ? 'var(--colorPaletteDarkOrangeBorderActive)' : 'transparent'}`,
                                            borderRadius: '4px'
                                        }}
                                        label={
                                            <>
                                                <div
                                                    style={{
                                                        display: 'flex',
                                                        gap: '2px',
                                                        alignItems: 'center'
                                                    }}>
                                                    {newOrderData.type === 'Express' ? <Flash24Filled color="var(--colorPaletteDarkOrangeBorderActive)" /> : <Flash24Regular color="var(--colorPaletteDarkOrangeBorderActive)" />}
                                                    <Body1Strong color={newOrderData.type === 'Express' ? 'var(--colorPaletteDarkOrangeBorderActive)' : 'transparent'}
                                                        style={{
                                                            color: newOrderData.type === 'Express' ? 'var(--colorPaletteDarkOrangeBorderActive)' : ''
                                                        }}
                                                    >Expressa</Body1Strong>
                                                </div>
                                                <Caption1 style={{
                                                    color: newOrderData.type === 'Express' ? 'var(--colorPaletteDarkOrangeBorderActive)' : ''
                                                }}>Entrega expressa com prazo de até 8 horas. Entregas expressas restantes: {newOrderData.order.contract.totalExpressDeliveries - newOrderData.order.contract.currentExpressDeliveries}</Caption1>
                                            </>
                                        }
                                    />
                                </RadioGroup>
                            </Field>

                            <CardPreview
                                style={{
                                    margin: '12px -12px'
                                }}>
                                <div>
                                    <Divider></Divider>
                                </div>
                            </CardPreview>

                            <Controller
                                name="payment.type"
                                control={control}
                                render={({ field }) => <Field
                                    required
                                    label={'Tipo de pagamento'}>
                                    <RadioGroup
                                        {...field}
                                        required
                                        layout={isScreenSizeHD ? "horizontal-stacked" : 'vertical'}>
                                        <Radio value='Money' label='Dinheiro' />
                                        <Radio value='Debit' label='Cartão de débito' />
                                        <Radio value='Credit' label='Cartão de crédito' />
                                        <Radio value='Pix' label='Pix' />
                                    </RadioGroup>
                                </Field>
                                } />

                            <Controller
                                name="payment.status"
                                control={control}
                                render={({ field }) => <Field
                                    required
                                    label={'Estado do pagamento'}>
                                    <RadioGroup
                                        {...field}
                                        required
                                        layout={isScreenSizeHD ? "horizontal-stacked" : 'vertical'}>
                                        <Radio value='Unpaid' label='Não pago' />
                                        <Radio value='Paid' label='Pago' />
                                    </RadioGroup>
                                </Field>
                                } />

                            <div
                                style={{
                                    display: 'grid',
                                    gridTemplateColumns: 'auto 1fr',
                                    gap: '4px'
                                }}>
                                <Controller
                                    name="payment.installments"
                                    control={control}
                                    render={({ field }) =>
                                        <Field
                                            label={'Parcelas'}>
                                            <Select
                                                disabled={watch('payment.type') !== 'Credit'}
                                                {...field}
                                                value={field.value}
                                                onChange={(_, d) => field.onChange(d.value)}>
                                                {[1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12].map(p => (<option key={p} text={p} value={p}>{p}</option>))}
                                            </Select>
                                        </Field>
                                    }
                                />

                                <Controller
                                    name="payment.amount"
                                    control={control}
                                    render={({ field }) =>
                                        <CurrencyInput
                                            {...field}
                                            maxLength={10}
                                            required
                                            label='Valor'
                                            showButtons />
                                    }
                                />
                            </div>
                        </div>

                        <CardPreview
                            style={{
                                margin: '0px -12px'
                            }}>
                            <div>
                                <Divider />
                            </div>
                        </CardPreview>

                        <Controller
                            name="comments"
                            control={control}
                            render={({ field }) => (<Field
                                label="Comentários">
                                <Textarea
                                    resize="vertical"
                                    maxLength={1000}
                                    placeholder="Exemplo: instruções para o entregador"
                                    onChange={(_, data) => field.onChange(data.value)}
                                    value={field.value} />
                            </Field>)} />

                    </Card>
                </div>
            </div>
        </div>
        )
}