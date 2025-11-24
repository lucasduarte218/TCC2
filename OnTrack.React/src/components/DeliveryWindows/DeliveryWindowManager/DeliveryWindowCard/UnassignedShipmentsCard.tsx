import {
    CollapseSnappy,
} from "@fluentui/react-motion-components-preview";
import {
    Caption1,
    Card,
    CardHeader,
    CardPreview,
    Divider,
    Subtitle1,
} from '@fluentui/react-components';
import React from 'react';
import ShipmentTable from './ShipmentTable';
import { useDrop } from 'react-dnd';
import { Shipment } from 'types';
import { useDeliveryWindowAssignments } from "services/contexts/deliveryWindowAssignments";

export default function UnassignedShipmentsCard() {

    const { assignShipmentToWindow, unassignedShipments } = useDeliveryWindowAssignments();

    const [{ canDrop, isOver }, drop] = useDrop(
        () => ({
            accept: 'shipment',
            canDrop: (item: Shipment) => item.deliveryWindowId !== null || item.deliveryWindowId === undefined,
            drop: (item: Shipment) => {
                assignShipmentToWindow(item.orderId, item.type, null);
            },
            collect: (monitor) => ({
                isOver: !!monitor.isOver(),
                canDrop: !!monitor.canDrop(),
            }),
        }),
        []
    )

    return (
        <Card
            ref={drop}
            appearance="filled-alternative">
            <CardPreview>
                <div
                    style={{
                        height: isOver ? '24px' : '6px',
                        transition: 'height 0.3s ease-in-out',
                        backgroundColor: 'black',
                    }}>
                    <CollapseSnappy
                        visible={isOver}
                        unmountOnExit
                    >
                        <div
                            style={{
                                display: 'flex',
                                justifyContent: 'center',
                                alignItems: 'center',
                                height: '100%',
                                color: 'white',
                            }}>
                            <Caption1>{canDrop ? 'Solte aqui para remover a rota desta entrega' : 'Arraste para uma rota para adicionar'}</Caption1>
                        </div>
                    </CollapseSnappy>
                </div>
            </CardPreview>
            <CardHeader
                header={<Subtitle1>Entregas sem rota</Subtitle1>}
                description={<Caption1>{unassignedShipments.length} entregas(s)</Caption1>}
            />
            <Divider />

            {unassignedShipments && unassignedShipments.length > 0 && (
                <ShipmentTable shipments={unassignedShipments} />
            )}

            {unassignedShipments && unassignedShipments.length === 0 && (
                <div style={{ display: "flex", justifyContent: "center" }}>

                    <Caption1><i>Todas as entregas estão com rotas atribuídas</i></Caption1>
                </div>
            )}
        </Card>
    );
}