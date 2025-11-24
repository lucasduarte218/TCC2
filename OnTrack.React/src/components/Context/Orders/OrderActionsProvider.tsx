import React, {
    useRef,
    useState,
    useCallback
} from "react";
import { OrderActionsContext } from "./OrderActionsContext";
import OrderDetailsDrawer from "./OrderDetailsDrawer";
import { ModalState } from "..";

interface OrderActionsProviderProps {
    children: React.ReactNode;
}

export default function OrderActionsProvider({ children }: OrderActionsProviderProps) {
    // Ref para o drawer
    const detailsDrawerRef = useRef<any>(null);

    const [state, setState] = useState({
        id: null as number | null,
        modalState: 'none' as ModalState,
        onSuccessCallback: null as ((data: any) => void) | null,
    });

    const openModal = useCallback((modalState: ModalState, id: number | null = null, onSuccess: ((data: any) => void) | null = null) => {
        setState({ modalState, id, onSuccessCallback: onSuccess });
    }, []);

    const closeModal = useCallback(() => {
        setState({ modalState: 'none', id: null, onSuccessCallback: null });
    }, []);

    return (
        <OrderActionsContext.Provider
            value={{
                // Função para abrir o drawer
                viewOrderDetails: (id: number) => openModal('info', id),

                // Estado do drawer
                state: {
                    id: state.id,
                    modalState: state.modalState,
                },
            }}
        >
            {children}

            {/* Drawer de Detalhes */}
            <OrderDetailsDrawer
                ref={detailsDrawerRef}
                open={state.modalState === 'info'}
                onOpenChange={(open) => !open && closeModal()}
                orderId={state.id}
                result={null}
            />
        </OrderActionsContext.Provider>
    );
}
