import HomePage from 'components/pages/HomePage';
import LoginPage from 'components/pages/LoginPage';
import Logout from 'components/pages/Logout';
import NewCompanyPage from 'components/Companies/NewCompanyPage'
import ProfilePage from 'components/pages/ProfilePage'
import DashboardPage from 'components/pages/DashboardPage';
import CompanyActionsProvider from 'components/Context/Companies/CompanyActionsProvider';
import AppHeader from 'components/AppHeader/AppHeader'
import ChartComponent from 'components/Charts/ChartComponent';
import PrivacyPolicePage from 'components/pages/PrivacyPage';
import NavigationView from 'components/NavigationView/NavigationView';
import CompaniesListPage from 'components/Companies/CompaniesListPage'
import NewOrderSelectRoutePage from 'components/Orders/NewOrderSelectRoutePage';
import NewOrderDetailsPage from 'components/Orders/NewOrderDetailsPage';
import OrdersListPage from './Orders/OrdersListPage'
import OrderDetails from 'components/Orders/OrderDetails';
import OrderStatusIcon from 'components/UtilsComponents/OrderStatusIcon'
import OrderCardItem from 'components/Orders/OrderCardItem';
// Import substituído pelo novo contexto de OrderActions
import { OrderActionsContext } from 'components/Context';
import DeliveryWindowsListPage from 'components/DeliveryWindows/DeliveryWindowsListPage'
import DeliveryWindowManagerPage from 'components/DeliveryWindows/DeliveryWindowManager/DeliveryWindowManagerPage';
import NewDeliveryWindow from 'components/DeliveryWindows/NewDeliveryWindow';
import DeliveryWindowActionsProvider from 'components/Context/DeliveryWindows/DeliveryWindowActionsProvider';
import DeliveryWindowCard from 'components/DeliveryWindows/DeliveryWindowManager/DeliveryWindowCard/DeliveryWindowCard'
import UnassignedShipmentsCard from 'components/DeliveryWindows/DeliveryWindowManager/DeliveryWindowCard/UnassignedShipmentsCard';
import ShipmentInfoWindow from 'components/DeliveryWindows/DeliveryWindowManager/DeliveryWindowCard/ShipmentInfoWindow';
import PriceInterval from './UtilsComponents/PriceInterval';
import PriceRangePanel from './UtilsComponents/PriceRangePanel';
import SearchResultPage from 'components/pages/SearchResultPage';
import Preferences from 'components/pages/Preferences';
import TrackingComponetCard from 'components/Tracking/TrackingComponentCard'
import SearchBox from 'components/UtilsComponents/SearchBox';
import TextBox from 'components/UtilsComponents/TextBox'
import MapComponent from 'components/Maps/MapComponent'
import MapDebugPage from 'components/pages/MapDebugPage/MapDebugPage'
import AddressForm from 'components/AddressForm/AddressForm'
import ControlledSwitch from 'components/UtilsComponents/ControlledSwitch'
import CurrencyInput from 'components/UtilsComponents/CurrencyInput'
import { CurrencyInput2 } from './UtilsComponents/CurrencyInput2';
import RequestPasswordResetPage from 'components/pages/RequestPasswordResetPage';
import ResetPasswordPage from 'components/pages/ResetPasswordPage';
import LoadingPage from 'components/pages/LoadingPage';
import FilterButton from './UtilsComponents/FilterButton';
import ErrorState from 'components/UtilsComponents/ErrorState'
import DeleteItemModal from 'components/UtilsComponents/Modal/DeleteItemModal';
import PopupMenu from 'components/UtilsComponents/Menu/PopupMenu';
import UsersListPage from 'components/Users/UsersListPage'
import EditUserPage from 'components/Users/EditUserPage';
import UserInfoModal from 'components/Context/Users/UserInfoModal';
import UserActionsProvider from 'components/Context/Users/UserActionsProvider';
import TopItemChartCard from 'components/Charts/TopItemChartCard'
import WaveChartCard from 'components/Charts/WaveChartCard'
import CustomDialog from 'components/UtilsComponents/Modal/CustomDialog'
import BackButton from 'components/UtilsComponents/BackButton';
import Pagination from "components/UtilsComponents/Pagination/Pagination";
import CompanyDetailsModal from 'components/UtilsComponents/Modal/CompanyDetailsModal';
import { ToastProvider, useToast } from 'components/UtilsComponents/Toast';

export {
    CustomDialog,
    CompanyDetailsModal,
    Pagination,
    LoginPage,
    BackButton,
    TrackingComponetCard,
    ProfilePage,
    ChartComponent,
    AppHeader,
    NavigationView,
    ErrorState,
    UserInfoModal,
    UsersListPage,
    EditUserPage,
    UserActionsProvider,
    OrderCardItem,
    OrderStatusIcon,
    NewOrderSelectRoutePage,
    NewOrderDetailsPage,
    OrdersListPage,
    OrderDetails,
    DeleteItemModal,
    SearchResultPage,
    Preferences,
    NewDeliveryWindow,
    DeliveryWindowsListPage,
    DeliveryWindowManagerPage,
    DeliveryWindowActionsProvider,
    DeliveryWindowCard,
    UnassignedShipmentsCard,
    ShipmentInfoWindow,
    ToastProvider,
    useToast,
    FilterButton,
    SearchBox,
    RequestPasswordResetPage,
    HomePage,
    TextBox,
    MapComponent,
    MapDebugPage,
    AddressForm,
    PrivacyPolicePage,
    Logout,
    ResetPasswordPage,
    PopupMenu,
    CompaniesListPage,
    ControlledSwitch,
    PriceInterval,
    PriceRangePanel,
    LoadingPage,
    DashboardPage,
    CurrencyInput,
    CurrencyInput2,
    NewCompanyPage,
    TopItemChartCard,
    WaveChartCard,
    CompanyActionsProvider,
}