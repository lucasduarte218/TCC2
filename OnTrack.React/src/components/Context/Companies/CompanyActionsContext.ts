import { createContext, useContext } from 'react';
import { ModalState } from 'components/Context/index';

export interface CompanyActionsContextType {
    // Funções para abrir os modais
    createCompany: (onSuccess?: (data: any) => void) => void;
    editCompany: (id: number, onSuccess?: (data: any) => void) => void;
    deleteCompany: (id: number, onSuccess?: (data: any) => void) => void;
    state: {
        id: number | null;
        modalState: ModalState;
    };
}

export const CompanyActionsContext = createContext<CompanyActionsContextType>({
    createCompany: () => { },
    editCompany: () => { },
    deleteCompany: () => { },
    state: {
        id: null,
        modalState: 'none',
    }
});

// Hook para usar o contexto
export const useCompanyActions = () => {
    const context = useContext(CompanyActionsContext);
    if (context === undefined) {
        throw new Error('useCompanyActions must be used within a CompanyActionsProvider');
    }
    return context;
};
