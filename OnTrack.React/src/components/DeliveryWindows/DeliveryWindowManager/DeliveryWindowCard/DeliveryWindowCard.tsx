import {
    Collapse,
    CollapseDelayed,
    CollapseRelaxed,
    CollapseSnappy,
} from "@fluentui/react-motion-components-preview";
import {
    Caption1,
    Card,
    CardHeader,
    CardPreview,
    Divider,
    Menu,
    MenuButton,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger,
    Subtitle1,
    Text,
    Title3,
    Tooltip,
} from "@fluentui/react-components";
import {
    Delete20Regular,
    Edit20Regular,
    MoreVertical20Regular,
    Warning16Regular
} from "@fluentui/react-icons";
import utils from "utils/Utils";
import React from "react";
import { AvailableDeliveryWindow } from "services/slices/deliveryWindowManagementSlice";
import ShipmentTable from "./ShipmentTable";
import { useDeliveryWindowActions } from "components/Context/DeliveryWindows/DeliveryWindowActionsContext";
import { useDeliveryWindowAssignments } from "services/contexts/deliveryWindowAssignments";
import { useDrop } from "react-dnd";
import { Shipment } from "types";

interface DeliveryWindowCardProps {
    deliveryWindow: AvailableDeliveryWindow;
}

export default function DeliveryWindowCard({ deliveryWindow }: DeliveryWindowCardProps) {

    const { editDeliveryWindow, deleteDeliveryWindow } = useDeliveryWindowActions();
    const { refresh, assignShipmentToWindow } = useDeliveryWindowAssignments();
    const [{ canDrop, isOver }, drop] = useDrop(
        () => ({
            accept: 'shipment',
            canDrop: (item: Shipment) => item.deliveryWindowId !== deliveryWindow.deliveryWindowId,
            drop: (item: Shipment) => {
                assignShipmentToWindow(item.orderId, item.type, deliveryWindow.deliveryWindowId);
            },
            collect: (monitor) => ({
                isOver: !!monitor.isOver(),
                canDrop: !!monitor.canDrop(),
            }),
        }),
        []
    )

    const onDeliveryWindowEditingSucccess = () => {
        refresh(true);
    }

    return (
        <Card
            ref={drop}
            appearance="filled-alternative">
            <CardPreview>
                <div
                    style={{
                        height: isOver ? '24px' : '6px',
                        transition: 'height 0.3s ease-in-out',
                        backgroundColor: utils.getColorById(deliveryWindow.deliveryWindowId),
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
                                color: utils.getColorContrast(utils.getColorById(deliveryWindow.deliveryWindowId)),
                            }}>
                            {!canDrop && <Warning16Regular />}
                            <Caption1>{canDrop ? 'Adicionar nesta rota' : 'Esta entrega já pertence a esta rota'}</Caption1>
                        </div>
                    </CollapseSnappy>
                </div>
            </CardPreview>

            <CardHeader
                image={deliveryWindow.deliveryWindowId && <Title3
                    style={{ color: utils.getColorById(deliveryWindow.deliveryWindowId) }}
                >{deliveryWindow.deliveryWindowId}</Title3>}
                header={<Subtitle1>{deliveryWindow.description}</Subtitle1>}
                description={deliveryWindow.courier && <Tooltip
                    content={'Entregador desta rota'}
                    relationship="label"
                    positioning={"after"}
                    withArrow
                    showDelay={500}
                    hideDelay={500}
                ><Caption1>{deliveryWindow.courier?.name}</Caption1></Tooltip>}
                action={<Menu positioning={{ autoSize: true }}>
                    <MenuTrigger disableButtonEnhancement>
                        <Tooltip
                            content={'Mais opções'}
                            relationship="label"
                            positioning={"after"}
                            withArrow
                            showDelay={500}
                            hideDelay={500}
                        >
                            <MenuButton
                                appearance="subtle"
                                icon={<MoreVertical20Regular />}

                            />
                        </Tooltip>
                    </MenuTrigger>
                    <MenuPopover>
                        <MenuList>
                            <MenuItem
                                icon={<Edit20Regular />}
                                onClick={() => {
                                    editDeliveryWindow(deliveryWindow.deliveryWindowId, onDeliveryWindowEditingSucccess);
                                }}
                            >Editar</MenuItem>
                        </MenuList>

                        <MenuItem
                            icon={<Delete20Regular />}
                            onClick={() => {
                                deleteDeliveryWindow(deliveryWindow.deliveryWindowId, onDeliveryWindowEditingSucccess);
                            }}
                        >Excluir</MenuItem>
                    </MenuPopover>
                </Menu>

                }
            />

            <Divider />

            {deliveryWindow.shipments && deliveryWindow.shipments.length > 0 && (
                <ShipmentTable shipments={deliveryWindow.shipments} />
            )}

            <Collapse
                visible={deliveryWindow.shipments && deliveryWindow.shipments.length === 0}
                unmountOnExit
            >
                <div style={{ display: "flex", justifyContent: "center" }}>
                    <Caption1><i>Não há entregas nesta rota</i></Caption1>
                </div>
            </Collapse>
        </Card>
    );
}