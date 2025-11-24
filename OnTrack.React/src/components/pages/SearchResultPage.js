import { useEffect, useState } from "react"
import { useLocation, useNavigate } from "react-router-dom";

import {
    Button,
    Caption1,
    Card,
    CardHeader,
    Text,
    Toolbar,
    Subtitle2,
    Subtitle2Stronger,
    Skeleton,
    SkeletonItem,
    ToggleButton,
} from "@fluentui/react-components";
import {
    Location24Filled,
    Location16Filled,
    Location16Regular,
    People24Filled,
    People16Regular,
    People16Filled,
    Box24Filled,
    Box16Regular,
    Box16Filled,
    BuildingShop24Filled,
    BuildingShop16Filled,
    BuildingShop16Regular,
    Open20Filled
} from "@fluentui/react-icons";

import { ErrorState } from "components/export";

import api from "services/api";
import utils from "utils/Utils";

export default function SearchResultPage() {

    const entityTpes = [
        {
            text: 'Pedido',
            entityType: 'Order',
            color: 'var(--colorPaletteGreenForeground1)',
            icon16Regular: <Box16Regular />,
            icon16Filled: <Box16Filled />,
            icon24Filled: <Box24Filled />
        },
        {
            text: 'Empresa',
            entityType: 'Company',
            color: 'var(--colorPaletteSteelBorderActive)',
            icon16Regular: <BuildingShop16Regular />,
            icon16Filled: <BuildingShop16Filled />,
            icon24Filled: <BuildingShop24Filled />
        },
        {
            text: 'Usuário',
            entityType: 'Employee',
            color: 'var(--colorPaletteYellowForeground2)',
            icon16Regular: <People16Regular />,
            icon16Filled: <People16Filled />,
            icon24Filled: <People24Filled />
        },
        {
            text: 'Rota',
            entityType: 'DeliveryWindow',
            color: 'var(--colorPaletteBerryForeground2)',
            icon16Regular: <Location16Regular />,
            icon16Filled: <Location16Filled />,
            icon24Filled: <Location24Filled />
        }
    ]

    const [isLoading, setIsLoading] = useState(false);
    const location = useLocation();
    const navigate = useNavigate();
    const [error, setError] = useState(null);
    const [items, setItems] = useState(null);
    const [searchParams, setSearchParams] = useState({
        startDate: '',
        endDate: '',
        offset: 0,
        limit: 50,
        dateFilter: "",
        type: utils.getData("SearchTypeFilter", localStorage)?.split(";")?.filter(f => entityTpes.map(i => i.entityType).includes(f)) ?? []
    });

    const query = new URLSearchParams(location.search).get('query');

    if (!query) {
        navigate("/");
    }

    const fetchItems = async () => {
        setIsLoading(true)
        setError(null);
        setItems(null);
        try {
            let { dateFilter, ...params } = {
                ...searchParams,
                ...getDateRange(searchParams.dateFilter),
                type: searchParams.type.join(";")
            };
            let awaiter = new Promise(resolve => setTimeout(resolve, 150));
            const response = await api.get('/search?queryTerm=' + encodeURIComponent(query),
                {
                    params
                });
            await awaiter
            setItems(response.data.data);

            if (response.data.data.length === 0) {
                const error = new Error("Nenhum elemento encontrado");
                error.code = 404;
                error.response = {
                    data: {
                        message: `Nenhum item encontrado para busca por "${query}"`
                    }
                };
                throw error;
            }
        } catch (err) {
            if (err.response && err.response.status === 401) {
                navigate('/logout');
            }
            setError(err);
        }
        finally {
            setIsLoading(false)
        }
    }

    useEffect(() => {
        utils.saveData("SearchTypeFilter", searchParams.type.filter(x => x).join(";"), localStorage);
        fetchItems();
    }, [query, searchParams]);

    return (<div style={{
        padding: '6px 12px',
        height: 'calc(50vh - var(--app-header-height))'
    }}>
        <Toolbar style={{ padding: '0px', margin: '8px 0px', gap: '4px', flexWrap: "wrap" }}>
            <Subtitle2>Resultados para</Subtitle2> <Subtitle2Stronger>"{query}"</Subtitle2Stronger>
            <div style={{
                display: 'flex',
                flexFlow: 'row',
                flexWrap: 'wrap',
                gap: '4px'

            }}>
                {entityTpes.map(item => (
                    <ToggleButton key={item.entityType}
                        checked={searchParams.type.includes(item.entityType)}
                        onClick={() => {
                            setSearchParams(prev => ({
                                ...prev,
                                type: prev.type.includes(item.entityType) ? [...prev.type.filter(i => i !== item.entityType)] : [...prev.type, item.entityType]
                            }))
                        }}
                        shape="circular"
                        size="small"
                        icon={searchParams.type.includes(item.entityType) ? item.icon16Filled : item.icon16Regular}
                        style={{
                            borderColor: item.color,
                            backgroundColor: searchParams.type.includes(item.entityType) && item.color,
                            color: searchParams.type.includes(item.entityType) ? 'var(--colorNeutralBackground1)' : item.color,
                            minWidth: '110px'
                        }}
                    >{item.text}</ToggleButton>
                ))}
            </div>
            {/* <Menu checkedValues={{
                "date": searchParams.dateFilter.split(";"),
                "type": searchParams.type.split(";")
            }}
                onCheckedValueChange={onCheckedValueChange}>
                <MenuTrigger disableButtonEnhancement>
                    <Button
                        aria-label="Filtrar busca"
                        appearance="subtle"
                        style={{ margin: '0px 6px' }}
                        icon={<Filter16Regular />} />
                </MenuTrigger>

                <MenuPopover>
                    <MenuList>
                        <MenuGroup>
                            <MenuGroupHeader>Tipo</MenuGroupHeader>
                            <MenuItemCheckbox
                                name="type"
                                value='order'
                                icon={searchParams.type.includes("order") ? <Box16Filled /> : <Box16Regular />}
                            >Pedido</MenuItemCheckbox>

                            <MenuItemCheckbox
                                name="type"
                                value='company'
                                icon={searchParams.type.includes("company") ? <BuildingShop16Filled /> : <BuildingShop16Regular />}
                            >Empresa</MenuItemCheckbox>

                            <MenuItemCheckbox
                                name="type"
                                value='employee'
                                icon={searchParams.type.includes("employee") ? <People16Filled /> : <People16Regular />}>
                                Empregado</MenuItemCheckbox>

                            <MenuItemCheckbox
                                name="type"
                                value='deliveryWindow'
                                icon={searchParams.type.includes("deliveryWindow") ? <Location16Filled /> : <Location16Regular />}>
                                Rota</MenuItemCheckbox>
                        </MenuGroup>
                         <MenuDivider />
                        <MenuGroup>
                            <MenuGroupHeader>Data da criação da entrega</MenuGroupHeader>
                            <MenuItemRadio name='date' value=''>Qualquer data</MenuItemRadio>
                            <MenuItemRadio name='date' value='today'>Hoje</MenuItemRadio>
                            <MenuItemRadio name='date' value='last7days'>Últimos 7 dias</MenuItemRadio>
                            <MenuItemRadio name='date' value='last15days'>Últimos 15 dias</MenuItemRadio>
                            <MenuItemRadio name='date' value='last30days'>Últimos 30 dias</MenuItemRadio>
                            <MenuItemRadio name='date' value='thisMonth'>Este mês</MenuItemRadio>
                            <MenuItemRadio name='date' value='lastMonth'>Mês passado</MenuItemRadio>
                            <MenuItemRadio name='date' value='thisYear'>Este ano</MenuItemRadio>
                        </MenuGroup> 
                    </MenuList>
                </MenuPopover>
            </Menu> */}

        </Toolbar>
        {error != null
            ? <div style={{ height: 'calc(100vh - var(--app-header-height) - 100px)' }} >
                <ErrorState error={error} subtitle={' '} />
            </div>
            : <ul
                style={{
                    listStyleType: 'none',
                    padding: 0,
                    display: 'grid',
                    gridTemplateColumns: 'repeat(auto-fill, minmax(270px, 1fr))'
                }}>
                {isLoading || items === null
                    ? <>
                        {[1, 2, 3, 4, 5, 6, 7, 8, 9, 10].map(x => (
                            <Skeleton animation="pulse" key={x} >
                                <div style={{
                                    margin: '4px',
                                    display: 'flex',
                                    gap: '8px',
                                }}>
                                    <SkeletonItem size={20} style={{ height: '60px' }} />
                                </div>
                            </Skeleton>))}
                    </>
                    :
                    <>{items.map((e, key) => (
                        <li key={key}><MapEntity searchItem={e} /> </li>
                    ))}</>
                }
            </ul>}
    </div >)
}

function MapEntity({ searchItem }) {
    return <div
        style={{ margin: '4px' }}>
        {searchItem.type === "Order" && <SearchItem
            icon={<Box24Filled style={{ color: 'var(--colorPaletteGreenForeground1)' }} />}
            header={`#${searchItem.entity.orderId} ${searchItem.entity.description}`}
            description="Pedido"
            link={`/orders/` + searchItem.entity.orderId}
            color="var(--colorPaletteGreenForeground1)"
        />}

        {searchItem.type === "Employee" && <SearchItem
            icon={<People24Filled style={{ color: 'var(--colorPaletteYellowForeground2)' }} />}
            header={searchItem.entity.name}
            description="Usuário"
            link={`/employees/` + searchItem.entity.cpf}
            color="var(--colorPaletteYellowForeground2)"
        />}

        {searchItem.type === "DeliveryWindow" && <SearchItem
            icon={<Location24Filled style={{ color: 'var(--colorPaletteBerryForeground2)' }} />}
            header={`#${searchItem.entity.deliveryWindowId} ${searchItem.entity.description}`}
            description="Rota"
            link={`/delivery-windows/` + searchItem.entity.deliveryWindowId}
            color="var(--colorPaletteBerryForeground2)"
        />}
        {searchItem.type === "Company" && <SearchItem
            icon={<BuildingShop24Filled style={{ color: 'var(--colorPaletteSteelForeground2)' }} />}
            header={searchItem.entity.name}
            description="Empresa"
            link={`/companies/` + searchItem.entity.cnpj}
            color="var(--colorPaletteSteelForeground2)"
        />}
    </div>
}


function SearchItem({ icon, header, description, footer, color, link }) {

    const navigate = useNavigate();

    return (
        <Card appearance={utils.isDarkMode() ? "filled-alternative" : 'filled'} >
            <CardHeader
                image={icon}
                header={<Text weight="semibold"
                    style={{
                        overflow: 'hidden',
                        textOverflow: 'ellipsis',
                        display: '-webkit-box',
                        WebkitLineClamp: '1',
                        WebkitBoxOrient: 'vertical'
                    }}
                    className="text-overflow-nowrap"
                >{header}</Text>}
                description={<Caption1 style={{ color: color, opacity: '0.75' }}>{description}</Caption1>}
                action={
                    <Button
                        disabled={!link}
                        appearance="transparent"
                        icon={<Open20Filled />}
                        aria-label="Mais opções"
                        onClick={_ => navigate(link)}
                    />
                }
            />
            {footer && <Caption1 style={{ color: color }}>{footer}</Caption1>}
        </Card>
    )
}

function getDateRange(dateRange) {
    const today = new Date();
    let startDate = null, endDate = null;

    switch (dateRange) {
        case 'today':
            startDate = endDate = today;
            break;
        case 'last7days':
            startDate = new Date(today);
            startDate.setDate(today.getDate() - 6);
            endDate = today;
            break;
        case 'last15days':
            startDate = new Date(today);
            startDate.setDate(today.getDate() - 14);
            endDate = today;
            break;
        case 'last30days':
            startDate = new Date(today);
            startDate.setDate(today.getDate() - 29);
            endDate = today;
            break;
        case 'thisMonth':
            startDate = new Date(today.getFullYear(), today.getMonth(), 1);
            endDate = new Date(today.getFullYear(), today.getMonth() + 1, 0);
            break;
        case 'lastMonth':
            startDate = new Date(today.getFullYear(), today.getMonth() - 1, 1);
            endDate = new Date(today.getFullYear(), today.getMonth(), 0);
            break;
        case 'thisYear':
            startDate = new Date(today.getFullYear(), 0, 1);
            endDate = new Date(today.getFullYear(), 11, 31);
            break;
    }

    return { startDate, endDate };
}