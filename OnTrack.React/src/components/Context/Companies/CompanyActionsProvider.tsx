import React, {
    useRef,
    useState,
    useCallback
} from "react";
import { CompanyActionsContext } from "./CompanyActionsContext";
import CompanyEditingModal from "./CompanyEditingModal";
import CompanyActionDeleteModal from "./CompanyActionDeleteModal";
import { ModalState } from "..";

interface CompanyActionsProviderProps {
    children: React.ReactNode;
}

export default function CompanyActionsProvider({ children }: CompanyActionsProviderProps) {
    // Refs para os modais
    const editModalRef = useRef<any>(null);
    const deleteModalRef = useRef<any>(null);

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
        <CompanyActionsContext.Provider
            value={{
                // Funções para abrir os modais
                createCompany: (onSuccess) => openModal('create', null, onSuccess),
                editCompany: (id, onSuccess) => openModal('edit', id, onSuccess),
                deleteCompany: (id, onSuccess) => openModal('delete', id, onSuccess),
                state: {
                    id: state.id,
                    modalState: state.modalState,
                },
            }}
        >
            {children}

            {/* Modal de Edição */}
            <CompanyEditingModal
                ref={editModalRef}
                open={state.modalState === 'edit' || state.modalState === 'create'}
                onOpenChange={(open) => !open && closeModal()}
                id={state.id}
                onSave={saveEdit}
            />

            {/* Modal de Deleção */}
            <CompanyActionDeleteModal
                ref={deleteModalRef}
                open={state.modalState === 'delete'}
                onOpenChange={(open) => !open && closeModal()}
                id={state.id}
                onDelete={confirmDelete}
            />
        </CompanyActionsContext.Provider>
    );
}
