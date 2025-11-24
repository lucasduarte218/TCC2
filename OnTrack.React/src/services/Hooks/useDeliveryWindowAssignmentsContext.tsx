import React, { createContext, useContext, ReactNode } from 'react';
import { useDeliveryWindowAssignmentsState } from 'services/state/deliveryWindowAssignmentsState';

type DeliveryWindowAssignmentsData = ReturnType<typeof useDeliveryWindowAssignmentsState>;

const DeliveryWindowAssignmentsContext = createContext<DeliveryWindowAssignmentsData | null>(null);

export const DeliveryWindowAssignmentsProvider: React.FC<{ children: ReactNode }> = ({ children }) => {
    const stateData = useDeliveryWindowAssignmentsState();

    return (
        <DeliveryWindowAssignmentsContext.Provider value={stateData}>
            {children}
        </DeliveryWindowAssignmentsContext.Provider>
    );
};

export const useDeliveryWindowAssignments = () => {
    const context = useContext(DeliveryWindowAssignmentsContext);
    if (context === null) {
        throw new Error('useDeliveryWindowAssignments deve ser usado dentro de um DeliveryWindowAssignmentsProvider');
    }
    return context;
};
