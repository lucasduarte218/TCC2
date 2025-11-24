import { useContext } from "react";
import { UserActionsContext } from "./UserActionsContext";

export function useUserActions() {
    const context = useContext(UserActionsContext);

    if (context === undefined) {
        throw new Error("useUserActions deve ser usado dentro de um UserActionsProvider");
    }

    return context;
}
