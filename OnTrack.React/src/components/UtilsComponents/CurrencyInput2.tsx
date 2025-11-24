import * as React from 'react';
import { Button, Input, InputProps } from '@fluentui/react-components';
import { ChevronUp20Regular, ChevronDown20Regular } from '@fluentui/react-icons';

interface CurrencyInput2Props extends Omit<InputProps, 'value' | 'onChange' | 'defaultValue'> {
    value?: number;
    defaultValue?: number;
    showButtons?: boolean;
    onChange?: (value: number) => void;
}

export const CurrencyInput2: React.FC<CurrencyInput2Props> = ({
    value,
    defaultValue = 0,
    onChange,
    showButtons = true,
    ...rest
}) => {

    const [formattedValue, setFormattedValue] = React.useState<string>('');
    const [numberValue, setNumberValue] = React.useState<number>(value ?? defaultValue ?? rest.min ?? 0);

    const isNumberValid = (num: number | undefined): boolean => {
        return num !== undefined && !isNaN(num) && isFinite(num);
    }

    const numberToFormatted = (num: number): string => {
        if (!isNumberValid(num)) return '';
        const integerPart = Math.floor(num).toString().replace(/\B(?=(\d{3})+(?!\d))/g, '.');
        const decimalPart = (num % 1).toFixed(2).substring(2);
        return `${integerPart},${decimalPart}`;
    }

    const formattedToNumber = (formatted: string): number => {
        const rawValue = formatted.toString().replace(/\D/g, '');
        return Number(rawValue) / 100;
    }

    const handleChange = (formattedValue: string) => {
        const rawValue = formattedValue.replace(/\D/g, '');
        const padded = rawValue.padStart(3, '0');
        const integer = padded.slice(0, -2);
        const decimal = padded.slice(-2);
        const options = { minimumFractionDigits: 0 }
        const formatted = `${new Intl.NumberFormat('pt-BR', options).format(parseInt(integer, 10))},${decimal}`;

        setFormattedValue(formatted);
        onChange?.(formattedToNumber(formatted));
        setNumberValue(formattedToNumber(formatted));
    }

    const decrement = (v: number) => handleChange(numberToFormatted(numberValue - 1))
    const increment = (v: number) => handleChange(numberToFormatted(numberValue + 1))

    React.useEffect(() => {
        if (rest.min && value && value < Number(rest.min)) {
            setNumberValue(Number(rest.min));
            setFormattedValue(numberToFormatted(Number(rest.min)));
        }
        else if (rest.max && value && value > Number(rest.max)) {
            setNumberValue(Number(rest.max));
            setFormattedValue(numberToFormatted(Number(rest.max)));
        }
    }, [value, setNumberValue, setFormattedValue, rest.min, rest.max]);

    React.useEffect(() => {
        const formatted = numberToFormatted(value ?? defaultValue ?? rest.min ?? 0);
        handleChange(formatted);
    }, []);

    return (
        <Input
            {...rest}
            contentBefore={'R$'}
            value={formattedValue}
            autoComplete='off'
            type='text'
            contentAfter={showButtons ? <div
                style={{
                    display: 'flex',
                    flexDirection: 'row',
                    alignItems: 'center',
                    justifyContent: 'center',
                    gap: '4px',
                }}>
                <Button
                    appearance="subtle"
                    size="small"
                    disabled={numberValue <= (Number(rest.min) ?? 0)}
                    icon={<ChevronDown20Regular />}
                    onClick={(e) => { e.preventDefault(); decrement(numberValue); }} />
                <Button
                    appearance="subtle"
                    size="small"
                    disabled={numberValue >= (Number(rest.max) ?? 1000000)}
                    icon={<ChevronUp20Regular />}
                    onClick={(e) => { e.preventDefault(); increment(numberValue); }} />
            </div> : null}
            onChange={(_, data) => handleChange(data.value)}
        />
    );
};
