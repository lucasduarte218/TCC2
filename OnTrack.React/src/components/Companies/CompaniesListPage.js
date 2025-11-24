import { useNavigate } from "react-router-dom";
import React, {
    useState,
} from "react";
import {
    Body1Strong,
    Button,
    Caption1,
    Link,
    MenuItem,
    TableCellActions,
    TableCellLayout,
    Title2,
} from "@fluentui/react-components";
import {
    Call20Regular,
    CircleOff16Filled,
    Delete16Regular,
    DocumentSignature16Filled,
    Edit16Regular,
    Globe20Regular,
    Info16Regular,
    MoreHorizontal16Regular,
} from "@fluentui/react-icons";

import {
    DeleteItemModal,
    PopupMenu
} from "components/export";
import utils from "utils/Utils";
import 'styles/UsersPage.css'
import usePageTitle from "services/hooks/UsePageTitle";
import ResizableDataGrid from "components/DataGrid/ResizableDataGrid";
import FooterInfo from "components/DataGrid/FooterInfo";
import { EntityProvider, useEntity } from "components/Context/EntityContext";
import CompanyListCommandBar from "./CompanyListCommandBar";
import { useCompanyActions } from "components/Context/Companies/CompanyActionsContext";


export default function CompaniesListPage() {

    const pageKeyOptions = "CompaniesListPageView_FilterOptions";

    usePageTitle('Empresas')

    return (
        <EntityProvider endpoint={'/companies'} pageKeyOptions={pageKeyOptions}>
            <CompanyListBody />
        </EntityProvider>
    );
}

function CompanyListBody() {

    const columnResizeOptionKey = "CompaniesListPageView_ColumnsOptions";

    const { fetchItems } = useEntity();

    const { editCompany, deleteCompany } = useCompanyActions();


    const onCompanyEditingSuccess = (data) => {
        fetchItems();
    };


    const columns = [
        {
            columnId: 'companyId',
            renderHeaderCell: () => <Body1Strong>ID</Body1Strong>,
            renderCell: (company) => <Caption1 style={{
                opacity: '0.7'
            }}>{company.companyId}</Caption1>,
            compare: (_, __) => 0
        },
        {
            columnId: 'name',
            renderHeaderCell: () => <Body1Strong>Nome</Body1Strong>,
            renderCell: (company) => <TableCellLayout truncate>
                {company.name}
                <TableCellActions>
                    <PopupMenu
                        header={<Button
                            appearance="primary"
                            size="small"
                            icon={<MoreHorizontal16Regular />} />}>
                        {/* <MenuItem
                            onClick={_ => setCompanyToShowDetails(company)}
                            icon={<Info16Regular />}
                            disabled={true}
                        >Detalhes</MenuItem> */}
                        <MenuItem
                            onClick={() => editCompany(company.companyId, onCompanyEditingSuccess)}
                            icon={<Edit16Regular />}
                        >Editar</MenuItem>

                        <MenuItem icon={<Delete16Regular />}
                            onClick={_ => deleteCompany(company.companyId, onCompanyEditingSuccess)}
                        >Deletar</MenuItem>
                    </PopupMenu>
                </TableCellActions>
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'cnpj',
            renderHeaderCell: () => <Body1Strong>CNPJ</Body1Strong>,
            renderCell: (company) => <TableCellLayout truncate>
                {utils.formatCnpj(company.cnpj)}
            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'contract',
            renderHeaderCell: () => <Body1Strong >Contrato</Body1Strong>,
            renderCell: (company) => <TableCellLayout truncate
                media={company.contract
                    ? <DocumentSignature16Filled color={company.contract.status === "Active" ? 'var(--colorPaletteGreenForeground1)' : 'var(--colorPaletteRedForeground1)'} />
                    : <CircleOff16Filled color='var(--colorNeutralForegroundDisabled)' />}>
                {company.contract
                    ? <Caption1>{utils.contractStatusMap[company.contract.status]}</Caption1>
                    : <Caption1 style={{
                        color: 'var(--colorNeutralForegroundDisabled)'
                    }} ><i>Sem contrato</i></Caption1>}

            </TableCellLayout>,
            compare: (_, __) => 0
        },
        {
            columnId: 'phone',
            renderHeaderCell: () => <Body1Strong>Telefone</Body1Strong>,
            renderCell: (company) => <TableCellLayout truncate
                media={<Call20Regular />}>
                {utils.formatPhoneNumber(company.phone)}
            </TableCellLayout>,
            compare: () => 0
        },
        {
            columnId: 'socialMedia',
            renderHeaderCell: () => <Body1Strong>Rede Social</Body1Strong>,
            renderCell: (company) => <TableCellLayout truncate
                media={<Globe20Regular />}>
                {company.socialMedia && <Link
                    href={company.socialMedia}
                    target="_blank"
                >
                    {company.socialMedia}</Link>}
            </TableCellLayout>,
            compare: () => 0
        },
    ];

    const columnSizingOptions = utils.getData(columnResizeOptionKey, localStorage) ?? {
        autoFitColumns: true,
        companyId: {
            minWidth: 30,
            defaultWidth: 30,
            idealWidth: 30,
        },
        name: {
            defaultWidth: 200,
            minWidth: 150,
            idealWidth: 230,
        },
        cnpj: {
            defaultWidth: 120,
            minWidth: 100,
            idealWidth: 150,
        },
        contract: {
            defaultWidth: 130,
            minWidth: 80,
            idealWidth: 120,
        },
        phone: {
            defaultWidth: 180,
            minWidth: 120,
            idealWidth: 180,
        },
        socialMedia: {
            defaultWidth: 180,
            minWidth: 120,
            idealWidth: 180,
        },
    };

    const [companyToShowDetails, setCompanyToShowDetails] = useState(null);
    const [companyToDelete, setCompanyToDelete] = useState(null);


    return (<div>
        <DeleteItemModal
            item={companyToDelete}
            onOpenChanged={() => setCompanyToDelete(null)}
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
                <Title2>Empresas</Title2>

                <CompanyListCommandBar />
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
