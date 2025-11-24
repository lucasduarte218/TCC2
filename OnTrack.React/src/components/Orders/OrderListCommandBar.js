import {
    Caption1,
    Card,
    SearchBox,
    Spinner,
    Toolbar,
    ToolbarButton,
    ToolbarDivider,
    Tooltip
} from "@fluentui/react-components";
import {
    Add20Regular,
    ArrowClockwise20Regular,
    BuildingShop16Regular,
    Box20Filled,
    BoxSearch16Regular,
    BoxMultipleRegular,
    Flash20Filled,
} from "@fluentui/react-icons";
import { useEntity } from "components/Context/EntityContext";
import { FilterButton, OrderStatusIcon } from "components/export";
import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "services/api";
import utils from "utils/Utils";

export default function OrderListCommandBar() {

    const {
        fetchItems,
        loading,
        queryOptions,
        updateQueryOptions
    } = useEntity();

    const navigate = useNavigate();

    const [search, setSearch] = useState(queryOptions.search);

    const [companies, setCompanies] = useState(null);

    const fectchCompanies = async () => {
        try {
            const response = await api.get('/companies?sortBy=Name&limit=1000');
            setCompanies(response.data.data);
        } catch { }
    }

    useEffect(() => {
        fectchCompanies();
    }, []);

    const handleSearchSubmit = (e) => {
        e.preventDefault();
        updateQueryOptions({ search: search })
    };

    return (<Card
        appearance="filled-alternative"
        style={{
            padding: '0px',
            background: 'var(--colorNeutralBackground3)',
            margin: '4px 0px',
        }}>
        <div
            style={{
                padding: '4px',
                borderRadius: '4px',
                display: 'flex',
                overflowX: 'auto',
                justifyContent: 'space-between',
            }}>
            <Toolbar
                style={{
                    gap: '4px',
                    padding: '0px'
                }}>

                <Tooltip
                    content={'Criar novo pedido'}
                    showDelay={500}
                    hideDelay={500}
                    appearance="inverted"
                    withArrow>
                    <ToolbarButton
                        onClick={(_) => navigate("/orders/new")}
                        icon={<Add20Regular />}
                        appearance="subtle" >
                        <span className='text-overflow-nowrap'
                            style={{
                                textAlign: 'left'
                            }}>
                            Novo pedido
                        </span>
                    </ToolbarButton>
                </Tooltip>

                <Tooltip
                    content={'Atualizar lista'}
                    showDelay={500}
                    hideDelay={500}
                    appearance="inverted"
                    withArrow>
                    <ToolbarButton
                        disabled={loading}
                        onClick={fetchItems}
                        icon={loading ? <Spinner size="extra-tiny" /> : <ArrowClockwise20Regular />}
                    />
                </Tooltip>
            </Toolbar>
            <form onSubmit={handleSearchSubmit}
                style={{
                    display: 'flex',
                    gap: '2px',
                    alignItems: 'center'
                }}>

                <ToolbarDivider />

                <FilterButton
                    icon={<BoxSearch16Regular />}
                    header="Status"
                    options={Object.keys(utils.orderStatusMap)}
                    multiselect={true}
                    selectedOptions={{ values: (queryOptions?.status ?? "").split(',').filter(item => item) ?? [] }}
                    onSelectionChange={(selected) => updateQueryOptions({ status: selected.join(',') })}
                    mapOptionLabel={(status) => utils.orderStatusMap[status]}
                    mapIcon={(status) => <OrderStatusIcon disableTooltip size={20} color={'colorful'} status={status} />}
                    mapOptionKey={(status) => status}
                    text={(status) => utils.orderStatusMap[status]}
                />

                <FilterButton
                    icon={<BoxMultipleRegular />}
                    header="Tipo"
                    options={Object.keys(utils.orderTypeMap)}
                    multiselect={true}
                    selectedOptions={{ values: (queryOptions?.type ?? "").split(',').filter(item => item) ?? [] }}
                    onSelectionChange={(selected) => updateQueryOptions({ type: selected.join(',') })}
                    mapOptionLabel={(type) => (utils.orderTypeMap[type])}
                    mapIcon={(type) => type === "Express"
                        ? <Flash20Filled color="var(--colorPaletteDarkOrangeBorderActive)" />
                        : <Box20Filled color="var(--colorPaletteBlueBorderActive)" />}
                    mapOptionKey={(type) => type}
                    text={(type) => utils.orderTypeMap[type]}
                />

                {companies && <FilterButton
                    icon={<BuildingShop16Regular />}
                    header="Empresas"
                    options={companies}
                    multiselect={false}
                    selectedOptions={{ values: companies.filter(c => (queryOptions?.companyId ?? "") === c.companyId.toString()) }}
                    onSelectionChange={(selected) => updateQueryOptions({ companyId: selected.map(c => c.companyId).join(',') })}
                    mapOptionLabel={(company) => (
                        <div style={{ display: 'flex', alignItems: 'center', gap: '4px' }}>
                            <Caption1 style={{ opacity: '0.7' }}>{company.companyId}</Caption1>
                            {company.name}
                        </div>
                    )}
                    mapOptionKey={(company) => company.companyId}
                    text={(company) => company.name}
                />}

                <SearchBox
                    style={{
                        width: '250px'
                    }} dismiss={' '}
                    placeholder="Buscar pedidos"
                    value={search}
                    onChange={(_, data) => setSearch(data.value)}
                    appearance="underline"
                />

            </form>
        </div>
    </Card>)
}