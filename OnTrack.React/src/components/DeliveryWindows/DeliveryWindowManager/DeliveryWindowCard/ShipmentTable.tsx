import {
    CollapseRelaxed
} from "@fluentui/react-motion-components-preview";
import {
    Button,
    Caption1,
    Caption1Strong,
    makeStyles,
    Popover,
    PopoverSurface,
    PopoverTrigger,
    Table,
    TableBody,
    TableCell,
    TableCellActions,
    TableCellLayout,
    TableHeader,
    TableHeaderCell,
    TableRow,
    Tooltip,
} from '@fluentui/react-components';
import { MoreHorizontal16Regular } from '@fluentui/react-icons';
import { ShipmentInfoWindow } from 'components/export';
import React from 'react';
import { DragPreviewImage, useDrag } from 'react-dnd';
import { AvailableShipment } from 'services/slices/deliveryWindowManagementSlice';
import utils from 'utils/Utils';
import { useMapContext } from "components/Maps/MapContext";

const emptyImage = 'data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///ywAAAAAAQABAAACAUwAOw==';

const useStyles = makeStyles({
    text: {
        overflow: "hidden",
        display: "block",
        textWrap: "nowrap",
        textOverflow: "ellipsis",
    },
});


export default function ShipmentTable({ shipments }: { shipments: AvailableShipment[] }) {

    return (<div>
        <Table
            size="extra-small"
            aria-label="Table with extra-small size"
        >
            <TableHeader>
                <TableRow>
                    <TableHeaderCell style={{ width: '65%' }}>
                        <Caption1Strong>Pedido</Caption1Strong>
                    </TableHeaderCell>
                    <TableHeaderCell>
                        <Caption1Strong>Tipo</Caption1Strong>
                    </TableHeaderCell>
                </TableRow>
            </TableHeader>

            <TableBody>
                {shipments.map(s => (<ShipmentBodyItem key={`${s.orderId}-${s.type}`} shipment={s} />))}
            </TableBody>

        </Table>
    </div>);
}

export function ShipmentBodyItem({ shipment }: { shipment: AvailableShipment }) {

    const styles = useStyles();

    const [{ isDragging, opacity }, dragRef, preview] = useDrag({
        type: 'shipment',
        previewOptions: {
            captureDraggingState: true,
        },
        item: () => (shipment),
        collect: (monitor) => ({
            opacity: monitor.isDragging() ? 0.0 : 1,
            isDragging: monitor.isDragging(),
        }),
    });

    const { setActiveInfoWindow, setCenter, panTo, setZoom, zoom } = useMapContext();

    return (<>
        <DragPreviewImage
            key={new Date().getTime()} /* Force re-render on each drag */
            connect={preview}
            src={emptyImage} />

        <CollapseRelaxed
            appear
            visible={!isDragging}
            animateOpacity
            orientation="vertical"
            unmountOnExit
        >
            <TableRow
                ref={dragRef}
                style={{
                    height: isDragging ? 0 : 'auto',
                    cursor: isDragging ? 'grabbing' : 'grab',
                }}>
                <TableCell>
                    <TableCellLayout truncate
                        media={<Caption1 style={{ opacity: 0.7 }}>{shipment.orderId}</Caption1>}>
                        <Caption1 className={styles.text} truncate>
                            {shipment.orderDescription}
                        </Caption1>
                    </TableCellLayout>
                </TableCell>

                <TableCell>
                    <TableCellLayout truncate>
                        <Caption1
                            style={{
                                color: utils.shipmentTypeColorMap[shipment.type],
                            }}
                        >
                            {utils.shipmentTypeMap[shipment.type]}
                        </Caption1>
                    </TableCellLayout>
                    <TableCellActions>
                        <Button
                            onClick={() => {
                                const zoomLevel = 15;
                                setZoom(zoom < zoomLevel ? zoomLevel : zoom);
                                setActiveInfoWindow(`${shipment.orderId}-${shipment.type.toLocaleLowerCase()}`)
                                panTo({
                                    lat: shipment.address.latitude!!,
                                    lng: shipment.address.longitude!!,
                                });
                            }}
                            size="small"
                            appearance="subtle"
                            icon={<MoreHorizontal16Regular />}
                        />
                    </TableCellActions>
                </TableCell>
            </TableRow>
        </CollapseRelaxed >
    </>);
}