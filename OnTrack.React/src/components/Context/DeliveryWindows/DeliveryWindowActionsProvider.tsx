import React, {
    useRef,
    useState,
    useCallback,
} from "react";
import { DeliveryWindowActionsContext } from './DeliveryWindowActionsContext'
import DeliveryWindowActionDeleteModal from "./DeliveryWindowActionDeleteModal";
import DeliveryWindowEditingModal from "./DeliveryWindowEditingModal";
import { ModalState } from "..";

interface DeliveryWindowActionsProviderProps {
    children: React.ReactNode;
}

export default function DeliveryWindowActionsProvider({ children }: DeliveryWindowActionsProviderProps) {
    // Refs para os modais
    const editModalRef = useRef<any>();
    const deleteModalRef = useRef<any>();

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


    const saveEdit = useCallback(async () => {
        if (editModalRef.current) {
            const response = await editModalRef.current.save();

            if (response?.success) {

                state.onSuccessCallback?.(response.data);
                closeModal();
            }
        }
    }, [state.onSuccessCallback, closeModal]);

    const confirmDelete = useCallback(async () => {
        if (deleteModalRef.current) {
            const response = await deleteModalRef.current.delete();

            if (response?.success) {
                state.onSuccessCallback?.(response.data);
                closeModal();
            }
        }
    }, [state.onSuccessCallback, closeModal]);



    return (
        <DeliveryWindowActionsContext.Provider
            value={{
                // Funções para abrir os modais
                createDeliveryWindow: (onSuccess) => openModal("create", null, onSuccess),
                editDeliveryWindow: (id, onSuccess) => openModal("edit", id, onSuccess),
                deleteDeliveryWindow: (id, onSuccess) => openModal("delete", id, onSuccess),

                // Estado dos modais
                state: {
                    id: state.id,
                    modalState: state.modalState,
                },
            }}
        >
            {children}

            {/* Modal de Edição */}
            <DeliveryWindowEditingModal
                ref={editModalRef}
                open={state.modalState === "edit" || state.modalState === "create"}
                onOpenChange={(open) => !open && closeModal()}
                id={state.id}
                onSave={saveEdit}
            />

            {/* Modal de Deleção */}
            <DeliveryWindowActionDeleteModal
                ref={deleteModalRef}
                open={state.modalState === "delete"}
                onOpenChange={(open) => !open && closeModal()}
                id={state.id}
                onDelete={confirmDelete}
            />
        </DeliveryWindowActionsContext.Provider>
    )
}