import { Input, Button, Caption1, Field } from "@fluentui/react-components";
import { useEffect, useState } from 'react';
import { useSelector, useDispatch } from 'react-redux';
import { addPriceRange, removePriceRange, updateKm, updatePrice, setPrices } from 'services/slices/PriceSlice';
import { Delete16Regular, Add12Filled } from "@fluentui/react-icons";

export default function PriceInterval({ prices: initialPrices, disabled, setPricesInForm }) {
    const dispatch = useDispatch();
    const prices = useSelector((state) => state.prices.prices);
    const [validationError, setValidationError] = useState('');

    useEffect(() => {
        if (initialPrices) {
            dispatch(setPrices(initialPrices));
        }
    }, [dispatch, initialPrices]);

    useEffect(() => {
        setPricesInForm(prices);
    }, [prices, setPricesInForm]);

    const validatePriceRanges = (updatedPrices) => {
        for (let i = 1; i < updatedPrices.length; i++) {
            if (updatedPrices[i].endInMeters <= updatedPrices[i - 1].endInMeters) {
                return false;
            }
        }
        return true;
    };

    const handleKmChange = (id, km) => {
        const updatedPrices = prices.map((p) =>
            p.id === id ? { ...p, endInMeters: km * 1000 } : p
        );

        if (validatePriceRanges(updatedPrices)) {
            setValidationError('');
            dispatch(updateKm({ id, km }));
        } else {
            setValidationError('As distâncias devem ser crescentes.');
        }
    };

    return (
        <div>
            <Field>
                <Button
                    onClick={() => dispatch(addPriceRange())}
                    size="small"
                    icon={<Add12Filled />}
                    disabled={disabled}>
                    Adicionar faixa de preço
                </Button>
            </Field>
            <div
                style={{
                    overflowY: 'auto',
                    marginTop: '4px',
                    overflowX: 'hidden',
                    maxHeight: '340px',
                }}>
                {prices.map((p, i) => (
                    <div
                        key={p.id}
                        style={{
                            marginBottom: '4px',
                            display: 'grid',
                            gap: '2px',
                            gridTemplateColumns: '1fr 1fr 30px',
                        }}>
                        <Input
                            min={0}
                            max={1000}
                            disabled={disabled}
                            contentBefore={`${i + 1}º `}
                            type="number"
                            placeholder="km"
                            aria-label="km"
                            contentAfter={'km'}
                            value={p.endInMeters / 1000}
                            onChange={(_, data) => handleKmChange(p.id, data.value)}
                            style={{
                                width: '100%',
                            }}
                        />
                        <Input
                            min={0}
                            disabled={disabled}
                            max={10000}
                            type="number"
                            contentBefore={'R$'}
                            placeholder="Preço"
                            aria-label="preço"
                            value={p.price}
                            onChange={(_, data) =>
                                dispatch(updatePrice({ id: p.id, price: data.value }))
                            }
                            style={{
                                width: '100%',
                            }}
                        />
                        <Button
                            onClick={() => dispatch(removePriceRange(p.id))}
                            disabled={disabled}
                            appearance="subtle"
                            icon={<Delete16Regular />}
                        />
                    </div>
                ))}
            </div>

            {validationError && (
                <div style={{ color: 'red', marginTop: '8px', textAlign: 'center' }}>
                    {validationError}
                </div>
            )}

            {prices.length === 0 && (
                <div
                    style={{
                        marginLeft: 'auto',
                        marginRight: 'auto',
                        width: '90%',
                        margin: '12px',
                        textAlign: 'center',
                    }}>
                    <Caption1>Nenhuma faixa de preço</Caption1>
                </div>
            )}
        </div>
    );
}
