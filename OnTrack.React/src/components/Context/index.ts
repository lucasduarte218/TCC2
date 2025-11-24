export type ModalState = 'create' | 'edit' | 'delete' | 'info' | 'none';

// Exportando os novos contextos de Orders
export { OrderActionsContext } from "./Orders/OrderActionsContext";
export { default as OrderActionsProvider } from "./Orders/OrderActionsProvider";