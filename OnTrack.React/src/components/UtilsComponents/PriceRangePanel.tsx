import React, { useEffect, useState } from "react";
import { Input, Button, Caption1, Field } from "@fluentui/react-components";
import { Add12Filled, Delete16Regular } from "@fluentui/react-icons";
import { PriceRange } from "types";
import CurrencyInput from "./CurrencyInput";
import { CurrencyInput2 } from "./CurrencyInput2";

type Props = {
    prices?: PriceRange[]; // controlled
    defaultPrices?: PriceRange[]; // uncontrolled
    disabled?: boolean;
    onChanged?: (prices: PriceRange[]) => void;
};

export default function PriceRangePanel({
    prices,
    defaultPrices = [],
    disabled,
    onChanged,
}: Props) {
    const isControlled = prices !== undefined;
    const [internalPrices, setInternalPrices] = useState<PriceRange[]>(defaultPrices);
    const currentPrices = isControlled ? prices! : internalPrices;

    const triggerChange = (updated: PriceRange[]) => {
        if (!isControlled) setInternalPrices(updated);
        onChanged?.(updated);
    };

    const handleKmChange = (index: number, km: number) => {
        const updated = [...currentPrices];
        updated[index] = { ...updated[index], endInMeters: km * 1000 };
        triggerChange(updated);
    };

    const handlePriceChange = (index: number, price: number) => {
        const updated = [...currentPrices];
        updated[index] = { ...updated[index], price };
        triggerChange(updated);
    };

    const handleAdd = () => {
        // Get the last price range to determine the next endInMeters
        // If there are no existing ranges, start with 10 km
        // If there are existing ranges, increment the last one by 5 km
        if (currentPrices.length > 0) {
            const lastRange = currentPrices[currentPrices.length - 1];
            const nextEndInMeters = lastRange.endInMeters + 5000; // Increment by 5 km
            const newRange: PriceRange = {
                endInMeters: nextEndInMeters,
                price: lastRange.price + 10, // Use the last price as default
            };
            triggerChange([...currentPrices, newRange]);
            return;
        }

        // If no ranges exist, start with the first range at 10 km

        const newRange: PriceRange = {
            endInMeters: 10000,
            price: 10,
        };
        triggerChange([...currentPrices, newRange]);
    };

    const handleRemove = (index: number) => {
        const updated = [...currentPrices];
        updated.splice(index, 1);
        triggerChange(updated);
    };

    const sortPrices = () => {
        const sorted = [...currentPrices].sort((a, b) => a.endInMeters - b.endInMeters);
        triggerChange(sorted);
    };

    return (
        <div>
            <Field>
                <Button
                    onClick={handleAdd}
                    size="small"
                    icon={<Add12Filled />}
                    disabled={disabled}
                >
                    Adicionar faixa de preço
                </Button>
            </Field>

            <div
                style={{
                    display: "grid",
                    /* not stretch items */
                    gridAutoRows: "min-content",
                    marginTop: "4px",
                    border: "1px solid var(--colorNeutralStroke1)",
                    borderRadius: "4px",
                    padding: "8px",
                    height: "200px",
                    overflowY: "auto",
                    gap: "4px",
                }}>

                {currentPrices.map((p, i) => (
                    <div
                        key={i}
                        style={{
                            marginBottom: "4px",
                            display: "grid",
                            gap: "4px",
                            gridTemplateColumns: "1fr 1fr auto",
                        }}
                    >
                        <Field>
                            <Input
                                min={1}
                                max={1000}
                                type="number"
                                disabled={disabled}
                                contentBefore={`${i + 1}º `}
                                placeholder="km"
                                contentAfter="km"
                                aria-label="km"
                                value={(p.endInMeters / 1000).toFixed(0)}
                                onChange={(_, data) => {
                                    let value = Number(data.value);
                                    if (isNaN(value)) {
                                        value = 1;
                                    }
                                    value = Math.abs(value);
                                    value = Math.max(1, Math.min(1000, value));
                                    handleKmChange(i, value);
                                }}
                                onBlur={() => sortPrices()}
                            />
                        </Field>

                        <CurrencyInput2
                            value={p.price}
                            onChange={(value) => handlePriceChange(i, value)}
                            min={0}
                            max={10_000}
                        >

                        </CurrencyInput2>
                        <Button
                            appearance="subtle"
                            icon={<Delete16Regular />}
                            disabled={disabled}
                            onClick={() => handleRemove(i)}
                        />
                    </div>
                ))}

                {currentPrices.length === 0 && (
                    <div style={{
                        margin: "12px",
                        textAlign: "center",
                    }}>
                        <Caption1>Nenhuma faixa de preço</Caption1>
                    </div>
                )}
            </div>

        </div>
    );
}
