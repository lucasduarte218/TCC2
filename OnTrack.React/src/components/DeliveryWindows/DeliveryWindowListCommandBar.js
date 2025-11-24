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
    Circle16Filled,
} from "@fluentui/react-icons";
import { useEntity } from "components/Context/EntityContext";
import { FilterButton } from "components/export";
import { useEffect, useState } from "react";
import api from "services/api";
import utils from "utils/Utils";
import { useNavigate } from "react-router-dom";
import { useDeliveryWindowActions } from "components/Context/DeliveryWindows/DeliveryWindowActionsContext";

export default function DeliveryWindowListCommandBar() {

    const navigate = useNavigate();

    const {
        fetchItems,
        loading,
        queryOptions,
        updateQueryOptions
    } = useEntity();

    const { createDeliveryWindow } = useDeliveryWindowActions();

    const handleCreateSuccess = (data) => {
        // Após criar uma nova janela de entrega, atualizar a lista
        fetchItems();
        // Podemos adicionar aqui outras ações necessárias após criação bem-sucedida
    };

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
                    content={'Criar nova rota'}
                    showDelay={500}
                    hideDelay={500}
                    appearance="inverted"
                    withArrow>
                    <ToolbarButton
                        onClick={() => createDeliveryWindow(handleCreateSuccess)}
                        icon={<Add20Regular />}
                        appearance="subtle" >
                        <span className='text-overflow-nowrap'
                            style={{
                                textAlign: 'left'
                            }}>
                            Nova rota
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

                <ToolbarDivider />

                <Tooltip
                    content={'Atribuir entregas às rotas'}
                    showDelay={500}
                    hideDelay={500}
                    appearance="inverted"
                    withArrow>
                    <ToolbarButton
                        onClick={() => navigate('/delivery-windows/manage')}
                        appearance="subtle">
                        <span className='text-overflow-nowrap'
                            style={{
                                textAlign: 'left'
                            }}>
                            Atribuir entregas
                        </span>
                    </ToolbarButton>
                </Tooltip>

            </Toolbar>
            <form onSubmit={handleSearchSubmit}
                style={{
                    display: 'flex',
                    gap: '2px',
                    alignItems: 'center'
                }}>

                <ToolbarDivider />

                {/* <FilterButton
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
                /> */}

                <FilterButton
                    icon={<Circle16Filled />}
                    header="Status"
                    options={Object.keys(utils.deliveryWindowStatusMap)}
                    multiselect={true}
                    mapIcon={(status) => <Circle16Filled color={utils.deliveryWindowStatusColorMap[status]} />}
                    selectedOptions={{ values: (queryOptions?.status ?? "").split(',').filter(item => item) ?? [] }}
                    onSelectionChange={(selected) => updateQueryOptions({ status: selected.join(',') })}
                    mapOptionLabel={(type) => (utils.deliveryWindowStatusMap[type])}
                    mapOptionKey={(type) => type}
                    text={(type) => utils.deliveryWindowStatusMap[type]}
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
                    placeholder="Buscar rotas"
                    value={search}
                    onChange={(_, data) => setSearch(data.value)}
                    appearance="underline"
                />

            </form>
        </div>
    </Card>)
}