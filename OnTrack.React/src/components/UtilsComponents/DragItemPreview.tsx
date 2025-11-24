import { Body1, Caption1, Card, CardHeader, Subtitle1, Title3 } from '@fluentui/react-components';
import React, { useRef } from 'react';
import { usePreview } from 'react-dnd-preview';
import { Shipment } from 'types';
import utils from 'utils/Utils';

export default function DragItemPreview() {
    const preview = usePreview();

    if (!preview.display) return null;

    const { itemType, item, style, ref } = preview;

    return (
        <div ref={ref as React.LegacyRef<HTMLDivElement>} style={{
            ...style,
            zIndex: 1000,
        }}>
            {itemType === 'shipment' && (<ShipmentPreview shipment={item as Shipment} />)}
        </div>
    );
}

export function ShipmentPreview({ shipment }: { shipment: Shipment }) {

    return (
        <Card>
            <CardHeader
                image={<Title3>{shipment.orderId}</Title3>}
                header={<Body1>{shipment.orderDescription}</Body1>}
                description={<Caption1
                    style={{
                        color: utils.shipmentTypeColorMap[shipment.type],
                    }}
                >{utils.shipmentTypeMap[shipment.type]}</Caption1>}
            />
        </Card>
    );
}