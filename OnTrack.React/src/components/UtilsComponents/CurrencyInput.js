import { Button, Field, Input } from "@fluentui/react-components";
import React, { useState } from "react";
import { ChevronUp20Regular, ChevronDown20Regular } from "@fluentui/react-icons";

export default React.forwardRef(function CurrencyInput(props, ref) {

    const removeFormatChars = (v) => v.replace(/\./g, '').replace(',', '');
    const getOnlyNumbers = (v) => parseInt(removeFormatChars(`${v}`).replace(/\D/g, ''));
    const validateValue = (v) => /^\d*\.?\d*,?\d*$/.test(removeFormatChars(v));
    const formatValue = (v) => {
        v = `${v}`;
        v = removeFormatChars(v).replace(/\D/g, '')

        const options = { minimumFractionDigits: 2 }
        return new Intl.NumberFormat('pt-BR', options).format(parseFloat(v) / 100);
    };
    const setValueAndPropagateEvent = (v) => {
        setValue(v);
        props.onChange?.(parseFloat(getOnlyNumbers(v)) / 100);
    }

    let defaultValue = parseFloat(props.value).toFixed(2);
    if (isNaN(defaultValue))
        defaultValue = 0;

    const [value, setValue] = useState(formatValue(defaultValue + ""));

    const decrement = (v) => setValueAndPropagateEvent(formatValue(Math.max(0, getOnlyNumbers(v) - 100)));
    const increment = (v) => setValueAndPropagateEvent(formatValue(getOnlyNumbers(v) + 100));


    const onChange = (event) => {
        event.preventDefault();
        event.stopPropagation();
        let input = event.target.value || '0';
        if (input.length > (props.maxLength ?? 10)) {
            input = value;
        }
        let output = formatValue(validateValue(input) ? input : value);
        setValueAndPropagateEvent(output);
    };

    return (<>

        <Field {...props}>
            <Input
                {...props}
                contentBefore='R$'
                value={value}
                onChange={onChange}
                contentAfter={props.showButtons && <div>
                    <Button appearance="transparent" size="small" icon={<ChevronDown20Regular />} onClick={(e) => { e.preventDefault(); decrement(value); }} />
                    <Button appearance="transparent" size="small" icon={<ChevronUp20Regular />} onClick={(e) => { e.preventDefault(); increment(value); }} />
                </div>}>
            </Input>
        </Field>
    </>
    );
});
