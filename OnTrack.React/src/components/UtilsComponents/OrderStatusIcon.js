import { Tooltip } from "@fluentui/react-components";
import {
    ErrorCircle16Filled,
    ErrorCircle20Filled,
    ErrorCircle24Filled,
    Dismiss16Filled,
    Dismiss20Filled,
    Dismiss24Filled,
    Clock16Filled,
    Clock20Filled,
    Clock24Filled,
    BoxArrowLeftFilled,
    BoxArrowLeft20Filled,
    BoxArrowLeft24Filled,
    New16Filled,
    New20Filled,
    New24Filled,
    BuildingRetailFilled,
    BuildingRetail20Filled,
    BuildingRetail24Filled,
    VehicleTruckCubeFilled,
    VehicleTruckCube20Filled,
    VehicleTruckCube24Filled,
    DocumentCheckmark16Filled,
    DocumentCheckmark20Filled,
    DocumentCheckmark24Filled,
    CheckmarkCircle16Filled,
    CheckmarkCircle24Filled,
    CheckmarkCircle20Filled,

} from "@fluentui/react-icons";
import utils from "utils/Utils";

export default function OrderStatusIcon({
    status,
    color,
    size,
    disableTooltip
}) {
    if (!size) {
        size = 16;
    }
    if (!status) {
        status = ''
    }

    switch (color) {
        case "brand":
            color = "var(--vai-vuado-color)";
            break;

        case "inverted":
            color = "white";
            break;

        case "colorful":
            color = utils.orderStatusColorMap[status]
            break;
    }

    const Content = () => (<div
        style={{
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            height: '100%'
        }}>
        {status.localeCompare("Created", "en-US", { sensitivity: "base" }) === 0 && <CreatedIcon size={size} color={color} />}

        {status.localeCompare('Confirmed', "pt-BR", { sensitivity: "base" }) === 0 && <ConfirmedIcon size={size} color={color} />}

        {status.localeCompare('AwaitingPickup', "pt-BR", { sensitivity: "base" }) === 0 && <AwaitingPickupIcon size={size} color={color} />}

        {status.localeCompare('PickedUp', "pt-BR", { sensitivity: "base" }) === 0 && <PickedUpIcon size={size} color={color} />}

        {status.localeCompare('AtWarehouse', "pt-BR", { sensitivity: "base" }) === 0 && <AtWarehouseIcon size={size} color={color} />}

        {status.localeCompare("InTransitToCustomer", "en-US", { sensitivity: "base" }) === 0 && <InTransitToCustomerIcon size={size} color={color} />}

        {status.localeCompare('Delivered', "en-US", { sensitivity: "base" }) === 0 && <DeliveredIcon size={size} color={color} />}

        {status.localeCompare('Canceled', "en-US", { sensitivity: "base" }) === 0 && <CanceledIcon size={size} color={color} />}

        {status.localeCompare('DeliveryFailed', "en-US", { sensitivity: "base" }) === 0 && <DeliveryFailIcon size={size} color={color} />}
    </div>)

    return (<Content />)
}
function CreatedIcon({ size, color }) {
    switch (size) {
        case 16: return <New16Filled color={color} />
        case 20: return <New20Filled color={color} />
        case 24: return <New24Filled color={color} />
        default: return <New16Filled color={color} />
    }
}

function ConfirmedIcon({ size, color }) {
    switch (size) {
        case 16: return <DocumentCheckmark16Filled color={color} />
        case 20: return <DocumentCheckmark20Filled color={color} />
        case 24: return <DocumentCheckmark24Filled color={color} />
        default: return <DocumentCheckmark16Filled color={color} />
    }
}

function AwaitingPickupIcon({ size, color }) {
    switch (size) {
        case 16: return <Clock16Filled color={color} />
        case 20: return <Clock20Filled color={color} />
        case 24: return <Clock24Filled color={color} />
        default: return <Clock16Filled color={color} />
    }
}

function PickedUpIcon({ size, color }) {
    switch (size) {
        case 16: return <BoxArrowLeftFilled color={color} />
        case 20: return <BoxArrowLeft20Filled color={color} />
        case 24: return <BoxArrowLeft24Filled color={color} />
        default: return <BoxArrowLeftFilled color={color} />
    }
}

function AtWarehouseIcon({ size, color }) {
    switch (size) {
        case 16: return <BuildingRetailFilled color={color} />
        case 20: return <BuildingRetail20Filled color={color} />
        case 24: return <BuildingRetail24Filled color={color} />
        default: return <BuildingRetailFilled color={color} />
    }
}

function InTransitToCustomerIcon({ size, color }) {
    switch (size) {
        case 16: return <VehicleTruckCubeFilled color={color} />
        case 20: return <VehicleTruckCube20Filled color={color} />
        case 24: return <VehicleTruckCube24Filled color={color} />
        default: return <VehicleTruckCubeFilled color={color} />
    }
}

function DeliveredIcon({ size, color }) {
    switch (size) {
        case 16: return <CheckmarkCircle16Filled color={color} />
        case 20: return <CheckmarkCircle20Filled color={color} />
        case 24: return <CheckmarkCircle24Filled color={color} />
        default: return <CheckmarkCircle16Filled color={color} />
    }
}

function CanceledIcon({ size, color }) {
    switch (size) {
        case 16: return <Dismiss16Filled color={color} />
        case 20: return <Dismiss20Filled color={color} />
        case 24: return <Dismiss24Filled color={color} />
        default: return <Dismiss16Filled color={color} />
    }
}

function DeliveryFailIcon({ size, color }) {
    switch (size) {
        case 16: return <ErrorCircle16Filled color={color} />
        case 20: return <ErrorCircle20Filled color={color} />
        case 24: return <ErrorCircle24Filled color={color} />
        default: return <ErrorCircle16Filled color={color} />
    }
}