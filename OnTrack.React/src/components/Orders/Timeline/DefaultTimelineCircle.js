import {
    VehicleTruckProfile20Filled,
    Checkmark20Filled,
    ErrorCircle20Filled,
    Dismiss20Filled,
    Clock20Filled,
    BoxArrowLeft20Filled,
    BuildingRetail20Filled,
    New20Filled,
    DocumentCheckmark20Filled,

} from "@fluentui/react-icons";
import utils from "utils/Utils";
import './OrderStatusTimeline.css'

export default function DefaultTimelineCircle({ status }) {
    return (<div className='order-status-timeline-list-circle'
        style={{
            background: 'var(--colorNeutralBackground1)',
            width: '28px',
            height: '28px',
            outline: `2px solid ${utils.orderStatusColorMap[status]}`,
            border: 'none',
            color: utils.orderStatusColorMap[status]
        }}>
        {status.localeCompare("Created", "pt-BR", { sensitivity: "base" }) === 0 && <New20Filled />}
        {status.localeCompare('Confirmed', "pt-BR", { sensitivity: "base" }) === 0 && <DocumentCheckmark20Filled />}
        {status.localeCompare('AwaitingPickup', "pt-BR", { sensitivity: "base" }) === 0 && <Clock20Filled />}
        {status.localeCompare('PickedUp', "pt-BR", { sensitivity: "base" }) === 0 && <BoxArrowLeft20Filled />}
        {status.localeCompare('AtWarehouse', "pt-BR", { sensitivity: "base" }) === 0 && <BuildingRetail20Filled />}
        {status.localeCompare("InTransitToCustomer", "pt-BR", { sensitivity: "base" }) === 0 && <VehicleTruckProfile20Filled />}
        {status.localeCompare('Delivered', "pt-BR", { sensitivity: "base" }) === 0 && <Checkmark20Filled />}
        {status.localeCompare('Canceled', "pt-BR", { sensitivity: "base" }) === 0 && <Dismiss20Filled />}
        {status.localeCompare('DeliveryFailed', "pt-BR", { sensitivity: "base" }) === 0 && <ErrorCircle20Filled />}
    </div>)
}