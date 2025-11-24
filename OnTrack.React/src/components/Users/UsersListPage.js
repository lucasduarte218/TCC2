import { useNavigate } from "react-router-dom";
import React, {
    useState,
} from "react";
import {
    Avatar,
    Body1Strong,
    Button,
    MenuItem,
    TableCellActions,
    TableCellLayout,
    Title2,
} from "@fluentui/react-components";
import {
    Circle16Filled,
    Delete16Regular,
    Edit16Regular,
    Info16Regular,
    MoreHorizontal16Regular,
} from "@fluentui/react-icons";

import {
    DeleteItemModal,
    UserInfoModal,
    PopupMenu
} from "components/export";
import utils from "utils/Utils";
import 'styles/UsersPage.css'
import usePageTitle from "services/hooks/UsePageTitle";
import ResizableDataGrid from "components/DataGrid/ResizableDataGrid";
import FooterInfo from "components/DataGrid/FooterInfo";
import { EntityProvider, useEntity } from "components/Context/EntityContext";
import UserListCommandBar from "./UserListCommandBar";
import { useUserActions } from "components/Context/Users";

export default function UsersListPage() {

    const pageKeyOptions = "UsersListPageView_FilterOptions";

    return (
        <EntityProvider endpoint={'/users'} pageKeyOptions={pageKeyOptions}>
            <UsersListBody />
        </EntityProvider>);
}

function UsersListBody() {

    const columnResizeOptionKey = "UsersListPageView_ColumnsOptions";

    const { editUser, deleteUser, showInfo } = useUserActions();

    const { fetchItems } = useEntity();

    const onUserEditingSuccess = (data) => {
        fetchItems();
    };

    usePageTitle('Usuários');

    const columns = [
        {
            columnId: 'name',
            renderHeaderCell: () => <Body1Strong>Nome</Body1Strong>,
            renderCell: (user) => <TableCellLayout truncate
                media={<Avatar name={user.name} color="colorful" />}>
                <TableCellActions>
                    <PopupMenu
                        header={<Button
                            appearance="primary"
                            size="small"
                            icon={<MoreHorizontal16Regular />} />}>
                        <MenuItem
                            onClick={_ => showInfo(user.username)}
                            icon={<Info16Regular />}
                        >Detalhes</MenuItem>
                        <MenuItem
                            onClick={_ => editUser(user.username, onUserEditingSuccess)}
                            icon={<Edit16Regular />}
                        >Editar</MenuItem>

                        <MenuItem icon={<Delete16Regular />}
                            onClick={_ => deleteUser(user.username, onUserEditingSuccess)}
                        >Deletar</MenuItem>
                    </PopupMenu>
                </TableCellActions>
                {user.name}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'username',
            renderHeaderCell: () => <Body1Strong>Usuário</Body1Strong>,
            renderCell: (user) => <TableCellLayout truncate>
                {user.username}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'type',
            renderHeaderCell: () => <Body1Strong>Tipo</Body1Strong>,
            renderCell: (user) => <TableCellLayout truncate>
                {utils.userTypeMap[user.type]}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'company',
            renderHeaderCell: () => <Body1Strong>Empresa</Body1Strong>,
            renderCell: (user) => <TableCellLayout truncate>
                {user.company?.name}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'email',
            renderHeaderCell: () => <Body1Strong>E-mail</Body1Strong>,
            renderCell: (user) => <TableCellLayout truncate>
                {user.email}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'status',
            renderHeaderCell: () => <Body1Strong>Status</Body1Strong>,
            renderCell: (user) => <TableCellLayout truncate
                media={<Circle16Filled color={utils.userStatusColorMap[user.status]} />}>
                {utils.userStatusMap[user.status]}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
    ];

    const columnSizingOptions = utils.getData(columnResizeOptionKey, localStorage) ?? {
        name: {
            defaultWidth: 150,
            minWidth: 100,
            idealWidth: 180,
        },
        username: {
            defaultWidth: 150,
            minWidth: 100,
            idealWidth: 180,
        },
        type: {
            defaultWidth: 100,
            minWidth: 100,
            idealWidth: 150,
        },
        company: {
            defaultWidth: 180,
            minWidth: 120,
            idealWidth: 180,
        },
        email: {
            defaultWidth: 180,
            minWidth: 120,
            idealWidth: 180,
        },
        status: {
            defaultWidth: 180,
            minWidth: 120,
            idealWidth: 180,
        },
    };

    usePageTitle('Usuários')

    return (
        <div>
            <div style={{
                padding: '8px 8px 6px 8px',
                minHeight: 'calc(100vh - var(--app-header-height) - 14px)',
                gap: '4px',
                display: 'flex',
                flexDirection: 'column',
                justifyContent: 'space-between',
            }}>
                <div>
                    <Title2>Usuários</Title2>

                    <UserListCommandBar />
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
    );
}