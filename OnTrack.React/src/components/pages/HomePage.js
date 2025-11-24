import { useState } from 'react';
import {
    Navigate,
    Route,
    Routes,
    useLocation,
    useNavigate,
} from 'react-router-dom';
import { useMediaQuery } from 'react-responsive'

import { Button } from '@fluentui/react-components';
import {
    Box20Regular,
    Box20Filled,
    BuildingShop20Regular,
    BuildingShop20Filled,
    Location20Regular,
    Location20Filled,
    People20Regular,
    People20Filled,
    Settings20Regular,
    Settings20Filled,
    PanelLeft16Regular,
    Person20Regular,
    Person20Filled,
    Board20Regular,
    Board20Filled,
    Map20Regular,
    Map20Filled,
} from "@fluentui/react-icons";
import {
    AppHeader,
    CompaniesListPage,
    DashboardPage,
    DeliveryWindowsListPage,
    DeliveryWindowManagerPage,
    EditUserPage,
    MapDebugPage,
    NavigationView,
    NewCompanyPage,
    NewOrderDetailsPage,
    NewOrderSelectRoutePage,
    OrderDetails,
    OrdersListPage,
    Preferences,
    ProfilePage,
    SearchBox,
    SearchResultPage,
    UsersListPage as UsersPage,
    UserActionsProvider,
} from 'components/export'
import utils from 'utils/Utils';

import 'styles/HomePage.css'
import { NewOrderProvider } from 'components/Context/NewOrderContext';
import { OrderDetailsProvider } from 'components/Context/OrderDetailsContext';
import DeliveryWindowActionsProvider from 'components/Context/DeliveryWindows/DeliveryWindowActionsProvider';
import CompanyActionsProvider from 'components/Context/Companies/CompanyActionsProvider';
import { OrderActionsProvider } from 'components/Context';

export default function HomePage({ onThemeChanged }) {
    const isScreenSizeHD = useMediaQuery({ query: '(min-width: 768px)' })

    const location = useLocation();
    const navigate = useNavigate();

    const selectedPath = location.pathname.substring(1).toLocaleLowerCase().split("/")[0];

    const [isNavigationViewOpen, setIsNavigationViewOpen] = useState(false)

    const sidebarItems = {
        navigation: [{
            key: 'dashboard',
            link: '/dashboard',
            name: "Dashboard",
            regularIcon: <Board20Regular />,
            selectedIcon: <Board20Filled />,
            element: <DashboardPage />,
            isEnabled: false
        },
        {
            key: 'orders',
            name: 'Pedidos',
            link: '/orders',
            regularIcon: <Box20Regular />,
            selectedIcon: <Box20Filled />,
            element: <OrdersListPage />,
            isEnabled: true
        },
        {
            key: 'delivery-windows',
            name: 'Rotas',
            link: '/delivery-windows',
            regularIcon: <Location20Regular />,
            selectedIcon: <Location20Filled />,
            element: <DeliveryWindowsListPage />,
            isEnabled: true
        },
        {
            key: 'companies',
            name: 'Empresas',
            link: '/companies',
            regularIcon: <BuildingShop20Regular />,
            selectedIcon: <BuildingShop20Filled />,
            element: <CompaniesListPage />,
            isEnabled: true
        },
        {
            key: 'users',
            name: 'Usuários',
            link: '/users',
            regularIcon: <People20Regular />,
            selectedIcon: <People20Filled />,
            element: <UsersPage />,
            isEnabled: true
        },
        {
            key: 'map-test',
            name: 'Map Debug',
            link: '/map-test',
            regularIcon: <Map20Regular />,
            selectedIcon: <Map20Filled />,
            element: <MapDebugPage />,
            isEnabled: true
        },
        ],
        footerItems: [{
            key: 'profile',
            name: utils.getUserDataFromCache()?.name,
            link: '/profile',
            element: <ProfilePage />,
            regularIcon: <Person20Regular />,
            selectedIcon: <Person20Filled />,
            isEnabled: false
        },
        {
            key: 'preferences',
            name: 'Preferências',
            link: '/preferences',
            element: <Preferences />,
            regularIcon: <Settings20Regular />,
            selectedIcon: <Settings20Filled />,
            isEnabled: true,
        }]
    };

    const onQuerySubmitted = ({ query }) => {
        if (query)
            navigate("search?query=" + encodeURIComponent(query))
    }

    const isAuthenticated = utils.getAuthData()?.accessToken;

    return (
        isAuthenticated
            ? <>
                <AppHeader
                    userData={utils.getUserDataFromCache()}
                    onThemeChanged={onThemeChanged}
                    showMenu
                >
                    <div style={{
                        display: 'grid',
                        height: '100%',
                        gridTemplateColumns: 'auto 1fr',
                        alignItems: 'center',
                    }}>
                        {isScreenSizeHD
                            ?
                            <div className='brand_image_app_header'
                                onClick={(e) => {
                                    e.preventDefault();
                                    if (e.ctrlKey) {
                                        window.open("/", '_blank', 'rel=noopener noreferrer')
                                    } else {
                                        navigate("/")
                                    }
                                }}>
                                <img src="/assets/logos/logo-white.webp"
                                    width={32}
                                    height={32}
                                    alt="vai vuado logo" />
                            </div>
                            : <Button
                                icon={<PanelLeft16Regular />}
                                style={{ height: '34px', margin: '0 6px' }}
                                onClick={() => setIsNavigationViewOpen(prev => !prev)}
                            />}

                        <SearchBox
                            onQuerySubmitted={onQuerySubmitted}
                            placeholder='Buscar peddos, usuários, empresas e rotas'
                            style={isScreenSizeHD
                                ? {
                                    justifySelf: 'center',
                                    minWidth: '450px',
                                    height: '34px'
                                }
                                : {
                                    justifySelf: 'stretch',
                                    width: '100%',
                                    height: '34px'
                                }} />
                    </div>
                </AppHeader >
                <div className='home-page-root-container'>
                    <div className='navigation-view-container-home-page'>
                        <NavigationView
                            items={sidebarItems.navigation.filter(i => i.isEnabled)}
                            footerItems={sidebarItems.footerItems.filter(i => i.isEnabled)}
                            type={isScreenSizeHD ? "inline" : 'overlay'}
                            open={(isScreenSizeHD || isNavigationViewOpen)}
                            header={!isScreenSizeHD && <div
                                onClick={(e) => {
                                    e.preventDefault();
                                    if (e.ctrlKey) {
                                        window.open("/", '_blank', 'rel=noopener noreferrer')
                                    } else {
                                        navigate("/")
                                    }
                                }}
                                style={{
                                    width: '100%',
                                    height: 'var(--app-header-height)',
                                    paddingTop: '8px',
                                    paddingBottom: '0px',
                                    textAlign: 'center',
                                    cursor: 'pointer'
                                }} >
                                <img src={"/assets/logos/logo192.png"}
                                    width={32}
                                    height={32}
                                    alt="vai vuado logo" />
                            </div>}
                            onOpenChange={(_, { open }) => setIsNavigationViewOpen(open)}
                            style={
                                isScreenSizeHD
                                    ? {
                                        width: '100px',
                                        height: 'calc(100vh - var(--app-header-height))'
                                    }
                                    : {
                                        width: '100px',
                                        height: 'calc(100vh)'
                                    }}
                            selected={selectedPath}
                        />
                    </div>
                    <div className='navigation-view-main-content'>
                        <NewOrderProvider>
                            <OrderDetailsProvider>
                                <DeliveryWindowActionsProvider>
                                    <CompanyActionsProvider>
                                        <UserActionsProvider>
                                            <OrderActionsProvider>
                                                <Routes>
                                                    {[...sidebarItems.navigation, ...sidebarItems.footerItems].filter(i => i.isEnabled).map(i => <Route key={i.key} path={i.link} element={i.element} />)}

                                                    <Route path="/orders/:id" element={<OrderDetails />} />
                                                    <Route path="/orders/new" element={<Navigate to='/orders/new/route' replace />} />
                                                    <Route path="/orders/new/route" element={<NewOrderSelectRoutePage />} />
                                                    <Route path="/orders/new/details" element={<NewOrderDetailsPage />} />
                                                    <Route path="/orders/:id/edit" element={<NewOrderSelectRoutePage />} />
                                                    <Route path="/users/new" element={<EditUserPage />} />
                                                    <Route path="/users/:username/edit" element={<EditUserPage />} />
                                                    <Route path="/delivery-windows/manage" element={<DeliveryWindowManagerPage />} />
                                                    <Route path='/companies/new' element={<NewCompanyPage />} />
                                                    <Route path='/companies/:id/edit' element={<NewCompanyPage />} />
                                                    <Route path='/map-test' element={<MapDebugPage />} />
                                                    {/* <Route path="/profile" element={<ProfilePage />} /> */}
                                                    <Route path="/search" element={<SearchResultPage />} />
                                                    <Route path="*" element={<Navigate to="/orders" replace />} />
                                                </Routes>
                                            </OrderActionsProvider>
                                        </UserActionsProvider>
                                    </CompanyActionsProvider>
                                </DeliveryWindowActionsProvider>
                            </OrderDetailsProvider>
                        </NewOrderProvider>
                    </div>
                </div >
            </>
            : <Navigate to="/login" />
    );
}