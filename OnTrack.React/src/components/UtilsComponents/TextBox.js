import React, { useState } from 'react'
import { Field, Input } from "@fluentui/react-components";
import { useId } from "react";
import { useEffect } from 'react';

export default React.forwardRef(function TextBox({
    placeholder,
    defaultValue,
    disabled,
    readOnly,
    size,
    onChange,
    value,
    required,
    ...props
}, ref) {
    const inputId = useId("input");
    const [showErrorMessage, setShowErrorMessage] = useState(false);

    useEffect(() => setShowErrorMessage(!value), [value]);
    useEffect(() => setShowErrorMessage(false), []);

    return (<>
        <Field {...props}
            validationMessage={showErrorMessage ? props.validationMessage : null}
            required={required}>
            <Input ref={ref}
                type='text'
                disabled={disabled}
                defaultValue={defaultValue}
                placeholder={placeholder}
                readOnly={readOnly}
                size={size}
                onChange={onChange}
                value={value}
                id={inputId} />
        </Field >
    </>)
})