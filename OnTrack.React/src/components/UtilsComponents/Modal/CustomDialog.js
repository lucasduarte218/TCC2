import {
    Button,
    Dialog,
    DialogActions,
    DialogBody,
    DialogContent,
    DialogSurface,
    DialogTitle,
    DialogTrigger
} from "@fluentui/react-components";
import { useEffect } from "react";
import { useState } from "react";

export default function CustomDialog({
    isOpen,
    title,
    children,
    primaryButtonText,
    onPrimaryButtonClick,
    secundaryButtonText,
    onSecundaryButtonClick,
    closeButtonText,
    onOpenChange,
    ...props }) {

    const [_isOpen, setIsOpen] = useState(isOpen);

    const close = (callBack) => {
        callBack?.();
        setIsOpen(false);
    }

    useEffect(() => {
        setIsOpen(isOpen);
    }, [isOpen]);

    return (
        <Dialog
            {...props}
            open={_isOpen}
            onOpenChange={(_, data) => onOpenChange?.({ open: data.open })}>
            <DialogSurface>
                <DialogBody>
                    <DialogTitle>{title}</DialogTitle>
                    <DialogContent>
                        {children}
                    </DialogContent>
                    <DialogActions>
                        {closeButtonText &&
                            <DialogTrigger>
                                <Button appearance="subtle" onClick={e => close()}>{closeButtonText}</Button>
                            </DialogTrigger>
                        }
                        {secundaryButtonText && <Button onClick={e => close(onSecundaryButtonClick)} appearance="secundary">{secundaryButtonText}</Button>}
                        {primaryButtonText && <Button onClick={e => close(onPrimaryButtonClick)} appearance="primary">{primaryButtonText}</Button>}
                    </DialogActions>
                </DialogBody>
            </DialogSurface>
        </Dialog>
    )
}