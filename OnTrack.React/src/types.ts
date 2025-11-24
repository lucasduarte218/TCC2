export interface ApiResponse<T> {
    data: T;
    status: string;
}
export interface DeliveryWindow {
    deliveryWindowId: number;
    description: string;
    status: DeliveryWindowStatus;
    courier?: User
    shipments?: Shipment[];
}

export interface Order {
    orderId: number;
    description: string;
    status: OrderStatus;
    type: OrderType;
    customerName: string;
    company?: Company;
    createdAt: string;
    pickup: Shipment;
    delivery: Shipment;
    deliveredAt?: string;
}

export interface Shipment {
    orderId: number;
    deliveryWindowId: number | null;
    orderDescription: string;
    type: ShipmentType;
    status: ShipmentStatus;
    address: Address;
    Order: Order;
}

export interface Company {
    companyId: number;
    name: string;
    cnpj?: string;
    phone?: string;
    email?: string;
    socialMedia?: string;
    pixKey?: string;
    address?: Address;
    contract?: Contract
}

export interface User {
    username: string;
    name: string;
    email?: string;
    phone?: string;
    type: UserType;
    address?: Address;
}

export interface Address {
    latitude?: number | null;
    longitude?: number | null;
    street?: string;
    city?: string;
    state?: string;
    postalCode?: string;
    district?: string;
    number?: string;
    complement?: string;
    reference?: string;
}

export interface Contract {
    contractId: number;
    totalStandardDeliveries: number;
    totalExpressDeliveries: number;
    prices: PriceRange[];
}

export interface PriceRange {
    endInMeters: number;
    price: number;
}

export interface OrderRoute {
    distanceInMeters: number;
    duration: string;
    encodedPolyline: string;
    calculatedAt: string;
    price: number;
}

export interface Payment {
    type: PaymentType;
    amount: number;
    installments: number;
    status: PaymentStatus;
    paidAt?: string;
}


export type DeliveryWindowStatus = 'Created' | 'InProgress' | 'Completed';

export type OrderStatus = 'Confirmed' | 'Pending' | 'Cancelled';

export type OrderType = 'Standard' | 'Express';

export type ShipmentStatus = 'Awaiting' | 'InProgress' | 'Completed';

export type ShipmentType = 'Pickup' | 'Delivery';

export type UserType = 'Root' | 'Admin' | 'Courier' | 'Merchant' | 'Operator';

export type PaymentType = 'CreditCard' | 'DebitCard' | 'Pix' | 'Cash';

export type PaymentStatus = 'Unpaid' | 'Paid';