import {
    Button,
    Caption1,
    Caption2,
    Card,
    CardFooter,
    CardHeader,
    CardPreview,
    Divider,
    Persona,
    Skeleton,
    SkeletonItem,
    Subtitle1,
    Title3
} from "@fluentui/react-components";
import InfoCardHover from "../../UtilsComponents/InfoCardHover";
import {
    Map16Regular,
    Open16Regular,
} from "@fluentui/react-icons";
import utils from "utils/Utils";

export default function DeliveryWindowHoverCard({ deliveryWindowId, children }) {

    return (
        <InfoCardHover
            id={deliveryWindowId}
            endPoint={'/DeliveryWindows'}
            loadDelay={1500}
            loadingPlaceholder={LoadingPlaceholder}
            dataMapper={DeliveryWindowCard}>
            {children}
        </InfoCardHover>
    );
}

const DeliveryWindowCard = (response) => {
    return (<Card appearance="subtle">
        <CardHeader
            header={<Title3>{response.data.description}</Title3>}
            description={<Caption1
                style={{
                    color: utils.deliveryWindowStatusColorMap[response.data.status]
                }}
            >{utils.deliveryWindowStatusMap[response.data.status]}</Caption1>}
            action={<Button
                disabled
                appearance="primary"
                shape="circular"
                icon={<Open16Regular />} />}
        />

        <Divider>Entregador</Divider>

        {response.data.courier ?
            (<CardHeader
                header={<Persona
                    size="medium"
                    avatar={{
                        color: 'colorful',
                    }}
                    name={response.data.courier.name}
                    secondaryText={response.data.courier.username}
                />}
                action={<Button
                    disabled
                    shape="circular"
                    icon={<Open16Regular />} />} />)
            :
            (<Caption1 style={{ fontStyle: 'italic' }}>Nenhum entregador atribuído</Caption1>)}

        <Divider>{response.data.shipments.length} entrega(s)</Divider>

        <ShipmentList shipments={response.data.shipments} />

    </Card>)
}

const ShipmentList = ({ shipments }) => {
    return (
        <CardPreview
            style={{
                maxHeight: '150px',
                overflowY: 'auto',
                padding: '0px 12px 12px 12px',
            }}>

            {shipments.length === 0 && (<Caption1 style={{ fontStyle: 'italic' }}>Nenhuma entrega atribuída</Caption1>)}

            <CardFooter>
                {shipments.map((shipment) => (
                    <ShipmentItem key={shipment.shipmentId} shipment={shipment} />
                ))}
            </CardFooter>
        </CardPreview>
    );
}

const ShipmentItem = ({ shipment }) => {
    return (
        <CardHeader
            image={<Subtitle1>{shipment.orderId}</Subtitle1>}
            header={<Caption1>{shipment.orderDescription}</Caption1>}
            description={
                <div style={{
                    display: 'grid',
                    gridTemplateColumns: '1fr'
                }}>
                    <Caption2 style={{
                        display: 'flex',
                        gap: '4px'
                    }}>
                        <span
                            style={{
                                color: utils.shipmentTypeColorMap[shipment.type],
                            }}
                        >{utils.shipmentTypeMap[shipment.type]}</span>
                        {" "} {" • "} {" "}
                        <span
                            style={{
                                color: utils.shipmentStatusColorMap[shipment.status],
                            }}
                        >{utils.shipmentStatusMap[shipment.status]}</span>
                    </Caption2>
                    <Caption2
                        style={{
                            opacity: '0.7',
                        }}
                    >{utils.formatAddress(shipment.address)}</Caption2>
                </div>}
            action={<Button
                disabled
                appearance="subtle"
                shape="circular"
                size="small"
                icon={<Map16Regular />}
            />}
        />
    );
}

const LoadingPlaceholder = () => {

    return (
        <div style={{
            width: "250px",
            padding: "12px",
        }}>
            <Skeleton>
                <div
                    style={{
                        display: "flex",
                        flexDirection: "column",
                        gap: "8px",
                    }}>
                    <div style={{
                        display: "grid",
                        gap: "8px",
                        gridTemplateColumns: "40px 1fr 40px",
                    }}>
                        <SkeletonItem size={40} />
                        <SkeletonItem size={40} />
                        <SkeletonItem size={40} shape="circle" />
                    </div>
                    <Divider />

                    <div style={{
                        display: "grid",
                        gap: "8px",
                        gridTemplateColumns: "32px 1fr 32px",
                    }}>
                        <SkeletonItem size={32} shape="circle" />
                        <SkeletonItem size={32} />
                        <SkeletonItem size={32} shape="circle" />
                    </div>
                    <Divider />
                    <SkeletonItem size={16} />
                    <SkeletonItem size={16} />
                    <SkeletonItem size={16} />
                    <SkeletonItem size={16} />
                </div>
            </Skeleton>
        </div>
    );
}