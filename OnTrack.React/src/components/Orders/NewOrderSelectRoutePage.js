import { useEffect, useRef, useState } from "react";

import {
    Body1,
    Button,
    Caption1,
    Card,
    CardFooter,
    CardHeader,
    CardPreview,
    Combobox,
    Divider,
    Field,
    Input,
    Link,
    Option,
    OptionGroup,
    Popover,
    PopoverSurface,
    PopoverTrigger,
    Spinner,
    Subtitle1,
    Subtitle2,
    Text,
    Title3,
} from "@fluentui/react-components";
import {
    VehicleMotorcycle48Filled,
    Warning32Filled,
    Flag20Filled,
    Location20Filled,
    Info16Regular,
    ArrowRight16Regular,
    Edit12Filled,
    Location16Filled,
    Flag16Filled,
} from "@fluentui/react-icons";

import {
    ErrorState,
    BackButton,
    CustomDialog,
    AddressForm,
} from 'components/export'

import utils from "utils/Utils";
import api from "services/api";
import MapComponent from "components/Maps/MapComponent";
import usePageTitle from "services/hooks/UsePageTitle";
import { useNavigate } from "react-router-dom";
import { useNewOrder } from "components/Context/NewOrderContext";
import { Controller, useForm } from "react-hook-form";
import "styles/MapPage.css";

export default function NewOrderSelectRoutePage() {

    const isMapDisabled = true;

    usePageTitle("Nova pedido - Selecionar trajeto");

    const navigate = useNavigate();
    const { newOrderData, setNewOrderData } = useNewOrder();
    const { control, setValue, getValues } = useForm({
        defaultValues: newOrderData.route
    });

    const [companies, setCompanies] = useState(null);
    const [selectedCompany, setSelectedCompany] = useState(newOrderData.order?.company);
    const [selectedContract, setSelectedContract] = useState(newOrderData.order?.contract);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [contractError, setContractError] = useState({
        type: 'none',
        message: ''
    })

    const [originSearchText, setOriginSearchText] = useState("");
    const [destinationSearchText, setDestinationSearchText] = useState("");
    const originRef = useRef(newOrderData.route?.origin);
    const destinationRef = useRef(newOrderData.route?.destination);
    const [origin, setOrigin] = useState(newOrderData.route?.origin ?? {});
    const [destination, setDestination] = useState(newOrderData.route?.destination ?? {});
    const debounceTimeoutRef = useRef(null);

    const [route, setRoute] = useState(newOrderData.route);
    const [routeCost, setRouteCost] = useState(newOrderData.route?.cost ?? null);
    const [routeError, setRouteError] = useState(null);

    const [addressToEdit, setAddressToEdit] = useState(null);

    const onOriginChanged = (e) => {
        originRef.current = { ...e, includeAddress: true };
        handleRouteChange(originRef.current, null);
    }

    const onDestinationChanged = (e) => {
        destinationRef.current = { ...e, includeAddress: true };
        handleRouteChange(null, destinationRef.current);
    };

    const handleRouteChange = (updatedOrigin, updatedDestination) => {
        if (debounceTimeoutRef.current) {
            clearTimeout(debounceTimeoutRef.current);
        }

        debounceTimeoutRef.current = setTimeout(() => {
            calculateRoute({
                origin: updatedOrigin || originRef.current,
                destination: updatedDestination || destinationRef.current,
            });
        }, 250);
    };

    const calculateRoute = async ({ origin, destination }) => {
        try {
            function isValidLocation(location) {
                return (location?.latitude && location?.longitude) || location?.address;
            }
            if (!isValidLocation(origin) || !isValidLocation(destination)) {
                return;
            }
            setLoading(true);
            setRouteError(null);
            setRoute(null);
            const data = {
                origin,
                destination,
            }
            const response = await api.post('/maps/route', data);
            setRoute(response.data.data);
            originRef.current = {
                ...originRef.current,
                ...response.data.data.origin,
            };
            destinationRef.current = {
                ...destinationRef.current,
                ...response.data.data.destination,
            };

            setOrigin(originRef.current);
            setDestination(destinationRef.current);
            setValue('origin', originRef.current);
            setValue('destination', destinationRef.current);

        } catch (err) {
            setRouteError(err);
            setRoute(null);
        }
        finally {
            setLoading(false);
        }
    }

    const fetchCompanies = async () => {
        setError(null);
        setLoading(true);
        try {
            const response = await api.get('/companies?sortBy=name&limit=10000');
            setCompanies(response.data.data);
            if (response.data.data.length === 1) {
                setSelectedCompany(response.data.data[0]);
            }
        } catch (err) {
            setError(err);
        } finally {
            setLoading(false);
        }
    }

    const fetchContract = async (companyId) => {
        setError(null);
        setSelectedContract(null);
        setContractError({
            message: '',
            type: ''
        });
        setLoading(true);
        try {
            const response = await api.get(`/contracts/GetActiveContract/${companyId}`);
            setSelectedContract(response.data.data);
        } catch (err) {
            if (err.response && err.response.status === 404) {
                setContractError({
                    message: 'Esta empresa não tem contrato ativo',
                    type: 'error'
                })
            }
            else {
                setError(err);
            }
        }
        finally {
            setLoading(false);
        }
    };

    const calculateRoutePrice = (distanceInMeters, prices) => {
        if (distanceInMeters && prices) {
            for (let i = 0; i < prices.length; i++) {
                if (distanceInMeters <= prices[i].endInMeters) {
                    return prices[i].price;
                }
            }
        }
        return null;
    }

    const acceptRoute = () => {
        setNewOrderData(prev => ({
            ...prev,
            order: {
                ...prev.order,
                companyId: selectedCompany.companyId,
                company: selectedCompany,
                contractId: selectedContract.contractId,
                contract: selectedContract,
            },
            route: {
                ...route,
                cost: routeCost,
                origin: originRef.current,
                destination: destinationRef.current
            },
        }))
        navigate('/orders/new/details');
    }

    useEffect(() => {
        if (selectedCompany) {
            fetchContract(selectedCompany.companyId);
        }
        else {
            setSelectedContract(null);
        }
    }, [selectedCompany]);

    useEffect(() => {
        if (selectedContract?.prices?.length === 0) {
            setContractError({
                message: 'Este contrato não tem faixa de preços definida',
                type: 'warning'
            })
        }
    }, [selectedContract])

    useEffect(() => {
        setRouteCost(calculateRoutePrice(route?.distanceInMeters, selectedContract?.prices))
    }, [selectedContract, route]);

    useEffect(() => {
        fetchCompanies();
    }, []);

    return (<div className='map-page-root'>
        <CustomDialog
            isOpen={addressToEdit}
            onOpenChange={() => setAddressToEdit(null)}
            primaryButtonText={'Salvar'}
            onPrimaryButtonClick={() => {
                const o = getValues('origin');
                const d = getValues('destination');
                setOrigin(o);
                originRef.current = o;
                setDestination(d);
                destinationRef.current = d;
                setAddressToEdit(null);
            }}
            title={addressToEdit === 'origin' ? 'Editar manualmente endereço de origem' : (addressToEdit ? 'Editar manualmente endereço de destino' : '')}
            closeButtonText={'Cancelar'}
        >
            <Controller
                name={addressToEdit ?? ''}
                control={control}
                render={({ field }) =>
                    <AddressForm {...field} />}>
            </Controller>
        </CustomDialog>
        <div className='map-page-popup-root'>
            <Card
                style={{
                    padding: '6px',
                    position: 'sticky',
                    top: 0,
                    zIndex: 2,
                }}>
                <CardHeader
                    image={<BackButton appearance={'subtle'} />}
                    header={<Subtitle1>Novo pedido</Subtitle1>}
                />
            </Card>

            {error ? (<Card>
                <ErrorState error={error} />
                <Field>
                    <Button onClick={() => fetchCompanies()}>Tentar novamente</Button>
                </Field>
            </Card>)
                : (
                    <div>
                        <Card>
                            <CardHeader
                                image={loading ? <Spinner size="extra-tiny" /> : null}
                                header={<Subtitle2>Definir trajeto</Subtitle2>}
                            />

                            {companies &&
                                <Field
                                    label='Empresa'
                                    validationMessage={contractError.message}
                                    validationState={contractError.type}
                                >
                                    <Combobox
                                        selectedOptions={[selectedCompany?.companyId ?? -1]}
                                        value={selectedCompany?.name ?? ''}
                                        onOptionSelect={(_, data) => {
                                            const selected = companies.find(c => c.companyId === data.optionValue)
                                            setSelectedCompany(selected);
                                        }}
                                        placeholder="Selecione a empresa"
                                        disabled={companies.length === 1}
                                    >
                                        <OptionGroup label={'Empresas disponíveis'}>
                                            {companies && companies.map(c => (
                                                <Option
                                                    key={c.companyId}
                                                    value={c.companyId}
                                                    text={c.name}>
                                                    <Subtitle1>{c.companyId}</Subtitle1>
                                                    <div style={{ display: 'grid', marginLeft: '2px' }}>
                                                        {c.name}
                                                        <Caption1><span style={{ opacity: '0.6' }}>{utils.formatCnpj(c.cnpj)}</span></Caption1>
                                                    </div>
                                                </Option>
                                            ))}
                                        </OptionGroup>
                                    </Combobox>
                                </Field>}

                            <Divider>Origem e destino</Divider>

                            <form
                                style={{
                                    display: 'grid',
                                    gap: '6px'
                                }}
                                onSubmit={(e) => {
                                    e.preventDefault();
                                    calculateRoute({
                                        caller: "OnSubmit",
                                        origin: {
                                            address: originSearchText
                                        },
                                        destination: {
                                            address: destinationSearchText
                                        }
                                    })
                                }}
                            >

                                <Field required>
                                    <Input
                                        disabled={!selectedContract || loading}
                                        contentBefore={<Location20Filled color="var(--vai-vuado-color)" />}
                                        type="text"
                                        value={originSearchText}
                                        onChange={(_, data) => setOriginSearchText(data.value)}
                                        placeholder="Buscar o endereço de origem" />
                                </Field>

                                <Field required>
                                    <Input
                                        disabled={!selectedContract || loading}
                                        contentBefore={<Flag20Filled color="#34C759" />}
                                        type="text"
                                        value={destinationSearchText}
                                        onChange={(_, data) => setDestinationSearchText(data.value)}
                                        placeholder="Buscar o endereço de destino" />
                                </Field>


                                <div
                                    style={{
                                        display: 'flex',
                                        justifyContent: 'space-between'
                                    }}>
                                    <Popover appearance="inverted"
                                        withArrow
                                        positioning={'after-bottom'}>
                                        <PopoverTrigger disableButtonEnhancement>
                                            <Button
                                                disabled={!selectedContract || loading}
                                                appearance="subtle"
                                                size="small"
                                                icon={<Info16Regular />} >
                                                Preços
                                            </Button>
                                        </PopoverTrigger>

                                        <PopoverSurface tabIndex={-1}>
                                            {selectedContract?.prices?.length === 0
                                                ? (<div
                                                    style={{
                                                        maxWidth: '200px'
                                                    }}>
                                                    <ErrorState
                                                        message={' '}
                                                        errorCode={'empty'}
                                                        subtitle={'Nenhuma faixa de preço definida neste contrato'} />
                                                </div>)
                                                : (<table style={{ width: '100%', borderCollapse: 'collapse' }}>
                                                    <thead>
                                                        <tr>
                                                            <th style={{ borderBottom: '2px solid var(--colorNeutralForegroundDisabled)', padding: '2px 8px', textAlign: 'left' }}>
                                                                Distância
                                                            </th>
                                                            <th style={{ borderBottom: '2px solid var(--colorNeutralForegroundDisabled)', padding: '2px 8px', textAlign: 'center' }}>
                                                                Preço
                                                            </th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        {selectedContract?.prices?.map((x, i) => (
                                                            <tr key={i} style={{ borderBottom: '1px solid var(--colorNeutralForegroundInvertedDisabled)' }}>
                                                                <td style={{ padding: '2px 8px', textAlign: 'left' }}>
                                                                    <Caption1>{(x.endInMeters / 1000).toFixed(1)} km</Caption1>
                                                                </td>
                                                                <td style={{ padding: '2px 8px', textAlign: 'right' }}>
                                                                    <Caption1> R$ {x.price.toFixed(2)}</Caption1>
                                                                </td>
                                                            </tr>
                                                        ))}
                                                    </tbody>
                                                </table>)}
                                        </PopoverSurface>
                                    </Popover>

                                    <Link
                                        iconPosition="after"
                                        disabled={!selectedContract || loading || selectedContract.prices.length === 0}
                                        type="submit"
                                    >Calcular trajeto</Link>
                                </div>
                            </form>

                            {routeError && <ErrorState error={routeError} />}
                        </Card>
                    </div>)}

            {route && <Card>

                {!loading && routeCost === null && <CardPreview
                    style={{
                        background: 'var(--colorPaletteRedBackground3)',
                        padding: '12px 12px 4px 12px'
                    }}>
                    <div
                        style={{
                            color: 'white',
                            display: 'flex',
                            alignItems: 'center',
                            gap: '6px'
                        }}>
                        <Warning32Filled />
                        <Body1
                        >
                            {selectedContract === null ? "Nenhum contrato selecionado" : "Distância acima dos limites definido no contrato"}
                        </Body1>
                    </div>
                </CardPreview>}

                <CardHeader
                    header={<Subtitle2>Detalhes do trajeto</Subtitle2>}
                />

                <div
                    style={{
                        display: 'grid',
                        gridTemplateColumns: 'auto 1fr auto',
                        gap: '8px',
                        alignItems: 'center',
                        justifyContent: 'space-between'
                    }}
                >
                    <VehicleMotorcycle48Filled color="var(--vai-vuado-color)" />

                    <div>
                        <Caption1><span style={{ opacity: '0.7' }}>Distância: </span>{(route.distanceInMeters / 1000).toFixed(2)} km</Caption1>
                        <br />
                        <Caption1><span style={{ opacity: '0.7' }}>Duração: </span> {route.duration}</Caption1>
                    </div>
                    <Title3>{routeCost === null ? 'N/D' : `R$ ${routeCost.toFixed(2)}`}</Title3>
                </div>

                <Divider />

                <div
                    style={{
                        display: 'grid',
                        gridTemplateColumns: 'auto 1fr auto',
                        alignItems: 'center',
                        gap: '2px'
                    }}>
                    <Location16Filled color="var(--vai-vuado-color)" />
                    <Text size={200} wrap>
                        {utils.formatAddress(origin, ' • ')}
                    </Text>
                    <Button onClick={() => setAddressToEdit('origin')} size="small" appearance="subtle" icon={<Edit12Filled />} />
                </div>

                <div
                    style={{
                        display: 'grid',
                        gridTemplateColumns: 'auto 1fr auto',
                        alignItems: 'center',
                        gap: '2px'
                    }}>
                    <Flag16Filled color="#34C759" />
                    <Text size={200} wrap>
                        {utils.formatAddress(destination, ' • ')}
                    </Text>
                    <Button onClick={() => setAddressToEdit('destination')} size="small" appearance="subtle" icon={<Edit12Filled />} />
                </div>

                <Divider />

                <CardFooter
                    action={<Button
                        appearance="primary"
                        shape="circular"
                        iconPosition="after"
                        icon={<ArrowRight16Regular />}
                        disabled={routeCost === null}
                        onClick={acceptRoute}
                    >Continuar</Button>}>
                </CardFooter>
            </Card>}
        </div>
        {
            isMapDisabled
                ? <div style={{
                    background: 'linear-gradient(90deg, #d62b97, #3a0ca5)',
                    opacity: '0.6',
                    height: '100%',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    boxShadow: '0 0 10px rgba(0, 0, 0, 0.5)',
                }}>
                    <h1 style={{
                        margin: 0,
                        color: '#fff',
                        textShadow: '2px 2px 4px rgba(0, 0, 0, 0.7)',
                    }}>Map disabled</h1>
                </div>
                : <MapComponent
                    readonly={selectedContract === null}
                    onOriginChanged={onOriginChanged}
                    onDestinationChanged={onDestinationChanged}
                    height='100%'
                    margin={{
                        left: 320
                    }}
                    darkMode={utils.isDarkMode()}
                    encodedPolyline={route?.encodedPolyline}
                />
        }
    </div >
    )
}