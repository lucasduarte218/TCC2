import { Order, OrderRoute, OrderStatus, OrderType, Payment, Shipment, ShipmentStatus, ShipmentType, User } from "../../../types";
import { Address, Company } from "../../../types";

// Extensão do tipo Order para incluir os campos adicionais que estão sendo usados
export interface ExtendedOrder extends Order {
    comments?: string;
    route?: OrderRoute;
    payment: Payment;
    statusHistory: OrderHistoryItem[];
}

export interface OrderHistoryItem {
    status: OrderStatus;
    date: string;
    user: User;
}