import { useNavigate } from "react-router";
import {
    Card,
    CardHeader,
    Tooltip,
    Title3,
    Caption1,
    Subtitle2,
    MenuDivider,
    MenuItem,
    Button,
    Image,
    CardFooter,
    Divider,
    Subtitle1,
    Persona,
    Caption2
} from "@fluentui/react-components";
import {
    Delete16Regular,
    Edit16Regular,
    MoreHorizontal16Regular,
    Money20Regular,
    ArrowMinimizeVertical20Filled,
    ArrowMaximizeVertical20Regular,
    Open16Regular,
    Location12Filled,
    Payment20Regular,
    CreditCardClock20Regular,
    CheckmarkCircle16Filled,
} from "@fluentui/react-icons";
import api from "../../services/api";
import utils from "../../utils/Utils";
import PopupMenu from "../UtilsComponents/Menu/PopupMenu";
import { useState } from "react";
import OrderStatusTimeline from "./Timeline/OrderStatusTimeline";

export default function OrderCardItem({ order, onEditRequested, onDeleteRequested, ...props }) {

    const navigate = useNavigate();

    const [isExpanded, setIsExpanded] = useState(false);
    const [showExpandButton, setShowExpandButton] = useState(false);

    const resumeAddress = (address) => {
        if (!address) return "";
        let resume = [address.district, address.city].filter(x => x).join(", ");
        return resume;
    }

    const Header = () => (<Subtitle2><span className="text-overflow-nowrap">{order.description}</span></Subtitle2>)

    const HeaderDescription = () => (<>
        <Caption1>
            <div style={{
                backgroundColor: utils.orderStatusColorMap[order.status],
                color: 'var(--colorNeutralBackground1)',
                border: `1px solid ${utils.orderStatusColorMap[order.status]}`,
                padding: '1px 6px',
                width: '90px',
                borderRadius: '12px',
                textAlign: 'center'
            }}>
                {utils.orderStatusMap[order.status]}
            </div>
        </Caption1>
        <div style={{ display: 'flex', alignItems: 'center' }}>
            <Caption1 style={{ opacity: '0.6', marginLeft: '4px', alignSelf: 'center' }}>
                há {utils.formatTimeSpan(order.updatedAt)}
            </Caption1>
        </div>
    </>)

    const HeaderActions = () => (
        [
            <PopupMenu key={1} header={
                <Tooltip content="Mais opções" showDelay={1000}>
                    <Button
                        appearance="subtle"
                        icon={<MoreHorizontal16Regular />}
                        aria-label="Mais opções"
                    /></Tooltip>}>
                <MenuItem icon={<Open16Regular />} onClick={() => navigate('/orders/' + order.orderId, { state: { order } })}>Abrir</MenuItem>
                <MenuItem disabled={!order.destination?.latitude} onClick={(_) => {
                    const { origin, destination } = order;
                    let url = 'https://www.google.com/maps/dir/?api=1';

                    if (origin?.latitude) {
                        url += `&origin=${origin.latitude},${origin.longitude}`;
                    }

                    if (destination?.latitude) {
                        url += `&destination=${destination?.latitude},${destination?.longitude}`;
                    }
                    window.open(url);
                }}
                    icon={<Image width={20} height={20} src="/assets/map-icons/google-maps-icon.png"></Image>}
                >Abrir no Google Maps</MenuItem>
                {onEditRequested && <MenuItem icon={<Edit16Regular />} onClick={onEditRequested}>Editar</MenuItem>}
                {/* {order.status !== 'Delivered' && <MenuItem onClick={() => {
                    updateOrderStatus(order.orderId, 'delivered');
                    order.status = "Delivered";
                }} >Marcar como entregue</MenuItem>} */}
                <MenuDivider />
                {onDeleteRequested && <MenuItem icon={<Delete16Regular />} onClick={() => onDeleteRequested(order)} >Excluir</MenuItem>}
            </PopupMenu>,
        ]
    )

    const Body = () => (
        <div>
            <Divider appearance="subtle" />
            <div style={{
                display: 'grid',
                gridTemplateColumns: '1fr auto 1fr',
                justifyItems: 'stretch',
                gap: '6px',
                padding: '6px',
                border: '0px solid red'
            }}>
                <div style={{ display: 'grid' }}>
                    <Caption1>
                        <span style={{ opacity: '0.7' }}>Pagamento</span>
                    </Caption1>
                    <Subtitle2>{utils.formatCurrency(order.payment.amount)}</Subtitle2>

                    <div style={{
                        display: 'flex',
                        gap: '6px',
                        alignItems: 'center',
                    }}>
                        <PaymentIcon type={order.payment.type} />

                        <Caption1>{utils.paymentOrderTypes[order.payment.type]}</Caption1>

                        {order.payment.status === "Paid" &&
                            <Tooltip content={'Pago'} showDelay={500}>
                                <CheckmarkCircle16Filled color="var(--colorPaletteGreenBackground3)" />
                            </Tooltip>}
                    </div>
                </div>

                <Divider vertical appearance="subtle" style={{ height: '100%' }} />

                <div style={{ display: 'grid' }}>
                    <Caption1>
                        <span style={{ opacity: '0.7' }}>Rota</span>
                    </Caption1>
                    <Subtitle2>{order.deliveryWindow ? (`#${order.deliveryWindow.deliveryWindowId} - ${order.deliveryWindow.description}`) : <i>[Sem rota]</i>}</Subtitle2>
                    <Tooltip content={'Entregador'} showDelay={'1000'}>
                        <Persona size="extra-small"
                            avatar={{ color: "colorful", "aria-hidden": true }}
                            name={order.deliveryWindow?.courier?.name}
                            primaryText={""}
                            tertiaryText={order.deliveryWindow?.courier?.name ?? "[Sem entregador]"}
                        />
                    </Tooltip>
                </div>
            </div>
            <Divider appearance="subtle" />
            <div style={{
                display: 'grid',
                gridTemplateColumns: '1fr auto 1fr',
                justifyItems: 'stretch',
                gap: '6px',
                padding: '6px',
                border: '0px solid red'
            }}>
                <div style={{ display: 'grid' }}>
                    <Caption1>
                        <span style={{ opacity: '0.7' }}>Empresa</span>
                    </Caption1>
                    <Subtitle2>{order.company?.name ?? <i>[Sem empresa]</i>}</Subtitle2>
                </div>
                <Divider vertical appearance="subtle" style={{ height: '100%' }} />
                <div style={{ display: 'grid' }}>
                    <Caption1>
                        <span style={{ opacity: '0.7' }}>Cliente</span>
                    </Caption1>
                    <Subtitle2>{order.customerName}</Subtitle2>
                </div>
            </div>
            <Divider appearance="subtle" />
        </div>
    )

    const PaymentIcon = ({ type }) => (
        <div style={{
            display: 'grid',
        }}>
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
                </svg>}

        </div>)

    const FooterCompact = () => (
        <div
            style={{
                display: 'flex',
                gap: '6px',
                width: '100%',
                alignItems: 'center',
                justifyContent: 'space-between'
            }}>
            <div
                style={{
                    display: 'flex',
                    gap: '6px',
                    alignItems: 'center',
                    color: 'var(--colorBrandForeground2)'
                }}>
                {resumeAddress(order.destination) && <Location12Filled />}
                <Caption1><b>{resumeAddress(order.destination)}</b></Caption1>
            </div>

            <Caption1 style={{ color: 'var(--colorBrandForeground2)' }}>{order.deliveryWindow?.description}</Caption1>
        </div>)

    const FooterActions = () => (<Tooltip
        content={isExpanded ? "Compactar" : "Expandir"}
        showDelay={1000}>
        <Button
            appearance={isExpanded ? "primary" : "subtle"}
            icon={isExpanded ? <ArrowMinimizeVertical20Filled /> : <ArrowMaximizeVertical20Regular />}
            onClick={() => setIsExpanded(prev => !prev)}
        />
    </Tooltip>)

    return <Card {...props}>
        <CardHeader header={<Header />}
            image={<Title3>{order.orderId}</Title3>}
            description={<HeaderDescription />}
            action={<HeaderActions />} />
        {isExpanded && <div>
            <Divider appearance="subtle" />
            <OrderStatusTimeline order={order} />
            <Body />
        </div>}
        {!isExpanded && <Divider appearance="subtle" />}
        <CardFooter action={<FooterActions />}>
            <FooterCompact />
        </CardFooter>
    </Card >
}

async function updateOrderStatus(orderId, status) {
    try {
        await api.put(`/aorders/${orderId}`, {
            status
        });
    }
    catch { }
}
