import { createContext } from "react";
import { ModalState } from "..";

interface UserActionsContextType {
    createUser: (onSuccess?: ((data: any) => void) | null) => void;
    editUser: (username: string, onSuccess?: ((data: any) => void) | null) => void;
    deleteUser: (username: string, onSuccess?: ((data: any) => void) | null) => void;
    showInfo: (username: string) => void;
    state: {
        username: string | null;
        modalState: ModalState;
    };
}

export const UserActionsContext = createContext<UserActionsContextType>({
    createUser: () => { },
    editUser: () => { },
    deleteUser: () => { },
    showInfo: () => { },
    state: {
        username: null,
        modalState: "none"
    }
});
