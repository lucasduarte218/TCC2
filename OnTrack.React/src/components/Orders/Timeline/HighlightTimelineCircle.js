import {
    VehicleTruckProfile24Filled,
    Checkmark24Filled,
    ErrorCircle24Filled,
    Dismiss24Filled,
    Clock24Filled,
    BoxArrowLeft24Filled,
    BuildingRetail24Filled,
    New24Filled,
    DocumentCheckmark24Filled,

} from "@fluentui/react-icons";
import utils from "utils/Utils";
import './OrderStatusTimeline.css'

export default function HighlightTimelineCircle({ status }) {
    return (<div className='order-status-timeline-list-circle'
        style={{
            background: utils.orderStatusColorMap[status],
            width: '38px',
            height: '38px',
            outline: `2px solid ${utils.orderStatusColorMap[status]}`,
            border: '2px solid'
        }}>
        {status.localeCompare("Created", "pt-BR", { sensitivity: "base" }) === 0 && <New24Filled />}
        {status.localeCompare('Confirmed', "pt-BR", { sensitivity: "base" }) === 0 && <DocumentCheckmark24Filled />}
        {status.localeCompare('AwaitingPickup', "pt-BR", { sensitivity: "base" }) === 0 && <Clock24Filled />}
        {status.localeCompare('PickedUp', "pt-BR", { sensitivity: "base" }) === 0 && <BoxArrowLeft24Filled />}
        {status.localeCompare('AtWarehouse', "pt-BR", { sensitivity: "base" }) === 0 && <BuildingRetail24Filled />}
        {status.localeCompare("InTransitToCustomer", "pt-BR", { sensitivity: "base" }) === 0 && <VehicleTruckProfile24Filled />}
        {status.localeCompare('Delivered', "pt-BR", { sensitivity: "base" }) === 0 && <Checkmark24Filled />}
        {status.localeCompare('Canceled', "pt-BR", { sensitivity: "base" }) === 0 && <Dismiss24Filled />}
        {status.localeCompare('DeliveryFailed', "pt-BR", { sensitivity: "base" }) === 0 && <ErrorCircle24Filled />}
    </div>)
}