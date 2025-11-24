import { createContext, useContext } from "react";
import { ModalState } from "..";

interface OrderActionsContextState {
    id: number | null;
    modalState: ModalState;
}

interface OrderActionsContextType {
    viewOrderDetails: (id: number) => void;
    state: OrderActionsContextState;
}

export const OrderActionsContext = createContext<OrderActionsContextType>({
    viewOrderDetails: () => { },
    state: {
        id: null,
        modalState: 'none'
    }
});

export const useOrderActions = () => {
    const context = useContext(OrderActionsContext);
    if (context === undefined) {
        throw new Error('useOrderActions must be used within an OrderActionsProvider');
    }
    return context;
};