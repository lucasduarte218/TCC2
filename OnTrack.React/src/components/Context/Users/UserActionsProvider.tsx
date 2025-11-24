import React, {
    useRef,
    useState,
    useCallback
} from "react";
import { UserActionsContext } from "./UserActionsContext";
import UserEditingModal from "./UserEditingModal";
import UserActionDeleteModal from "./UserActionDeleteModal";
import { ModalState } from "..";
import UserInfoModal from "./UserInfoModal";

interface UserActionsProviderProps {
    children: React.ReactNode;
}

export default function UserActionsProvider({ children }: UserActionsProviderProps) {
    // Refs para os modais
    const editModalRef = useRef<any>(null);
    const deleteModalRef = useRef<any>(null);
    const infoModalRef = useRef<any>(null);

    const [state, setState] = useState({
        username: null as string | null,
        modalState: 'none' as ModalState,
        onSuccessCallback: null as ((data: any) => void) | null,
    });

    const openModal = useCallback((modalState: ModalState, username: string | null = null, onSuccess: ((data: any) => void) | null = null) => {
        setState({ modalState, username, onSuccessCallback: onSuccess });
    }, []);

    const closeModal = useCallback(() => {
        setState({ modalState: 'none', username: null, onSuccessCallback: null });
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
        <UserActionsContext.Provider
            value={{
                // Funções para abrir os modais
                createUser: (onSuccess) => openModal('create', null, onSuccess),
                editUser: (username, onSuccess) => openModal('edit', username, onSuccess),
                deleteUser: (username, onSuccess) => openModal('delete', username, onSuccess),
                showInfo: (username) => openModal('info', username, null),

                // Estado dos modais
                state: {
                    username: state.username,
                    modalState: state.modalState,
                },
            }}
        >
            {children}

            {/* Modal de Edição */}
            <UserEditingModal
                ref={editModalRef}
                open={state.modalState === 'create' || state.modalState === 'edit'}
                onOpenChange={(open) => !open && closeModal()}
                username={state.username}
                onSave={saveEdit}
            />

            <UserInfoModal
                ref={infoModalRef}
                open={state.modalState === 'info'}
                onOpenChange={(open) => !open && closeModal()}
                username={state.username}
            />

            {/* Modal de Deleção */}
            <UserActionDeleteModal
                ref={deleteModalRef}
                open={state.modalState === 'delete'}
                onOpenChange={(open) => !open && closeModal()}
                username={state.username}
                onDelete={confirmDelete}
            />
        </UserActionsContext.Provider>
    );
}
