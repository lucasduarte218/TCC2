import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import {
    Address,
    DeliveryWindowStatus,
    ShipmentStatus,
    ShipmentType,
    User
} from 'types';

interface DeliveryState {
    availableDeliveryWindows: AvailableDeliveryWindow[];
    unassignedShipments: AvailableShipment[];
}

const initialState: DeliveryState = {
    availableDeliveryWindows: [],
    unassignedShipments: [],
};

const deliveryWindowManagementSlice = createSlice({
    name: 'deliveryWindowManager',
    initialState,
    reducers: {
        // We need to create a reducer to initialize the delivery windows with the current state of delivery windows and shipments
        populateDeliveryManagementData(state, action: PayloadAction<{
            availableDeliveryWindows: AvailableDeliveryWindow[],
            unassignedShipments: AvailableShipment[],
        }>) {
            state.availableDeliveryWindows = action.payload.availableDeliveryWindows;
            state.unassignedShipments = action.payload.unassignedShipments;
        },
        updateShipmentDeliveryWindow(
            state,
            action: PayloadAction<{
                orderId: number;
                type: 'Pickup' | 'Delivery';
                newDeliveryWindowId: number | null;
            }>
        ) {
            // Remover de todas as windows
            let shipment: AvailableShipment | undefined;
            state.availableDeliveryWindows.forEach(window => {
                const idx = window.shipments.findIndex(
                    s => s.orderId === action.payload.orderId && s.type === action.payload.type
                );
                if (idx !== -1) {
                    shipment = window.shipments[idx];
                    window.shipments.splice(idx, 1); // remove
                    window.shipments.sort((a, b) => a.orderId - b.orderId);
                }
            });

            // Remover dos unassignedShipments
            const unassignedIdx = state.unassignedShipments.findIndex(
                s => s.orderId === action.payload.orderId && s.type === action.payload.type
            );
            if (unassignedIdx !== -1) {
                shipment = state.unassignedShipments[unassignedIdx];
                state.unassignedShipments.splice(unassignedIdx, 1);
            }

            // Se não encontrou, pode criar um novo ou lançar erro
            if (!shipment) {
                console.warn('Shipment não encontrado em lugar nenhum');
                return;
            }

            // Inserir na nova window OU em unassigned
            if (action.payload.newDeliveryWindowId) {
                shipment.deliveryWindowId = action.payload.newDeliveryWindowId;
                const newWindow = state.availableDeliveryWindows.find(
                    window => window.deliveryWindowId === action.payload.newDeliveryWindowId
                );
                if (newWindow) {
                    newWindow.shipments.push(shipment);
                    newWindow.shipments.sort((a, b) => a.orderId - b.orderId);
                } else {
                    console.warn('Nova window não encontrada');
                }
            } else {
                shipment.deliveryWindowId = null;
                state.unassignedShipments.push(shipment);
            }

            shipment.deliveryWindowId = action.payload.newDeliveryWindowId;
        },
    },
});

export const {
    populateDeliveryManagementData,
    updateShipmentDeliveryWindow,
} = deliveryWindowManagementSlice.actions;

export default deliveryWindowManagementSlice.reducer;

export interface AvailableDeliveryWindow {
    deliveryWindowId: number;
    description: string;
    status: DeliveryWindowStatus;
    shipments: AvailableShipment[];
    courier?: User;
}

export interface AvailableShipment {
    orderId: number;
    type: ShipmentType;
    deliveryWindowId: number | null;
    orderDescription: string;
    status: ShipmentStatus;
    address: Address;
}