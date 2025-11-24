import * as React from "react";
import {
    useId,
    Link,
    Toaster,
    useToastController,
    Toast,
    ToastTitle,
    ToastBody,
    ToastFooter,
    ToastIntent,
    ToastTrigger,
    Button,
    ToastPosition,
    ToastPoliteness,
} from "@fluentui/react-components";
import { Dismiss16Regular } from "@fluentui/react-icons";

// Define os tipos para a ação do toast
export interface ToastAction {
    displayName: string;
    onClick: () => void;
}

// Define os tipos para as propriedades do toast
export interface ToastOptions {
    toastId?: string;
    title: string;
    subtitle?: string;
    content?: any;
    intent?: ToastIntent;
    timeout?: number;
    actions?: ToastAction[];
    closeable?: boolean;
}

// Cria o contexto do toast
interface ToastContextType {
    showToast: (options: ToastOptions) => string;
    updateToast: (options: ToastOptions) => void;
}

const ToastContext = React.createContext<ToastContextType | undefined>(undefined);

// Provider para o contexto de toast
export const ToastProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const toasterId = useId("app-toaster");
    const { dispatchToast, updateToast: updateToastHandler } = useToastController(toasterId);

    const createToastOptions = (toastId: string, intent: ToastIntent, timeout: number) => {
        return {
            toastId,
            intent,
            position: 'bottom-end' as ToastPosition,
            politeness: 'assertive' as ToastPoliteness,
            timeout,
            pauseOnWindowBlur: true,
            pauseOnHover: true,
        };
    };

    const ToastContent = React.useCallback(
        (options: ToastOptions) => (
            <Toast>
                <ToastTitle
                    action={
                        options.closeable ? (
                            <ToastTrigger>
                                <Button
                                    size="small"
                                    appearance="subtle"
                                    icon={<Dismiss16Regular />}
                                />
                            </ToastTrigger>
                        ) : undefined
                    }
                >
                    {options.title}
                </ToastTitle>
                <ToastBody subtitle={options.subtitle}>{options.content}</ToastBody>
                {options.actions && options.actions.length > 0 && (
                    <ToastFooter>
                        {options.actions.map((action, index) => (
                            <Link key={index} onClick={action.onClick}>
                                {action.displayName}
                            </Link>
                        ))}
                    </ToastFooter>
                )}
            </Toast>
        ),
        []
    );

    const showToast = React.useCallback(
        (options: ToastOptions) => {
            const {
                title,
                subtitle,
                content,
                intent = "info",
                timeout = 5000,
                actions = [],
                closeable = false,
                toastId: id } = options;

            let toastId = id;

            if (!toastId)
                toastId = Math.random().toString(36).slice(2, 11);

            dispatchToast(
                <ToastContent
                    title={title}
                    subtitle={subtitle}
                    content={content}
                    intent={intent}
                    timeout={timeout}
                    actions={actions}
                    closeable={closeable}
                />,
                {
                    ...createToastOptions(toastId, intent, timeout),
                    onStatusChange(event, data) {

                    },
                }
            );
            return toastId;
        },
        [dispatchToast, ToastContent]
    );


    const updateToast = React.useCallback(
        (options: ToastOptions) => {
            const {
                title,
                subtitle,
                content,
                intent = "info",
                timeout = 5000,
                actions = [],
                closeable = false,
                toastId: id } = options;

            let toastId = id;

            if (!toastId)
                return;

            updateToastHandler(
                {
                    content: <ToastContent
                        title={title}
                        subtitle={subtitle}
                        content={content}
                        intent={intent}
                        timeout={timeout}
                        actions={actions}
                        closeable={closeable}
                    />,
                    ...createToastOptions(toastId, intent, timeout),
                    onStatusChange(event, data) {

                    },
                });
        },
        [updateToastHandler]
    );


    return (
        <ToastContext.Provider value={{ showToast, updateToast }}>
            <Toaster toasterId={toasterId} />
            {children}
        </ToastContext.Provider>
    );
};

export const useToast = (): ToastContextType => {
    const context = React.useContext(ToastContext);
    if (context === undefined) {
        throw new Error('useToast deve ser usado dentro de um ToastProvider');
    }
    return context;
};