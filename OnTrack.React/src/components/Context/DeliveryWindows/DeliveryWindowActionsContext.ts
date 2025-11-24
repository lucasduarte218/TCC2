import { createContext, useContext } from 'react';
import { ModalState } from '..';

export default interface DeliveryWindowActionsContextType {
    createDeliveryWindow: (onSuccess: () => void) => void;
    editDeliveryWindow: (id: number, onSuccess: () => void) => void;
    deleteDeliveryWindow: (id: number, onSuccess: () => void) => void;
    state: {
        id: number | null;
        modalState: ModalState;
    };
}

export const DeliveryWindowActionsContext = createContext<DeliveryWindowActionsContextType>({
    createDeliveryWindow: () => { },
    editDeliveryWindow: () => { },
    deleteDeliveryWindow: () => { },

    state: {
        id: null,
        modalState: 'none',
    }
});

export const useDeliveryWindowActions = () => {
    const context = useContext(DeliveryWindowActionsContext);
    if (context === undefined) {
        throw new Error('useDeliveryWindowActions must be used within a DeliveryWindowActionsProvider');
    }
    return context;
}
