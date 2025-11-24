import {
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
} from "@fluentui/react-icons";
import { useCompanyActions } from "components/Context/Companies/CompanyActionsContext";
import { useEntity } from "components/Context/EntityContext";
import { useState, useEffect } from "react";

export default function CompanyListCommandBar() {

    const {
        fetchItems,
        loading,
        queryOptions,
        updateQueryOptions
    } = useEntity();

    const { createCompany } = useCompanyActions();

    const handleCreateSuccess = (data) => {
        fetchItems();
    };


    const [search, setSearch] = useState(queryOptions.search || '');

    useEffect(() => {
        setSearch(queryOptions.search || '');
    }, [queryOptions.search]);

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
                    content={'Criar nova empresa'}
                    showDelay={500}
                    hideDelay={500}
                    appearance="inverted"
                    withArrow>
                    <ToolbarButton
                        onClick={(_) => createCompany(handleCreateSuccess)}
                        icon={<Add20Regular />}
                        appearance="subtle" >
                        <span className='text-overflow-nowrap'
                            style={{
                                textAlign: 'left'
                            }}>
                            Nova empresa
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


                <SearchBox
                    style={{
                        width: '250px'
                    }} dismiss={' '}
                    placeholder="Buscar empresas"
                    value={search}
                    onChange={(_, data) => setSearch(data.value)}
                    appearance="underline"
                />

            </form>
        </div>
    </Card>)
}