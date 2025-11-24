import { useEffect, useState } from "react";
import {
    Button,
    Caption1,
    Card,
    CardHeader,
    Menu,
    MenuDivider,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger,
    Spinner,
    SplitButton,
    Title3,
    Tooltip
} from "@fluentui/react-components";
import {
    DeliveryWindowCard,
    UnassignedShipmentsCard,
    ErrorState,
    ShipmentInfoWindow,
} from "components/export";
import Map from "components/Maps/Map";
import { MapProvider, useMapContext } from "components/Maps/MapContext";
import utils from "utils/Utils";
import {
    DeliveryWindowAssignmentsProvider,
    useDeliveryWindowAssignments
} from "services/contexts/deliveryWindowAssignments";
import {
    Add16Regular,
    ArrowSync16Regular,
    ArrowUndo16Regular,
    Save16Regular
} from "@fluentui/react-icons";
import './DeliveryWindowManagerPage.css'
import { useDeliveryWindowActions } from "components/Context/DeliveryWindows/DeliveryWindowActionsContext";
import usePageTitle from "services/hooks/UsePageTitle";

export default function DeliveryWindowManagerPageWrapper() {
    return (
        <DeliveryWindowAssignmentsProvider>
            <MapProvider
                initialOffset={{
                    x: 150,
                    y: 0
                }}
                initialMarkers={[]}
            >
                <DeliveryWindowManagerPage />
            </MapProvider>
        </DeliveryWindowAssignmentsProvider>
    );
}


const MapMarkersController = ({ availableDeliveryWindows, unassignedShipments }) => {
    const { addMarker, removeMarker, getMarkerById, updateMarker, markers } = useMapContext();

    const mapShipmentToMarker = (shipment) => ({
        id: `${shipment.orderId}-${shipment.type.toLowerCase()}`,
        position: {
            lat: shipment.address.latitude,
            lng: shipment.address.longitude
        },
        title: `#${shipment.orderDescription} - ${utils.shipmentTypeMap[shipment.type]}`,
        label: `#${shipment.orderId} - ${utils.shipmentTypeMap[shipment.type]}`,
        icon: generateSvgDataUrl(utils.getColorById(shipment.deliveryWindowId)),
        infoContent: <ShipmentInfoWindow shipment={shipment} />,
        deliveryWindowId: shipment.deliveryWindowId
    });

    useEffect(() => {
        const allShipments = availableDeliveryWindows.flatMap(dw => dw.shipments)
            .concat(unassignedShipments);

        allShipments.forEach(shipment => {
            const marker = mapShipmentToMarker(shipment);
            if (getMarkerById(marker.id)) {
                updateMarker(marker.id, marker);
            } else {
                addMarker(marker);
            }
        });

        // Remove markers that are not in the current shipments
        markers.forEach(marker => {
            const shipmentExists = allShipments.some(shipment =>
                marker.id === `${shipment.orderId}-${shipment.type.toLowerCase()}`);
            if (!shipmentExists) {
                removeMarker(marker.id);
            }
        });

    }, [availableDeliveryWindows, unassignedShipments, addMarker, removeMarker]);

    return null;
};

function DeliveryWindowManagerPage() {
    const isMapDisabled = false;

    usePageTitle('Gerenciar rotas');

    const {
        availableDeliveryWindows,
        unassignedShipments,
        refresh,
        isLoading,
        isError,
        error,
        discardChanges,
        hasPendingChanges,
        getPendingChangesCount,
    } = useDeliveryWindowAssignments();

    useEffect(() => {
        return () => {
            discardChanges();
        }
    }, []);

    const { of } = useMapContext();

    return (
        <div className='map-page-root'>
            <MapMarkersController
                availableDeliveryWindows={availableDeliveryWindows}
                unassignedShipments={unassignedShipments}
            />
            {(isLoading || isError) ?
                <div className="map-page-popup-root">
                    <Card>
                        {isLoading && <Spinner label={'Carregando informações'} />}
                        {isError && <ErrorState error={error} />}
                        {isError && <Button onClick={() => refresh()}>Tentar novamente</Button>}
                    </Card>
                </div>
                :
                (<div className='map-page-popup-root'>
                    <div className="keep-item-on-top">
                        <Card>
                            <CardHeader
                                header={<Title3>Gerenciar rotas</Title3>}
                                description={<Caption1
                                    style={{
                                        opacity: 0.7,
                                    }}>
                                    {hasPendingChanges() > 0 ? `Alterações pendentes: ${getPendingChangesCount()}` : `Nenhuma alteração pendente`}
                                </Caption1>}
                                action={<DeliveryWindowActionsButton />}
                            />
                        </Card>
                    </div>

                    <UnassignedShipmentsCard />

                    {availableDeliveryWindows && availableDeliveryWindows.map(dw => (
                        <DeliveryWindowCard key={dw.deliveryWindowId} deliveryWindow={dw} />
                    ))}
                </div>
                )}
            {
                isMapDisabled
                    ? <div style={{
                        background: 'linear-gradient(90deg, #d62b97, #3a0ca5)',
                        opacity: '0.6',
                        height: '100%',
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'center',
                        boxShadow: '0 0 10px rgba(0, 0, 0, 0.5)',
                    }}>
                        <h1 style={{
                            margin: 0,
                            color: '#fff',
                            textShadow: '2px 2px 4px rgba(0, 0, 0, 0.7)',
                        }}>Map disabled</h1>
                    </div>
                    : <Map
                        height='100%'
                        margin={{
                            left: 360
                        }}
                        darkMode={utils.isDarkMode()}
                    />
            }
        </div>
    );
}

const DeliveryWindowActionsButton = () => {

    const { createDeliveryWindow } = useDeliveryWindowActions();
    const { refresh,
        commitChanges,
        discardChanges,
        commitingChanges,
        hasPendingChanges,
    } = useDeliveryWindowAssignments();

    const onClick = () => commitChanges();

    const primaryActionButtonProps = {
        onClick,
        disabled: !hasPendingChanges() || commitingChanges,
    };

    return (
        <Menu positioning="below-end">
            <MenuTrigger disableButtonEnhancement>

                {(triggerProps) => (
                    <Tooltip content='Opções'
                        relationship="label"
                        positioning={"after"}
                        withArrow
                        showDelay={500}
                        hideDelay={500}
                    >
                        <SplitButton menuButton={triggerProps}
                            icon={commitingChanges ? <Spinner size="extra-tiny" /> : <Save16Regular />}
                            primaryActionButton={primaryActionButtonProps}
                        />
                    </Tooltip>
                )}
            </MenuTrigger>
            <MenuPopover>
                <MenuList>
                    <MenuItem
                        onClick={() => createDeliveryWindow(refresh)}
                        icon={<Add16Regular />}
                    >Nova rota</MenuItem>
                    <MenuItem
                        onClick={() => refresh(true)}
                        icon={<ArrowSync16Regular />}
                    >Sincronizar</MenuItem>
                    <MenuDivider />
                    <MenuItem
                        onClick={() => discardChanges()}
                        icon={<ArrowUndo16Regular />}
                        disabled={!hasPendingChanges()}
                    >Descartar alterações</MenuItem>
                </MenuList>
            </MenuPopover>
        </Menu >
    );
}


const generateSvgDataUrl = (primaryColor) => {
    const svgString = `
        <svg width="800px" height="800px" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
            <path opacity="1" d="M12 2C7.58172 2 4 6.00258 4 10.5C4 14.9622 6.55332 19.8124 10.5371 21.6744C11.4657 22.1085 12.5343 22.1085 13.4629 21.6744C17.4467 19.8124 20 14.9622 20 10.5C20 6.00258 16.4183 2 12 2Z" fill="${primaryColor}"
            stroke="#151515"/>
            <path opacity="0.8" d="M12 12.5C13.3807 12.5 14.5 11.3807 14.5 10C14.5 8.61929 13.3807 7.5 12 7.5C10.6193 7.5 9.5 8.61929 9.5 10C9.5 11.3807 10.6193 12.5 12 12.5Z" fill="white"
            stroke="#151515"/>
        </svg>`;
    return `data:image/svg+xml;base64,${btoa(svgString)}`
}