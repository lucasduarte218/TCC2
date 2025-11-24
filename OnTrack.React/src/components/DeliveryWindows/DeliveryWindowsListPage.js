import { useNavigate } from "react-router-dom";
import React, { useState } from "react";
import {
    Avatar,
    TableCellLayout,
    Title2,
    Body1Strong,
    TableCellActions,
    Button,
    MenuItem,
} from "@fluentui/react-components";
import {
    Edit16Regular,
    Delete16Regular,
    MoreHorizontal16Regular,
    Circle16Filled,
} from "@fluentui/react-icons";

import {
    DeleteItemModal,
    UserInfoModal,
    PopupMenu,
    DeliveryWindowActionsProvider,
} from "components/export";
import utils from "utils/Utils";
import usePageTitle from "services/hooks/UsePageTitle";
import { EntityProvider, useEntity } from "components/Context/EntityContext";
import FooterInfo from "components/DataGrid/FooterInfo";
import ResizableDataGrid from "components/DataGrid/ResizableDataGrid";
import DeliveryWindowListCommandBar from "./DeliveryWindowListCommandBar";
import { useDeliveryWindowActions } from "components/Context/DeliveryWindows/DeliveryWindowActionsContext";

export default function DeliveryWindowsListPage() {

    const pageKeyOptions = "DeliveryWindowsListPageView_FilterOptions";

    usePageTitle('Rotas')

    return (
        <EntityProvider endpoint={'/deliveryWindows'} pageKeyOptions={pageKeyOptions}>
            <DeliveryWindowBody />
        </EntityProvider>
    );
}

function DeliveryWindowBody() {

    const columnResizeOptionKey = "DeliveryWindowsListPageView_ColumnsOptions";

    const { editDeliveryWindow, deleteDeliveryWindow } = useDeliveryWindowActions();

    const { fetchItems } = useEntity();

    const onDeliveryWindowEditingSuccess = (data) => {
        fetchItems();
    };

    const columns = [
        {
            columnId: 'deliveryWindowId',
            renderHeaderCell: () => <Body1Strong>ID</Body1Strong>,
            renderCell: (dw) => <TableCellLayout truncate>
                {dw.deliveryWindowId}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'description',
            renderHeaderCell: () => <Body1Strong>Descrição</Body1Strong>,
            renderCell: (dw) => <TableCellLayout truncate>
                <TableCellActions>
                    <PopupMenu
                        header={<Button
                            appearance="primary"
                            size="small"
                            icon={<MoreHorizontal16Regular />} />}>
                        {/* <MenuItem
                            onClick={_ => setOrderToShowDetails(order.orderId)}
                            icon={<Info16Regular />}
                        >Detalhes</MenuItem> */}
                        <MenuItem
                            onClick={() => editDeliveryWindow(dw.deliveryWindowId, onDeliveryWindowEditingSuccess)}
                            icon={<Edit16Regular />}
                        >Editar</MenuItem>

                        <MenuItem icon={<Delete16Regular />}
                            onClick={_ => deleteDeliveryWindow(dw.deliveryWindowId, onDeliveryWindowEditingSuccess)}
                        >Deletar</MenuItem>
                    </PopupMenu>
                </TableCellActions>
                {dw.name}
                {dw.description}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'courier',
            renderHeaderCell: () => <Body1Strong>Entregador</Body1Strong>,
            renderCell: (dw) => <TableCellLayout truncate
                media={dw.courier && <Avatar
                    name={dw.courier.name}
                    color="colorful"
                />}>
                {dw.courier?.name}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'status',
            renderHeaderCell: () => <Body1Strong>Status</Body1Strong>,
            renderCell: (dw) => <TableCellLayout truncate
                media={<Circle16Filled color={utils.deliveryWindowStatusColorMap[dw.status]} />}>
                {utils.deliveryWindowStatusMap[dw.status]}
            </TableCellLayout>,
            compare: (_, __) => 0
        }
    ];

    const columnSizingOptions = utils.getData(columnResizeOptionKey, localStorage) ?? {
        deliveryWindowId: {
            defaultWidth: 50,
            minWidth: 40,
            idealWidth: 80,
        },
        description: {
            defaultWidth: 300,
            minWidth: 200,
            idealWidth: 300,
        },
        courier: {
            defaultWidth: 150,
            minWidth: 100,
            idealWidth: 150,
        },
        status: {
            defaultWidth: 100,
            minWidth: 80,
            idealWidth: 100,
        }
    };

    const [deliveryWindowToShowDetails, setDeliveryWindowToShowDetails] = useState(null);
    const [deliveryWindowToDelete, setDeliveryWindowToDelete] = useState(null);


    return (<div> <UserInfoModal
        user={deliveryWindowToShowDetails}
        onClose={_ => setDeliveryWindowToShowDetails(null)}
    />

        <DeleteItemModal
            item={deliveryWindowToDelete}
            onOpenChanged={() => setDeliveryWindowToDelete(null)}
        />

        <div style={{
            padding: '8px 8px 6px 8px',
            minHeight: 'calc(100vh - var(--app-header-height) - 14px)',
            gap: '4px',
            display: 'flex',
            flexDirection: 'column',
            justifyContent: 'space-between',
        }}>

            <div>
                <Title2>Rotas</Title2>

                <DeliveryWindowListCommandBar />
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
    </div>)
}