import React, {
    forwardRef,
    useEffect,
    useImperativeHandle,
    useState
} from "react";
import {
    Body1Strong,
    Body2,
    Button,
    Caption1,
    Card,
    CardHeader,
    Divider,
    Drawer,
    DrawerBody,
    DrawerHeader,
    DrawerHeaderTitle,
    MessageBar,
    MessageBarBody,
    MessageBarTitle,
    Skeleton,
    SkeletonItem,
    Spinner,
    Subtitle1,
    Title3,
    Tooltip
} from "@fluentui/react-components";

import {
    Box24Filled,
    Building16Filled,
    CheckmarkCircle16Filled,
    Circle16Filled,
    CreditCardClock20Regular,
    Dismiss24Regular,
    Flag16Filled,
    Flash24Filled,
    Location16Filled,
    Map16Regular,
    Money16Filled,
    Money20Regular,
    MoneyCalculatorFilled,
    New16Filled,
    Payment20Regular,
    Person16Filled,
    Ruler16Filled
} from "@fluentui/react-icons";

import DeliveryWindowHoverCard from "components/DeliveryWindows/CardHovers/DeliveryWindowHoverCard";
import { ErrorState, OrderStatusIcon } from "components/export";
import MapComponent from "components/Maps/MapComponent";
import OrderStatusTimeline from "components/Orders/Timeline/OrderStatusTimeline";
import { useQuery } from "@tanstack/react-query";
import api from "services/api";
import utils from "utils/Utils";
import { queryClient } from "services/queryClient";
import { ApiResponse } from "types";
import { ExtendedOrder } from "./types";

interface OrderDetailsDrawerProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    orderId: number | null;
    result: any | null;
}

interface OrderDetailsDrawerRef {
    // Não precisa de ações especiais para este drawer, apenas exibição
}

const OrderDetailsDrawer = forwardRef<OrderDetailsDrawerRef, OrderDetailsDrawerProps>(
    ({ open, onOpenChange, orderId }, ref) => {
        const isMapDisabled = true;
        const [error, setError] = useState<string | null>(null);
        const [isBusy, setIsBusy] = useState<boolean>(false);

        const {
            refetch: fetchOrderData,
            data: order,
            isFetching: fetching,
            error: fetchError,
            isStale: isOrderQueryStale,
        } = useQuery<ExtendedOrder>({
            queryKey: ["getOrderById", orderId],
            queryFn: async ({ signal }) => {
                try {
                    if (!orderId) throw new Error("ID do pedido é necessário para buscar os dados");

                    const response = await api.get<ApiResponse<ExtendedOrder>>(`/orders/${orderId}`, { signal });
                    const order = response.data.data;
                    return order;
                } catch (error: any) {
                    throw new Error(error.response?.data?.message || "Erro ao buscar dados do pedido");
                }
            },
            enabled: !!orderId && open,
            staleTime: 1000 * 60 * 5,
            retry: false,
        });

        useEffect(() => {
            if (fetchError)
                setError(fetchError.message || "Erro ao buscar dados do pedido.");
            else
                setError(null);
        }, [fetchError]);

        useEffect(() => {
            setIsBusy(fetching);
        }, [fetching]);

        useEffect(() => {
            if (!open) {
                return;
            }

            if (orderId && ((!order || isOrderQueryStale))) {
                fetchOrderData();
            }

            return () => {
                queryClient.cancelQueries({
                    queryKey: ["getOrderById", orderId]
                });
            }
        }, [open, orderId, fetchOrderData, order, isOrderQueryStale]);

        // Implementação vazia já que este drawer é apenas para exibição
        useImperativeHandle(ref, () => ({}));

        const openGoogleMaps = (origin: any, destination: any) => {
            let url = 'https://www.google.com/maps/dir/?api=1';

            if (origin?.latitude) {
                url += `&origin=${origin.latitude},${origin.longitude}`;
            }

            if (destination?.latitude) {
                url += `&destination=${destination?.latitude},${destination?.longitude}`;
            }
            window.open(url);
        };

        const BodyLoading = () => (
            <DrawerBody
                style={{
                    padding: '4px 0px',
                }}>
                <Divider />
                <div
                    style={{
                        display: 'grid',
                        gap: '4px',
                        padding: '6px 12px'
                    }}>
                    <Skeleton>
                        <div
                            style={{
                                display: 'grid',
                                gap: '4px'
                            }}>
                            <SkeletonItem size={40} />
                            <SkeletonItem size={128} />
                            <SkeletonItem size={36} />
                            <SkeletonItem size={36} />

                            <div style={{
                                margin: '8px 0px'
                            }}>
                                <Divider />
                            </div>

                            <div
                                style={{
                                    display: 'grid',
                                    gridTemplateColumns: '1fr 1fr',
                                    gap: '4px'
                                }}>
                                <SkeletonItem size={28} />
                                <SkeletonItem size={28} />
                                <SkeletonItem size={28} />
                                <SkeletonItem size={28} />
                                <SkeletonItem size={28} />
                                <SkeletonItem size={28} />
                            </div>

                            {/* ENTREGADOR */}

                            <div style={{
                                margin: '8px 0px'
                            }}>
                                <Divider />
                            </div>
                            <SkeletonItem size={28} />
                            <div
                                style={{
                                    display: 'grid',
                                    gridTemplateColumns: 'auto 1fr auto',
                                    gap: '4px',
                                    alignItems: 'center'
                                }}>
                                <SkeletonItem size={48} shape="circle" />
                                <SkeletonItem size={28} />
                                <SkeletonItem size={36} shape="circle" />
                            </div>

                            {/* PAGAMENTO */}

                            <div style={{
                                margin: '8px 0px'
                            }}>
                                <Divider />
                            </div>
                            <SkeletonItem size={28} />
                            <div
                                style={{
                                    display: 'grid',
                                    gridTemplateColumns: '1fr 1fr',
                                    gap: '4px'
                                }}>
                                <SkeletonItem size={28} />
                                <SkeletonItem size={28} />
                            </div>

                            {/* HISTÓRICO DOS PEDIDOS */}

                            <div style={{
                                margin: '8px 0px'
                            }}>
                                <Divider />
                            </div>
                            <SkeletonItem size={28} />
                            <div
                                style={{
                                    display: 'grid',
                                    gridTemplateColumns: 'auto 1fr',
                                    gap: '4px',
                                    alignItems: 'center'
                                }}>
                                <SkeletonItem shape="circle" size={48} />
                                <SkeletonItem size={16} />

                                <SkeletonItem shape="circle" size={48} />
                                <SkeletonItem size={16} />
                            </div>

                            {/* COMENTÁRIOS */}

                            <div style={{
                                margin: '8px 0px'
                            }}>
                                <Divider />
                            </div>
                            <SkeletonItem size={28} />
                            <SkeletonItem size={128} />
                        </div>
                    </Skeleton>
                </div>
            </DrawerBody>
        );

        type HeaderTextProps = {
            header?: string;
            text: React.ReactNode;
            icon?: React.ReactNode;
        };

        const HeaderText = ({ header, text, icon }: HeaderTextProps) => (
            <div style={{ display: 'grid' }}>
                <div style={{
                    display: 'grid',
                    gap: '2px',
                    gridTemplateColumns: 'auto 1fr',
                    alignItems: 'center',
                }}>
                    {icon}
                    <Caption1 style={{ opacity: '0.7' }}>{header}</Caption1>
                </div>
                <Body1Strong>{text}</Body1Strong>
            </div>
        );

        type PaymentIconProps = {
            type: string;
        };

        const PaymentIcon = ({ type }: PaymentIconProps) => (
            <div style={{ display: 'grid' }}>
                {type.localeCompare("Money", "pt-BR", { sensitivity: "base" }) === 0 && <Money20Regular />}
                {type.localeCompare("Credit", "pt-BR", { sensitivity: "base" }) === 0 && <CreditCardClock20Regular />}
                {type.localeCompare("Debit", "pt-BR", { sensitivity: "base" }) === 0 && <Payment20Regular />}
                {type.localeCompare("Pix", "pt-BR", { sensitivity: "base" }) === 0 &&
                    <svg width="16" height="16" viewBox="0 0 512 512" xmlns="http://www.w3.org/2000/svg">
                        <defs />
                        <g fill="var(--colorNeutralForeground1)" fillRule="evenodd">
                            <path d="M393.072 391.897c-20.082 0-38.969-7.81-53.176-22.02l-77.069-77.067c-5.375-5.375-14.773-5.395-20.17 0l-76.784 76.786c-14.209 14.207-33.095 22.019-53.179 22.019h-9.247l97.521 97.52c30.375 30.375 79.614 30.375 109.988 0l97.239-97.238h-15.123zm-105.049 74.327c-8.55 8.53-19.93 13.25-32.05 13.25h-.02c-12.12 0-23.522-4.721-32.05-13.25l-56.855-56.855c7.875-4.613 15.165-10.248 21.758-16.84l63.948-63.948 64.23 64.23c7.637 7.66 16.188 14.013 25.478 18.952l-54.439 54.46zM310.958 22.78c-30.374-30.374-79.613-30.374-109.988 0l-97.52 97.52h9.247c20.082 0 38.97 7.834 53.178 22.02l76.784 76.785c5.57 5.592 14.622 5.57 20.17 0l77.069-77.068c14.207-14.187 33.094-22.02 53.176-22.02h15.123l-97.239-97.237zm6.028 96.346l-64.23 64.23-63.97-63.97c-6.593-6.592-13.86-12.206-21.736-16.818l56.853-56.877c17.69-17.645 46.476-17.668 64.121 0l54.44 54.461c-9.292 4.961-17.842 11.315-25.479 18.974h.001z" />
                            <path d="M489.149 200.97l-58.379-58.377h-37.706c-13.838 0-27.394 5.635-37.185 15.426l-77.068 77.069c-7.202 7.18-16.623 10.77-26.067 10.77-9.443 0-18.885-3.59-26.066-10.77l-76.785-76.785c-9.792-9.814-23.346-15.427-37.207-15.427h-31.81L22.78 200.97c-30.374 30.375-30.374 79.614 0 109.988l58.095 58.074 31.81.021c13.86 0 27.416-5.635 37.208-15.426l76.784-76.764c13.925-13.947 38.208-13.924 52.133-.02l77.068 77.066c9.791 9.792 23.346 15.405 37.185 15.405h37.706l58.379-58.356c30.374-30.374 30.374-79.613 0-109.988zm-362.19 129.724c-3.763 3.786-8.942 5.917-14.273 5.917H94.302l-48.59-48.564c-17.689-17.69-17.689-46.476 0-64.143L94.3 175.296h18.385c5.331 0 10.51 2.154 14.295 5.918l74.74 74.74-74.761 74.74zm339.257-42.647l-48.848 48.87h-24.305c-5.309 0-10.508-2.155-14.251-5.92l-75.023-75.043 75.023-75.023c3.743-3.764 8.942-5.918 14.252-5.918h24.304l48.847 48.891c8.573 8.551 13.273 19.93 13.273 32.05 0 12.141-4.7 23.52-13.273 32.093z" />
                        </g>
                    </svg>
                }
            </div>
        );

        const Body = () => {
            if (isBusy || !order) {
                return <BodyLoading />;
            }

            return (
                <DrawerBody style={{ padding: '0px' }}>
                    <Divider />
                    <Card appearance="subtle">
                        <CardHeader
                            header={<div style={{
                                display: 'flex',
                                alignItems: 'center',
                                gap: '2px'
                            }}>
                                {order.type === 'Express' ? <Flash24Filled color="var(--colorPaletteDarkOrangeBorderActive)" /> : <Box24Filled color="var(--colorPaletteBlueBorderActive)" />}
                                <Body1Strong style={{ color: order.type === 'Express' ? 'var(--colorPaletteDarkOrangeBorderActive)' : "var(--colorPaletteBlueBorderActive)" }} >
                                    {utils.orderTypeMap[order.type]}
                                </Body1Strong>
                            </div>}
                            action={<div style={{
                                background: utils.orderStatusColorMap[order.status as keyof typeof utils.orderStatusColorMap],
                                color: 'var(--colorNeutralBackground1)',
                                padding: '4px 8px',
                                borderRadius: '6px',
                                display: 'flex',
                                alignItems: 'center',
                                gap: '4px',
                            }}>
                                <OrderStatusIcon color={null} disableTooltip={null} size={20} status={order?.status} />
                                <b>{utils.orderStatusMap[order?.status as keyof typeof utils.orderStatusMap] || order?.status}</b>
                            </div>}
                        />

                        <div style={{
                            borderRadius: '4px',
                            border: '1px solid var(--colorNeutralShadowKey)',
                            overflow: 'hidden',
                            height: '180px',
                            boxShadow: '0 2px 8px var(--colorNeutralShadowKeyDarker)',
                        }}>
                            {isMapDisabled
                                ? <div style={{
                                    background: 'linear-gradient(90deg, #d62b97, #3a0ca5)',
                                    opacity: '0.6',
                                    height: '100%',
                                    display: 'flex',
                                    alignItems: 'center',
                                    justifyContent: 'center',
                                    boxShadow: '0 0 10px rgba(0, 0, 0, 0.5)',
                                }}>
                                    <h1 style={{
                                        margin: 0,
                                        color: '#fff',
                                        textShadow: '2px 2px 4px rgba(0, 0, 0, 0.7)',
                                    }}>Map disabled</h1>
                                </div>
                                : <MapComponent
                                    encodedPolyline={order.route?.encodedPolyline}
                                    readonly
                                    margin={{
                                        top: -50,
                                        left: -50,
                                        right: -50,
                                        bottom: -50,
                                    }}
                                    darkMode={false}
                                    showHeadquarter={false}
                                    pinnedCoordinates={[]}
                                    fit={true}
                                    height={'100%'} />
                            }
                        </div>

                        <Button appearance="secondary" icon={<Map16Regular />} onClick={() => openGoogleMaps(order.pickup.address, order.delivery.address)} >Abrir no Google Maps</Button>

                        <Divider />

                        <div style={{
                            display: 'grid',
                            gridTemplateColumns: '1fr 1fr',
                            gap: '8px'
                        }}>
                            <HeaderText
                                header={'Origem'}
                                icon={<Location16Filled color="var(--vai-vuado-color)" />}
                                text={utils.formatAddress(order.pickup.address)}
                            />

                            <HeaderText
                                header={'Destino'}
                                icon={<Flag16Filled color="#34C759" />}
                                text={utils.formatAddress(order.delivery.address)}
                            />

                            {order.route?.distanceInMeters && <HeaderText
                                header='Distância'
                                icon={<Ruler16Filled color="var(--colorBrandForeground1)" />}
                                text={`${(order.route.distanceInMeters / 1000).toFixed(2)} km`} />}

                            {order.route?.price && <HeaderText
                                header={'Custo'}
                                icon={<Money16Filled color="var(--colorBrandForeground1)" />}
                                text={utils.formatCurrency(order.route.price)} />}

                            {order.route?.calculatedAt && <HeaderText
                                header={'Calculado em'}
                                icon={<MoneyCalculatorFilled color="var(--colorBrandForeground1)" />}
                                text={`${utils.formatDate(order.route.calculatedAt)}`} />}

                            <HeaderText
                                header={'Criado em'}
                                icon={<New16Filled color="var(--colorBrandForeground1)" />}
                                text={utils.formatDate(order.createdAt)}
                            />

                            {order.deliveredAt && <HeaderText
                                header={'Entregue'}
                                text={utils.formatDate(order.createdAt)}
                            />}

                            <HeaderText
                                header={'Cliente'}
                                icon={<Person16Filled color="var(--colorBrandForeground1)" />}
                                text={order.customerName}
                            />

                            <HeaderText
                                header={'Empresa'}
                                icon={<Building16Filled color="var(--colorBrandForeground1)" />}
                                text={order.company?.name || "N/A"}
                            />

                            <HeaderText
                                header={'Rota de coleta'}
                                icon={<Circle16Filled color={utils.shipmentTypeColorMap.Pickup} />}
                                text={order.pickup.deliveryWindowId ? <DeliveryWindowHoverCard
                                    deliveryWindowId={order.pickup.deliveryWindowId}>
                                    {`Rota ${order.pickup.deliveryWindowId}`}
                                </DeliveryWindowHoverCard> : <Caption1><i>Não definida</i></Caption1>}
                            />

                            <HeaderText
                                header={'Rota de entrega'}
                                icon={<Circle16Filled color={utils.shipmentTypeColorMap.Delivery} />}
                                text={order.delivery.deliveryWindowId ? <DeliveryWindowHoverCard
                                    deliveryWindowId={order.delivery.deliveryWindowId}>
                                    <span>{`Rota ${order.delivery.deliveryWindowId}`}</span>
                                </DeliveryWindowHoverCard> : <Caption1><i>Não definida</i></Caption1>}
                            />
                        </div>
                    </Card>

                    <Divider />

                    <Card appearance="subtle">
                        <CardHeader header={<Subtitle1>Pagamento</Subtitle1>} />
                        <div style={{
                            display: 'flex',
                            gap: '6px',
                            alignItems: 'center'
                        }}>
                            <HeaderText
                                text={`${order.payment.installments}x de ${utils.formatCurrency(order.payment.amount / order.payment.installments)} (${utils.formatCurrency(order.payment.amount)})`} />

                            <div style={{
                                display: 'flex',
                                gap: '6px',
                                alignItems: 'center',
                            }}>
                                <PaymentIcon type={order.payment.type} />
                                <Caption1>{utils.paymentOrderTypes[order.payment.type as keyof typeof utils.paymentOrderTypes]}</Caption1>
                                {order.payment.status === "Paid" &&
                                    <Tooltip content={'Pago'} relationship="label" showDelay={500}>
                                        <CheckmarkCircle16Filled color="var(--colorPaletteGreenBackground3)" />
                                    </Tooltip>
                                }
                            </div>
                        </div>
                    </Card>

                    <Divider />

                    <Card appearance="subtle">
                        <CardHeader header={<Subtitle1>Histórico de movimentação</Subtitle1>} />
                        <OrderStatusTimeline order={order} highlightItemIndex={0} />
                    </Card>

                    <Divider />

                    <Card appearance="subtle">
                        {order.comments && <CardHeader header={<Subtitle1>Comentários</Subtitle1>} />}
                        <Caption1>{order.comments}</Caption1>
                    </Card>
                </DrawerBody>
            );
        };

        return (
            <Drawer
                position="end"
                style={{
                    margin: '12px',
                    borderRadius: '8px',
                    width: '400px'
                }}
                open={open}
                onOpenChange={(_, data) => onOpenChange(data.open)}>
                <DrawerHeader style={{ padding: '12px 16px 4px 12px' }}>
                    <DrawerHeaderTitle
                        style={{
                            display: 'grid',
                            gridTemplateColumns: '1fr auto'
                        }}
                        heading={
                            isBusy ?
                                <Skeleton>
                                    <SkeletonItem size={32} />
                                </Skeleton>
                                : (
                                    <div style={{
                                        display: 'flex',
                                        alignItems: 'center',
                                        gap: '8px'
                                    }}>
                                        <Title3>{order?.orderId}</Title3>
                                        <Body2>{order?.description}</Body2>
                                    </div>
                                )
                        }
                        action={
                            <Button
                                appearance="subtle"
                                aria-label="Close"
                                icon={<Dismiss24Regular />}
                                onClick={() => onOpenChange(false)}
                            />
                        }
                    />
                </DrawerHeader>

                {
                    error ?
                        <ErrorState
                            error={error}
                            errorCode={null}
                            subtitle={null}
                            message={null}
                        />
                        : <Body />
                }
            </Drawer>
        );
    }
);

OrderDetailsDrawer.displayName = "OrderDetailsDrawer";

export default OrderDetailsDrawer;
