import {
    useEffect,
    useState
} from "react";
import {
    Body2,
    Button,
    Caption1,
    Caption1Strong,
    Card,
    CardHeader,
    Divider,
    Label,
    Skeleton,
    SkeletonItem,
    Subtitle1,
    Title3,
    Select,
    Combobox,
    Option,
    Field,
    RadioGroup,
    Radio,
    Link,
    Body1Strong,
    Dropdown
} from "@fluentui/react-components";
import {
    useParams,
} from "react-router-dom";
import utils from "utils/Utils";
import './OrderDetails.css'
import MapComponent from "components/Maps/MapComponent";
import usePageTitle from "services/hooks/UsePageTitle";
import {
    BackButton,
    ErrorState,
    TextBox,
    CurrencyInput,
    HeaderText,
} from "components/export";
import OrderStatusTimeline from "./Timeline/OrderStatusTimeline";
import { useOrderDetails } from "components/Context/OrderDetailsContext";
import { Controller, useForm } from "react-hook-form";
import { useMediaQuery } from "react-responsive";
import api from "services/api";

export default function OrderDetails() {


    const { order, setOrderId, error } = useOrderDetails();

    const { id } = useParams();
    const [isLoading, setIsLoading] = useState(true);
    const [submitError, setSubmitError] = useState(null);
    const [submitIsLoading, setSubmitIsLoading] = useState(false);
    const [showToast, setShowToast] = useState(false);

    const { control, handleSubmit, watch, reset } = useForm({
        defaultValues: {}
    });

    usePageTitle(`Pedido ${id} - ${order?.description ?? "Carregando"}`);

    useEffect(() => {
        if (id) {
            setOrderId(id);
        }
    }, []);

    useEffect(() => {
        const timeout = setTimeout(() => {
            if (order) {
                reset(order);
                setIsLoading(false);
            }
        }, 500);

        return () => clearTimeout(timeout);
    }, [order, reset]);

    if (error) {
        return <ErrorState error={error} />
    }

    const Row = ({ header, icon, text }) => (
        <div>
            {icon}
            <Caption1Strong>{header}:</Caption1Strong>
            {" "}
            <Caption1>{text}</Caption1>
        </div>
    )

    const mapPaymentData = (payment) => {
        return {
            amount: payment.amount,
            installments: payment.installments,
            type: payment.type,
            status: payment.status
        };
    };

    const onSubmit = async (data) => {
        setSubmitError(null);
        setSubmitIsLoading(true);

        try {
            let resposta;

            const paymentData = mapPaymentData(data.payment);

            resposta = await api.patch(`/orders/${id}/payment`, paymentData);

            if (resposta.status >= 200 && resposta.status <= 299) {

                setTimeout(() => {
                    window.location.reload();
                }, 3000);

                setShowToast(true);
            }

            setTimeout(() => {
                setShowToast(false);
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

    return (
        <>
            {showToast && (
                <div className="toast">
                    <p>'Informações atualizadas com sucesso!</p>
                </div>
            )}
            <div className='map-page-root'>
                {isLoading
                    ? (<div className='map-page-popup-root'>
                        <Card>
                            <Skeleton appearance="translucent" animation="pulse">
                                <div
                                    style={{
                                        display: 'grid',
                                        gap: '2px'
                                    }}>
                                    <SkeletonItem size={32} />
                                </div>
                            </Skeleton>
                        </Card>

                        {utils.range(6).map(index => (<Card key={index}>
                            <Skeleton appearance="translucent" animation="pulse">
                                <div
                                    style={{
                                        display: 'grid',
                                        gap: '2px'
                                    }}>
                                    <SkeletonItem size={32} />
                                    <SkeletonItem size={16} />
                                    <SkeletonItem size={16} />
                                    <SkeletonItem size={16} />
                                    <SkeletonItem size={16} />
                                </div>
                            </Skeleton>
                        </Card>))}
                    </div>)
                    :
                    (<div className='map-page-popup-root'>

                        <Card style={{
                            position: 'sticky',
                            top: 0,
                            zIndex: 2,
                        }} >
                            <CardHeader
                                image={<div
                                    style={{
                                        display: 'flex',
                                        gap: '4px',
                                        alignItems: 'center'
                                    }}>
                                    <BackButton appearance='subtle' />
                                    <Title3>{id}</Title3>
                                </div>}
                                header={<div
                                    style={{
                                        display: 'grid'
                                    }}>
                                    <Body2>{order?.description}</Body2>
                                </div>}
                            />
                        </Card>

                        <Card>
                            <CardHeader header={<Subtitle1>Rota</Subtitle1>} />

                            <Row
                                header='Distâcia'
                                text={`${(order.route?.distanceInMeters / 1000).toFixed(2)} km`}
                            />
                            <Row
                                header='Custo'
                                text={utils.formatCurrency(order.route?.price)}
                            />

                            <Row
                                header='Calculado'
                                text={utils.formatDate(order.route?.calculatedAt)}
                            />
                        </Card>

                        {/* <Card>
                        <CardHeader header={<Subtitle1>Pagamento</Subtitle1>} />
                        {JSON.stringify(order.payment, null, 4)}
                    </Card> */}

                        <form className="edit-order-page-root-container" onSubmit={handleSubmit(onSubmit)}>

                            <Card>
                                <CardHeader header={<Subtitle1>Pagamento</Subtitle1>} />

                                <div style={{ display: 'flex', flexDirection: 'column', gap: '16px' }}>


                                    {/* Valor */}
                                    <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
                                        <Caption1Strong as="label" htmlFor="valor" style={{ width: '40px' }}>
                                            Valor
                                        </Caption1Strong>
                                        <Controller
                                            name="payment.amount"
                                            control={control}
                                            render={({ field }) => (
                                                <CurrencyInput
                                                    {...field}
                                                    maxLength={10}
                                                    required
                                                />
                                            )}
                                        />
                                    </div>

                                    {/* Parcelas */}
                                    <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
                                        <Caption1Strong as="label" htmlFor="parcelas" style={{ width: '40px' }}>
                                            Parcelas
                                        </Caption1Strong>
                                        <Controller
                                            name="payment.installments"
                                            control={control}
                                            render={({ field }) =>
                                                <Field>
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
                                    </div>

                                    {/* Situação */}
                                    <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
                                        <Caption1Strong as="label" htmlFor="type" style={{ width: '40px' }}>
                                            Tipo
                                        </Caption1Strong>
                                        <Controller
                                            name="payment.type"
                                            control={control}
                                            render={({ field }) => (
                                                <Field required>
                                                    <Dropdown
                                                        {...field}
                                                        placeholder="Selecione o tipo de pagamento"
                                                        onOptionSelect={(event, data) => field.onChange(data.optionValue)}
                                                    >
                                                        <Option value="Money">Dinheiro</Option>
                                                        <Option value="Debit">Cartão de débito</Option>
                                                        <Option value="Credit">Cartão de crédito</Option>
                                                        <Option value="Pix">Pix</Option>
                                                    </Dropdown>
                                                </Field>
                                            )}
                                        />
                                    </div>
                                    <Controller
                                        name="payment.status"
                                        control={control}
                                        render={({ field }) => <Field
                                            required
                                            label={'Estado do pagamento'}>
                                            <RadioGroup
                                                {...field}
                                                required>
                                                <Radio value='Unpaid' label='Não pago' />
                                                <Radio value='Paid' label='Pago' />
                                            </RadioGroup>
                                        </Field>
                                        } />

                                </div>
                                <Button appearance="primary" style={{
                                    width: 'auto',
                                }} type='submit'> {'Atualizar'}</Button>
                            </Card>


                            <Card>
                                <CardHeader header={<Subtitle1>Histórico</Subtitle1>} />
                                <OrderStatusTimeline highlightItemIndex={0} />
                            </Card>


                            <Card>
                                <CardHeader header={<Subtitle1>Empresa</Subtitle1>} />

                                <Row
                                    header='Nome'
                                    text={order.company?.name}
                                />
                            </Card>

                            <Card>
                                <CardHeader header={<Subtitle1>Endereços</Subtitle1>} />
                                <Row
                                    header='Origem'
                                    text={utils.formatAddress(order.pickup.address)}
                                />

                                <Row
                                    header='Destino'
                                    text={utils.formatAddress(order.delivery.address)}
                                />

                                {/* <Divider>Coleta</Divider>
                        <Caption1>{JSON.stringify(order.pickup, null, 4)}</Caption1>
                        <Divider>Entrega</Divider>
                        <Caption1>{JSON.stringify(order.delivery, null, 4)}</Caption1> */}
                            </Card>

                        </form>
                    </div>)}



                {isLoading
                    ? <div>

                        <h1 style={{
                            margin: 0,
                            color: '#fff',
                            textShadow: '2px 2px 4px rgba(0, 0, 0, 0.7)',
                        }}></h1>
                    </div>
                    : <MapComponent
                        margin={{
                            left: 350
                        }}
                        height='100%'
                        encodedPolyline={order?.route?.encodedPolyline}
                        darkMode={utils.isDarkMode()}
                    />}
            </div>
        </>
    )
}