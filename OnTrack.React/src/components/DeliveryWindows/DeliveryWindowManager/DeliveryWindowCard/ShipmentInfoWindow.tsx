import React from "react";
import {
    Button,
    Caption1,
    Card,
    CardHeader,
    CardPreview,
    Combobox,
    Divider,
    Field,
    Option,
    OptionOnSelectData,
    Text,
    Title3,
    Tooltip,
} from "@fluentui/react-components";

import {
    Circle16Filled,
    Dismiss16Filled,
    Open16Regular,
} from "@fluentui/react-icons";
import utils from "utils/Utils";
import { AvailableShipment } from "services/slices/deliveryWindowManagementSlice";
import { useDeliveryWindowAssignments } from "services/contexts/deliveryWindowAssignments";
import { useMapContext } from "components/Maps/MapContext";
import { useOrderActions } from "components/Context/Orders/OrderActionsContext";

interface ShipmentInfoWindowProps {
    shipment: AvailableShipment;
}

export default function ShipmentInfoWindow({ shipment }: ShipmentInfoWindowProps) {

    const { availableDeliveryWindows, assignShipmentToWindow } = useDeliveryWindowAssignments();
    const { viewOrderDetails } = useOrderActions();
    const { setActiveInfoWindow } = useMapContext();

    const handleDeliveryWindowChange = (deliveryWindowId: number | string | null) => {
        let newDeliveryWindowId: number | null = null;
        if (deliveryWindowId) {
            newDeliveryWindowId = typeof deliveryWindowId === 'number' ? deliveryWindowId : parseInt(deliveryWindowId);
        }
        assignShipmentToWindow(shipment.orderId, shipment.type, newDeliveryWindowId);
    };

    const getUniqueId = (deliveryWindowId: number | null) => {
        if (deliveryWindowId === null) {
            return "Nenhuma";
        }
        const deliveryWindow = availableDeliveryWindows.find(dw => dw.deliveryWindowId === deliveryWindowId);
        return deliveryWindow ? `${deliveryWindow.deliveryWindowId} - ${deliveryWindow.description}` : "Desconhecido";
    };

    return (
        <Card appearance="subtle">
            <CardPreview>
                <div
                    style={{
                        backgroundColor: utils.getColorById(shipment.deliveryWindowId),
                        color: utils.getColorContrast(utils.getColorById(shipment.deliveryWindowId)),
                    }}
                >
                    <div
                        style={{
                            display: 'flex',
                            justifyContent: 'space-between',
                            padding: '8px 12px',
                            alignItems: 'center',
                            color: utils.getColorContrast(utils.getColorById(shipment.deliveryWindowId)),
                        }}>

                        <span
                            style={{
                                maxWidth: '300px'
                            }}>
                            <Caption1>{utils.formatAddress(shipment.address)}</Caption1>
                        </span>

                        <Tooltip
                            content="Fechar"
                            relationship="label"
                            positioning={'after'}
                            withArrow
                            showDelay={500}
                            hideDelay={500}>
                            <Button
                                appearance="transparent"
                                onClick={() => setActiveInfoWindow(null)}
                                icon={<Dismiss16Filled color={utils.getColorContrast(utils.getColorById(shipment.deliveryWindowId))} />}
                                style={{ marginLeft: '8px' }}
                            />
                        </Tooltip>
                    </div>
                </div>

            </CardPreview>
            <CardHeader
                action={
                    <Tooltip
                        content="Abrir detalhes do pedido"
                        relationship="label"
                        positioning={'after'}
                        withArrow
                        showDelay={500}
                        hideDelay={500}>
                        <Button
                            onClick={() => viewOrderDetails(shipment.orderId)}
                            appearance="subtle"
                            icon={<Open16Regular />}
                        />
                    </Tooltip>
                }
                image={<Title3>{shipment.orderId}</Title3>}
                header={<Text weight="semibold">{shipment.orderDescription}</Text>}
                description={
                    <>
                        <Caption1
                            style={{
                                color: utils.shipmentTypeColorMap[shipment.type],
                                fontWeight: 'bold'
                            }}
                        >{utils.shipmentTypeMap[shipment.type]}</Caption1>
                        <Caption1 style={{ opacity: '0.6', marginLeft: '4px' }}>• {utils.shipmentStatusMap[shipment.status]} </Caption1>
                    </>
                }
            />

            <Divider />

            <Field label={<Text>{`Rota de ${shipment.type === 'Pickup' ? 'coleta' : 'entrega'}`}</Text>}>
                <Combobox
                    value={getUniqueId(shipment.deliveryWindowId)}
                    selectedOptions={[getUniqueId(shipment.deliveryWindowId)]}
                    onOptionSelect={(ev: React.SyntheticEvent, data: OptionOnSelectData) => {
                        if (data.optionValue === 'Nenhuma') {
                            handleDeliveryWindowChange(null);
                        } else {
                            handleDeliveryWindowChange(data.selectedOptions[0]);
                        }
                    }}
                >

                    <Option value="Nenhuma" text="Nenhuma">
                        <div
                            style={{
                                display: 'flex',
                                alignItems: 'center',
                                gap: '4px',
                            }}>
                            <Circle16Filled color='black' />
                            Nenhuma
                        </div>
                    </Option>
                    {availableDeliveryWindows.map(dw => (
                        <Option
                            key={dw.deliveryWindowId.toString()}
                            value={getUniqueId(dw.deliveryWindowId)}
                            text={getUniqueId(dw.deliveryWindowId)}
                        >
                            <div
                                style={{
                                    display: 'flex',
                                    alignItems: 'center',
                                    gap: '4px',
                                }}>
                                <Circle16Filled color={utils.getColorById(dw.deliveryWindowId)} />
                                {dw.deliveryWindowId} - {dw.description}
                            </div>
                        </Option>
                    ))}
                </Combobox>
            </Field>

        </Card>

    );
}