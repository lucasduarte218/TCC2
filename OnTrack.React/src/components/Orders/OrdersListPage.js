import {
    Avatar,
    Body1Strong,
    Button,
    Caption1,
    Link,
    MenuItem,
    TableCellActions,
    TableCellLayout,
    Title2,
    Tooltip
} from "@fluentui/react-components";
import {
    Edit16Regular,
    Delete16Regular,
    MoreHorizontal16Regular,
    Info16Regular,
    Box20Filled,
    Flash20Filled,
} from "@fluentui/react-icons";
import { OrderActionsContext } from "components/Context";
import { EntityProvider } from "components/Context/EntityContext";
import FooterInfo from "components/DataGrid/FooterInfo";
import ResizableDataGrid from "components/DataGrid/ResizableDataGrid";
import {
    DeleteItemModal,
    OrderStatusIcon,
    PopupMenu,
    OrderDetailDrawer
} from "components/export";
import { useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import usePageTitle from "services/hooks/UsePageTitle";
import utils from "utils/Utils";
import OrderListCommandBar from "./OrderListCommandBar";
import DeliveryWindowHoverCard from "components/DeliveryWindows/CardHovers/DeliveryWindowHoverCard";
import { useOrderActions } from "components/Context/Orders/OrderActionsContext";

export default function OrdersListPage() {

    const pageKeyOptions = "OrdersListPageView_FilterOptions";

    usePageTitle('Pedidos')

    return (
        <EntityProvider endpoint={'/orders'} pageKeyOptions={pageKeyOptions}>
            <OrderListBody />
        </EntityProvider>
    )
}

function OrderListBody() {

    const columnResizeOptionKey = "OrdersListPageView_ColumnsOptions";

    const { viewOrderDetails } = useOrderActions();

    const columns = [
        {
            columnId: 'orderId',
            renderHeaderCell: () => <Body1Strong>ID</Body1Strong>,
            renderCell: (order) => <Caption1 style={{
                opacity: '0.7'
            }}>{order.orderId}</Caption1>,
            compare: (_, __) => 0
        },
        {
            columnId: 'description',
            renderHeaderCell: () => <Body1Strong>Descrição</Body1Strong>,
            renderCell: (order) => <TableCellLayout truncate>
                {order.description}
                <TableCellActions>
                    <PopupMenu
                        header={<Button
                            appearance="primary"
                            size="small"
                            icon={<MoreHorizontal16Regular />} />}>
                        <MenuItem
                            onClick={_ => viewOrderDetails(order.orderId)}
                            icon={<Info16Regular />}
                        >Detalhes</MenuItem>
                        <MenuItem
                            onClick={_ => navigate(`/orders/${order.orderId}`)}
                            icon={<Edit16Regular />}
                        >Editar</MenuItem>

                        <MenuItem icon={<Delete16Regular />}
                            onClick={_ => setOrderToDelete(order)}
                        >Deletar</MenuItem>
                    </PopupMenu>
                </TableCellActions>
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'type',
            renderHeaderCell: () => <Body1Strong>Tipo</Body1Strong>,
            renderCell: (order) => <TableCellLayout
                truncate
                media={order.type === "Express"
                    ? <Flash20Filled color="var(--colorPaletteDarkOrangeBorderActive)" />
                    : <Box20Filled color="var(--colorPaletteBlueBorderActive)" />}>
                <Caption1>{utils.orderTypeMap[order.type]}</Caption1>
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'company',
            renderHeaderCell: () => <Body1Strong>Empresa</Body1Strong>,
            renderCell: (order) => <TableCellLayout truncate>
                {order.company.name}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'customer',
            renderHeaderCell: () => <Body1Strong>Cliente</Body1Strong>,
            renderCell: (order) => <TableCellLayout
                truncate
                media={<Avatar
                    name={order.customerName}
                    color="colorful"
                />}>
                <Caption1>
                    <span className="text-overflow-nowrap">
                        {order.customerName}
                    </span>
                </Caption1>
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'status',
            renderHeaderCell: () => <Body1Strong>Status</Body1Strong>,
            renderCell: (order) => <TableCellLayout
                media={<OrderStatusIcon
                    disableTooltip
                    color={'colorful'}
                    size={20}
                    status={order.status} />}>
                <Caption1>
                    <span className="text-overflow-nowrap">
                        {utils.orderStatusMap[order.status]}
                    </span>
                </Caption1>
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'pickup',
            renderHeaderCell: () => <Body1Strong>Rota de coleta</Body1Strong>,
            renderCell: (order) => <TableCellLayout>
                {order.pickup.deliveryWindowId && <DeliveryWindowHoverCard
                    deliveryWindowId={order.pickup.deliveryWindowId}>
                    Rota {order.pickup.deliveryWindowId}
                </DeliveryWindowHoverCard>}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'delivery',
            renderHeaderCell: () => <Body1Strong>Rota de entrega</Body1Strong>,
            renderCell: (order) => <TableCellLayout>
                {order.delivery.deliveryWindowId && <DeliveryWindowHoverCard
                    deliveryWindowId={order.delivery.deliveryWindowId}>
                    Rota {order.delivery.deliveryWindowId}
                </DeliveryWindowHoverCard>}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'createdAt',
            renderHeaderCell: () => <Body1Strong>Data de criação</Body1Strong>,
            renderCell: (order) => <TableCellLayout truncate>
                <Tooltip content={utils.formatDate(order.createdAt)}>
                    <Caption1>
                        <span className="text-overflow-nowrap">
                            {utils.formatDateOnly(order.createdAt)}
                        </span>
                    </Caption1>
                </Tooltip>
            </TableCellLayout>,
            compare: (_, __) => 0
        },
    ];

    const columnSizingOptions = utils.getData(columnResizeOptionKey, localStorage) ?? {
        autoFitColumns: true,
        orderId: {
            minWidth: 30,
            defaultWidth: 30,
            idealWidth: 30,
        },
        description: {
            defaultWidth: 250,
            minWidth: 160,
            idealWidth: 270,
        },
        type: {
            defaultWidth: 120,
            minWidth: 100,
            idealWidth: 150,
        },
        company: {
            defaultWidth: 180,
            minWidth: 120,
            idealWidth: 180,
        },
        customer: {
            defaultWidth: 180,
            minWidth: 120,
            idealWidth: 180,
        },
        status: {
            defaultWidth: 180,
            minWidth: 120,
            idealWidth: 180,
        },
        pickup: {
            defaultWidth: 150,
            minWidth: 120,
            idealWidth: 150,
        },
        delivery: {
            defaultWidth: 150,
            minWidth: 120,
            idealWidth: 150,
        },
        createdAt: {
            defaultWidth: 180,
            minWidth: 120,
            idealWidth: 180,
        },
    };

    const navigate = useNavigate();


    const [orderToDelete, setOrderToDelete] = useState(null);

    return (
        <div>
            <DeleteItemModal
                item={orderToDelete}
                onOpenChanged={() => setOrderToDelete(null)} />

            <div style={{
                padding: '8px 8px 6px 8px',
                minHeight: 'calc(100vh - var(--app-header-height) - 14px)',
                gap: '4px',
                display: 'flex',
                flexDirection: 'column',
                justifyContent: 'space-between',
            }}>
                <div>
                    <Title2>Pedidos</Title2>

                    <OrderListCommandBar />
                </div>
                <div
                    style={{
                        display: 'grid',
                        height: 'calc(100vh - 205px)',
                        alignContent: 'start',
                        minHeight: '150px'
                    }}>
                    <ResizableDataGrid
                        columns={columns}
                        columnSizingOptions={columnSizingOptions}
                        columnResizeOptionKey={columnResizeOptionKey}
                    />
                </div>

                <FooterInfo />
            </div>
        </div>
    )
}