import React, { ReactNode, useState, useEffect, useRef, useCallback } from 'react';
import { MapProvider, MapCoordinates, useMapContext, Marker, MapOffset } from 'components/Maps/MapContext';
import Map from 'components/Maps/Map';
import {
    Button,
    Field,
    Input,
    Slider,
    Card,
    CardHeader,
    Subtitle1,
    Title3,
    makeStyles,
    Caption1,
    Subtitle2,
    Divider,
    Accordion,
    AccordionItem,
    AccordionHeader,
    AccordionPanel,
    CardPreview,
    CardFooter,
    ToggleButton,
    Select,
    Combobox,
    Option,
    tokens,
    Checkbox,
    Label,
    Table,
    TableBody,
    TableCell,
    TableHeader,
    TableHeaderCell,
    TableRow,
    Text,
    Textarea
} from '@fluentui/react-components';
import 'styles/MapPage.css';

import {
    AppsList20Filled,
    Delete16Regular,
    Dismiss16Regular,
    Info16Regular,
    Eye16Regular
} from '@fluentui/react-icons';
import utils from 'utils/Utils';

// Contexto para compartilhar o estado de visualização das linhas de centro entre componentes
interface CenterLinesContextType {
    showCenterLines: boolean;
    setShowCenterLines: React.Dispatch<React.SetStateAction<boolean>>;
}

const CenterLinesContext = React.createContext<CenterLinesContextType | undefined>(undefined);

const CenterLinesProvider: React.FC<{ children: ReactNode }> = ({ children }) => {
    const [showCenterLines, setShowCenterLines] = useState(false);

    return (
        <CenterLinesContext.Provider value={{ showCenterLines, setShowCenterLines }}>
            {children}
        </CenterLinesContext.Provider>
    );
};

const useCenterLines = () => {
    const context = React.useContext(CenterLinesContext);
    if (!context) {
        throw new Error('useCenterLines must be used within a CenterLinesProvider');
    }
    return context;
};

// Definindo estilos para os componentes
const useStyles = makeStyles({
    debugPanel: {
        padding: '8px',
        maxHeight: 'calc(100vh - var(--app-header-height) - 24px)',
        overflowY: 'auto',
        display: 'flex',
        flexDirection: 'column',
        gap: '4px',
        backgroundColor: 'rgba(var(--colorNeutralBackground1RGB), 0.8)',
        backdropFilter: 'blur(25px)',
        boxSizing: 'border-box',
        boxShadow: '0 0px 00px rgba(0, 0, 0, 0.1)',
        borderRadius: '8px',
        border: '1px solid var(--colorBrandForegroundInvertedHover)',
    },
    // Estilos removidos, agora usamos estilos inline no componente CenterLines
    glassCard: {
        backgroundColor: 'rgba(var(--colorNeutralBackground1RGB), 0.7)',
        backdropFilter: 'blur(10px)',
        boxShadow: '0 4px 12px rgba(0, 0, 0, 0.15)',
    },
    centroIndicator: {
        display: 'inline-block',
        width: '12px',
        height: '12px',
        borderRadius: '50%',
        marginRight: '8px',
    },
    locationsButtons: {
        display: 'flex',
        flexDirection: 'row',
        gap: '6px',
        alignItems: 'stretch',
        overflow: 'auto',
        padding: '8px',
        boxSizing: 'border-box',
    }
});

// Componente de debug que acessa o contexto do mapa
// Componente para gerenciar marcadores
const MarkersPanel: React.FC<{ locations: { name: string; center: MapCoordinates }[] }> = ({ locations }) => {
    const {
        markers,
        addMarker,
        removeMarker,
        updateMarker,
        setActiveInfoWindow,
        activeInfoWindowId,
        panTo
    } = useMapContext();

    const [selectedLocation, setSelectedLocation] = useState<string>('');
    const [markerTitle, setMarkerTitle] = useState<string>('');
    const [markerDraggable, setMarkerDraggable] = useState<boolean>(false);
    const [markerLabel, setMarkerLabel] = useState<string>('');
    const [selectedIcon, setSelectedIcon] = useState<string>('');

    // Adiciona um novo marcador
    // Lista de ícones disponíveis
    const availableIcons = [
        { name: 'Default', path: '' },
        { name: 'Home', path: '/assets/map-icons/home.png' },
        { name: 'Circle', path: '/assets/map-icons/circle.png' },
        { name: 'Origin', path: '/assets/map-icons/origin_icon.png' },
        { name: 'Destination', path: '/assets/map-icons/destination.png' },
        { name: 'Destination 2', path: '/assets/map-icons/destination_icon.png' },
        { name: 'Google Maps Icon', path: '/assets/map-icons/google-maps-icon.png' },
        { name: 'map marker canceled', path: '/assets/map-icons/map-marker-canceled.png' },
        { name: 'map marker created', path: '/assets/map-icons/map-marker-created.png' },
        { name: 'map marker delivered', path: '/assets/map-icons/map-marker-delivered.png' },
        { name: 'map marker delivery failed', path: '/assets/map-icons/map-marker-deliveryfail.png' },
        { name: 'map marker intransit', path: '/assets/map-icons/map-marker-intransit.png' },
        { name: 'map marker orange-64', path: '/assets/map-icons/map-marker-orange-64.png' },
        { name: 'motorcycle', path: '/assets/map-icons/moto_icon.png' },
        { name: 'rectangle', path: '/assets/map-icons/rectangle.png' },
        { name: 'square', path: '/assets/map-icons/square.png' },
        { name: 'triangle', path: '/assets/map-icons/triangle.png' },
    ];

    const handleAddMarker = () => {
        if (!selectedLocation) return;

        const location = locations.find(loc => loc.name === selectedLocation);
        if (!location) return;

        const newMarker: Marker = {
            id: `marker-${Date.now()}`,
            position: location.center,
            title: markerTitle || selectedLocation,
            draggable: markerDraggable,
            label: markerLabel || undefined,
            icon: selectedIcon || undefined,
            infoContent: <Card>
                <CardHeader
                    header={markerTitle || selectedLocation}
                    action={<Button
                        icon={<Delete16Regular />}
                        appearance='subtle'
                        onClick={() => setActiveInfoWindow(null)}
                    />}
                />
                <Subtitle2>{markerTitle || selectedLocation}</Subtitle2>
                <p>Latitude: {location.center.lat.toFixed(6)}</p>
                <p>Longitude: {location.center.lng.toFixed(6)}</p>
                {markerLabel && <p>Rótulo: {markerLabel}</p>}
            </Card>
        };

        addMarker(newMarker);
        setMarkerTitle('');
        setMarkerLabel('');
    };

    // Remove um marcador
    const handleRemoveMarker = (id: string) => {
        removeMarker(id);
    };

    // Abre ou fecha a janela de informações de um marcador
    const handleToggleInfoWindow = (id: string) => {
        setActiveInfoWindow(activeInfoWindowId === id ? null : id);

        // Se estiver abrindo a info, vamos mover o mapa para esse marcador
        if (activeInfoWindowId !== id) {
            const marker = markers.find(m => m.id === id);
            if (marker) {
                // Mover o mapa para o marcador
                panTo(marker.position);
            }
        }
    };

    return (
        <div>
            <CardHeader header={<Subtitle2>Adicionar marcador</Subtitle2>}
            />
            <div>
                <Field label="Localização:" required>
                    <Combobox
                        value={selectedLocation}
                        defaultSelectedOptions={[locations[0].name]}
                        defaultValue={locations[0].name}
                        placeholder='Selecione uma localização'
                        onOptionSelect={(e, data) => setSelectedLocation(data.optionValue ?? '')}
                    >
                        {locations.map(loc => (
                            <Option key={loc.name} value={loc.name} text={loc.name}>
                                <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                                    {loc.name}
                                </div>
                            </Option>
                        ))}
                    </Combobox>
                </Field>

                <Field label="Título:">
                    <Input
                        placeholder="Título do marcador (opcional)"
                        value={markerTitle}
                        onChange={(e) => setMarkerTitle(e.target.value)}
                    />
                </Field>

                <Field label="Rótulo:">
                    <Input
                        placeholder="Rótulo do marcador (opcional)"
                        value={markerLabel}
                        onChange={(e) => setMarkerLabel(e.target.value)}
                    />
                </Field>

                <Field label="Ícone:"
                    validationMessage={'Ícone selecionado'}
                    validationState='none'
                    validationMessageIcon={selectedIcon && <img src={selectedIcon} alt="Info" style={{ width: '16px', height: '16px' }} />}
                >
                    <Combobox
                        value={selectedIcon}
                        onOptionSelect={(e, data) => setSelectedIcon(data.optionValue ?? '')}
                    >
                        {availableIcons.map(icon => (
                            <Option key={icon.name}
                                value={icon.path}
                                text={icon.name}
                            >
                                <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                                    {icon.path && <img src={icon.path} alt={icon.name} style={{ width: '24px', height: '24px' }} />}
                                    <span>{icon.name}</span>
                                </div>
                            </Option>
                        ))}
                    </Combobox>
                </Field>

                <Field label="Opções:">
                    <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                        <input
                            type="checkbox"
                            id="marker-draggable"
                            checked={markerDraggable}
                            onChange={(e) => setMarkerDraggable(e.target.checked)}
                        />
                        <label htmlFor="marker-draggable">Marcador arrastável</label>
                    </div>
                </Field>

                <Button onClick={handleAddMarker}>Adicionar marcador</Button>
            </div>

            {
                markers.length > 0 && (
                    <div>
                        <CardHeader header={<Subtitle2>Marcadores ({markers.length})</Subtitle2>} />

                        {markers.map(marker => (
                            <Card
                                key={marker.id}
                                appearance='outline'>

                                <CardHeader
                                    image={<ToggleButton
                                        appearance={activeInfoWindowId === marker.id ? 'primary' : 'secondary'}
                                        checked={activeInfoWindowId === marker.id}
                                        icon={<Info16Regular />}
                                        onClick={() => handleToggleInfoWindow(marker.id)}
                                    />}
                                    action={<Button
                                        icon={<Delete16Regular />}
                                        onClick={() => handleRemoveMarker(marker.id)}
                                    />}
                                />

                                {/* Create a table to show all info */}
                                <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                                    <tbody>
                                        <tr>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>ID:</td>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>{marker.id}</td>
                                        </tr>
                                        <tr>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>Título:</td>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>{marker.title || 'N/A'}</td>
                                        </tr>
                                        <tr>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>Rótulo:</td>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>{marker.label || 'N/A'}</td>
                                        </tr>
                                        <tr>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>Posição:</td>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>
                                                Lat: {marker.position.lat.toFixed(6)}, Lng: {marker.position.lng.toFixed(6)}
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>Arrastável:</td>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>{marker.draggable ? 'Sim' : 'Não'}</td>
                                        </tr>
                                        <tr>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>Ícone:</td>
                                            <td style={{ padding: '8px', border: '1px solid #ccc' }}>
                                                {marker.icon ? <img
                                                    src={marker.icon}
                                                    style={{ width: '24px', height: '24px' }}
                                                    alt={marker.title || 'Marcador'} /> : 'N/A'}
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </Card>
                        ))}
                    </div>
                )
            }
        </div >
    );
};

// Componente para controle e visualização dos centros real e com offset
const CenterOffsetPanel: React.FC = () => {
    const {
        center,
        defaultOffset,
        setCenter,
        setDefaultOffset
    } = useMapContext();

    const { showCenterLines, setShowCenterLines } = useCenterLines();
    const styles = useStyles();

    const [offsetX, setOffsetX] = useState(defaultOffset.x);
    const [offsetY, setOffsetY] = useState(defaultOffset.y);

    // Marcadores para visualizar os centros
    const [realCenterMarker, setRealCenterMarker] = useState<Marker>({
        id: 'real-center-marker',
        position: center,
        title: 'Centro Real do Mapa',
        icon: '/assets/map-icons/square.png',
        label: 'R',
        zIndex: 1000
    });

    const [offsetCenterMarker, setOffsetCenterMarker] = useState<Marker>({
        id: 'offset-center-marker',
        position: center, // Será calculado com offset
        title: 'Centro com Offset',
        icon: '/assets/map-icons/rectangle.png',
        label: 'O',
        zIndex: 1001
    });

    // Adiciona os marcadores para os centros
    const { addMarker, updateMarker, markers } = useMapContext();

    useEffect(() => {
        // Adiciona os marcadores se ainda não existirem
        if (!markers.some(m => m.id === 'real-center-marker')) {
            addMarker(realCenterMarker);
        }
        if (!markers.some(m => m.id === 'offset-center-marker')) {
            addMarker(offsetCenterMarker);
        }
    }, []);

    // Atualiza o marcador do centro real quando o centro muda
    useEffect(() => {
        updateMarker('real-center-marker', { position: center });
    }, [center, updateMarker]);

    // Atualiza o marcador do centro com offset quando o centro ou offset mudam
    useEffect(() => {
        // Por enquanto, estamos mostrando os dois marcadores na mesma posição
        // No futuro, isso seria implementado usando o cálculo real de offset
        updateMarker('offset-center-marker', {
            position: center,
            // Adicionar informações no título para mostrar o offset configurado
            title: `Centro com Offset: X=${defaultOffset.x}px, Y=${defaultOffset.y}px`
        });

    }, [updateMarker, center, defaultOffset]);

    // Referência para o timeout do debounce
    const debounceTimeout = useRef<NodeJS.Timeout | null>(null);

    // Aplica as mudanças de offset
    const applyOffset = useCallback(() => {
        console.log(`Aplicando offset: X=${offsetX}, Y=${offsetY}`);
        setDefaultOffset({ x: offsetX, y: offsetY });

        // Não precisamos mais forçar uma atualização do centro aqui,
        // pois a alteração do offset já disparará o useEffect no componente Map
        // que aplicará o novo offset
    }, [offsetX, offsetY, setDefaultOffset]);

    // Aplicar offset automaticamente quando os sliders mudarem (com debounce)
    useEffect(() => {
        // Limpa o timeout anterior se existir
        if (debounceTimeout.current) {
            clearTimeout(debounceTimeout.current);
        }

        // Configura um novo timeout
        debounceTimeout.current = setTimeout(() => {
            applyOffset();
        }, 100); // Pequeno atraso para evitar muitas atualizações

        return () => {
            if (debounceTimeout.current) {
                clearTimeout(debounceTimeout.current);
            }
        };
    }, [offsetX, offsetY, applyOffset]);

    return (
        <div>
            <CardHeader
                header={<Subtitle2>Controle de Offset do Mapa</Subtitle2>}
                description="Defina o offset do centro do mapa"
            />

            <div style={{ display: 'flex', gap: '8px', marginBottom: '12px' }}>
                <div style={{ display: 'flex', alignItems: 'center' }}>
                    <img src="/assets/map-icons/square.png" alt="Centro Real" style={{ width: '24px', height: '24px', marginRight: '8px' }} />
                    <span>Centro Real</span>
                </div>
                <div style={{ display: 'flex', alignItems: 'center' }}>
                    <img src="/assets/map-icons/rectangle.png" alt="Centro com Offset" style={{ width: '24px', height: '24px', marginRight: '8px' }} />
                    <span>Centro com Offset</span>
                </div>
            </div>

            <Field>
                <Checkbox
                    label="Mostrar linhas guia no centro do mapa"
                    checked={showCenterLines}
                    onChange={(e) => setShowCenterLines(e.target.checked)}
                />
            </Field>

            <Field label={`Offset X: ${offsetX}px`}>
                <Slider
                    min={-300}
                    max={300}
                    step={10}
                    value={offsetX}
                    onChange={(_, data) => setOffsetX(data.value)}
                />
            </Field>

            <Field label={`Offset Y: ${offsetY}px`}>
                <Slider
                    min={-300}
                    max={300}
                    step={10}
                    value={offsetY}
                    onChange={(_, data) => setOffsetY(data.value)}
                />
            </Field>

            {/* O offset é aplicado automaticamente pelos sliders */}

            <div style={{ marginTop: '12px' }}>
                <Caption1>
                    Centro Real: {center.lat.toFixed(6)}, {center.lng.toFixed(6)}
                </Caption1>
                <Caption1>
                    Offset Configurado: X={defaultOffset.x}px, Y={defaultOffset.y}px
                </Caption1>
                <Caption1 style={{ color: defaultOffset.x !== 0 || defaultOffset.y !== 0 ? 'orange' : 'inherit' }}>
                    {defaultOffset.x !== 0 || defaultOffset.y !== 0 ?
                        'Offset aplicado apenas em movimentos programáticos' :
                        'Nenhum offset aplicado'}
                </Caption1>
            </div>
        </div>
    );
};

// Componente para gerenciar rotas
const RoutesPanel: React.FC = () => {
    const {
        routes,
        addRoute,
        removeRoute,
        updateRoute,
        addRouteFromEncodedPath,
        fitBounds
    } = useMapContext();

    const [selectedRouteId, setSelectedRouteId] = useState<string | null>(null);
    const [routeColor, setRouteColor] = useState<string>('#FF6B00');
    const [routeWeight, setRouteWeight] = useState<number>(6);
    const [routeOpacity, setRouteOpacity] = useState<number>(1.0);
    const [encodedPolyline, setEncodedPolyline] = useState<string>('');

    // Array de rotas predefinidas para demonstração
    const predefinedRoutes = [
        {
            name: 'Trajeto 1',
            encodedPath: 'tu_VjiziFpBG\\nJTrFCPW^_GTwFPkKf@oBRuDTkKf@}I\\uK^WDOHkCPy@NSFy@f@i@f@k@z@]bAi@jCe@jDK^w@zGqAlIuAzH]|@g@~@OR]Na@FS@kACgBU]IwEo@oGq@wMeBiEs@Y?SFQPK\\kCjMOl@u@pAOPWLYBu@EYCkCk@yA|Gi@bC{@hDu@zDaGjWy@hE_A\u0060EJB}@\u0060E_AzD}@~Dw@hEe@hB_BzHi@jCgDvOw@vD{GaBaDu@cBc@sDs@{HeBkDu@}D}@mE}@{Aa@aEaAsDnPm@bCs@vCiAzEo@hDeAbF'
        },
        {
            name: 'Trajeto 2',
            encodedPath: '`xbVxggjF[nAi@Md@mBaASgAxEpHlAaAhEg@xAYp@iAzBmBtE}BfFyBlFm@fAwBbF_@f@[XoBrAqDzBm@h@g@v@gCpF{CnHeBpDUp@{BbFe@r@oArAeBfAkHvDuCrByDvCgCnBaAn@wBbBULWZIT?\dArCLTj@~BDn@Gl@GNOX_Av@o@^eJpGmBlAo@h@iBjAwA~@KHsH`Ei@d@]h@K`@a@bDUl@_@`@kCxAs@h@e@n@i@nAoAzC}AnDq@nAwEpK_CnF_A|B{GnOmC|FcIiD_HsCOA{FmCo@O{@Gy@DyEh@oCVe@Ji@RmIpDkLxEa@LoB\gDNgQ`@uJHqAJiJTiH^wJZe@EUEKGmDgDu@w@_ASKAgCLgCPoCJoNx@uG\j@fBr@nCtDjKpDpKpB|FzCeA'
        },
        {
            name: 'Trajeto 3',
            encodedPath: 'rvuUvmbjF_@yFy@aLOsCIs@BUHyBAQHiFJcBj@yE`@}CVmBPs@z@_Cj@yAjEfAnFfA^HRKNOFcERmF@oBReFBqBPcFCYL_@Hk@f@_Cj@wBzBiKj@kCjDsOx@cEt@wCJs@@_@Pa@l@aC`AT'
        },
        {
            name: 'Trajeto 4',
            encodedPath: 'tg~Ud}ziFT?LHDLw@BwA@aCIUMQQMILwABo@EMIIm@AYaEEmALe@HWVEPMJYAWOWQKe@?MHIPEZBTL~EJtCNf@FtCJ`B^bET|DDdAAd@I`@V|FTjHIJ?NHJF@Cb@GNuBfCy@jAcBvByCjDqDrCs@f@yAhAc@b@KRJ@bF`CjB~@tCrAzFxChBnAdBbAnCnB|@j@~At@hA\tBv@`Cr@`@XJTBZA\_AhC_I|U_C~GgAnD_@~Ak@rEkAtLKb@AlAOVEZD`@NZRP`@HVAf@ODCNAjAJdDFbCLl@Cl@H`Bb@`@TbBlARLjJnCrCr@dA\v@d@nAdAdBpBv@r@v@b@b@Rv@NtFd@`@FrF^hBR`AVtC|@h@Lt@BjBW^?b@Jd@\JPPv@Hl@Xz@Vf@`@j@h@b@x@d@~@\b@RvD|@hEjAbEtA`@PRLn@fATr@Ft@G~A_Fxb@[dDClBFfA\jBPj@dBhEPp@ThALlABlAEvAK~@_F`UGn@wCrNc@vBoAzFoAvGkB~IMXcCbMq@pCwA|GOh@kAdCwAdCyClDq@r@aGjHy@x@gAt@qAd@gAVaAJeA@_AEkAOgK_CmBg@u@BWJUR|Bp@h@NP?vDbAaBzFkBxH{CjLi@rBy@jDzJ~B{BpI}@pDs@lCGJzC~@`@X`CxCb@^d@PnAb@JFdAvAJh@DLYVaAl@g@d@?JRX'
        }
    ];

    // Adicionar uma rota predefinida
    const handleAddPredefinedRoute = (route: { name: string, encodedPath: string }) => {
        const routeId = `route-${Date.now()}`;
        addRouteFromEncodedPath(routeId, route.encodedPath, {
            strokeColor: routeColor,
            strokeOpacity: routeOpacity,
            strokeWeight: routeWeight
        });

        setSelectedRouteId(routeId);
    };

    // Adicionar uma rota personalizada
    const handleAddCustomRoute = () => {
        if (!encodedPolyline) return;

        const routeId = `route-${Date.now()}`;
        addRouteFromEncodedPath(routeId, encodedPolyline, {
            strokeColor: routeColor,
            strokeOpacity: routeOpacity,
            strokeWeight: routeWeight
        });

        setSelectedRouteId(routeId);
        setEncodedPolyline('');
    };

    // Remover uma rota
    const handleRemoveRoute = (id: string) => {
        removeRoute(id);
        if (selectedRouteId === id) {
            setSelectedRouteId(null);
        }
    };

    // Atualizar as opções de estilo de uma rota
    const handleUpdateRouteStyle = () => {
        if (!selectedRouteId) return;

        updateRoute(selectedRouteId, {
            options: {
                strokeColor: routeColor,
                strokeOpacity: routeOpacity,
                strokeWeight: routeWeight
            }
        });
    };

    // Ajustar o mapa para mostrar a rota selecionada
    const handleFitRoute = (id: string) => {
        const route = routes.find(r => r.id === id);
        if (route && route.path && route.path.length > 0) {
            fitBounds(route.path);
        }
    };

    return (
        <div>
            <CardHeader
                header={<Subtitle1>Rotas</Subtitle1>}
                description={<Caption1>Adicione e gerencie rotas no mapa</Caption1>}
            />

            <div style={{ marginBottom: '16px' }}>
                <Label htmlFor="route-polyline">Rotas predefinidas</Label>
                <div style={{ display: 'flex', flexDirection: 'column', gap: '8px' }}>
                    {predefinedRoutes.map((route) => (
                        <Button
                            key={route.name}
                            onClick={() => handleAddPredefinedRoute(route)}
                        >
                            {route.name}
                        </Button>
                    ))}
                </div>
            </div>

            <div style={{ marginBottom: '16px' }}>
                <Label htmlFor="route-polyline">Encoded Polyline</Label>
                <Textarea
                    id="route-polyline"
                    value={encodedPolyline}
                    onChange={(e) => setEncodedPolyline(e.target.value)}
                    placeholder="Cole o encoded polyline aqui..."
                />
                <Button
                    style={{ marginTop: '8px' }}
                    disabled={!encodedPolyline}
                    onClick={handleAddCustomRoute}
                >
                    Adicionar Rota Personalizada
                </Button>
            </div>

            <div style={{ marginBottom: '16px' }}>
                <Label>Opções de estilo</Label>
                <Field label="Cor">
                    <input
                        type="color"
                        value={routeColor}
                        onChange={(e) => setRouteColor(e.target.value)}
                    />
                </Field>
                <Field label={`Espessura: ${routeWeight}px`}>
                    <Slider
                        min={1}
                        max={20}
                        step={1}
                        value={routeWeight}
                        onChange={(_, data) => setRouteWeight(data.value)}
                    />
                </Field>
                <Field label={`Opacidade: ${Math.round(routeOpacity * 100)}%`}>
                    <Slider
                        min={0}
                        max={1}
                        step={0.05}
                        value={routeOpacity}
                        onChange={(_, data) => setRouteOpacity(data.value)}
                    />
                </Field>
                <Button
                    disabled={!selectedRouteId}
                    onClick={handleUpdateRouteStyle}
                >
                    Aplicar Estilo
                </Button>
            </div>

            {routes.length > 0 && (
                <div style={{ marginBottom: '16px' }}>
                    <Label>Rotas no mapa</Label>
                    <Table>
                        <TableHeader>
                            <TableRow>
                                <TableHeaderCell>ID</TableHeaderCell>
                                <TableHeaderCell>Pontos</TableHeaderCell>
                                <TableHeaderCell>Ações</TableHeaderCell>
                            </TableRow>
                        </TableHeader>
                        <TableBody>
                            {routes.map((route) => (
                                <TableRow
                                    key={route.id}
                                    onClick={() => setSelectedRouteId(route.id)}
                                    appearance={selectedRouteId === route.id ? 'brand' : undefined}
                                >
                                    <TableCell>{route.id}</TableCell>
                                    <TableCell>{route.path.length} pontos</TableCell>
                                    <TableCell>
                                        <Button
                                            icon={<Eye16Regular />}
                                            aria-label="Visualizar rota"
                                            appearance="subtle"
                                            onClick={(e) => {
                                                e.stopPropagation();
                                                handleFitRoute(route.id);
                                            }}
                                        />
                                        <Button
                                            icon={<Delete16Regular />}
                                            aria-label="Remover rota"
                                            appearance="subtle"
                                            onClick={(e) => {
                                                e.stopPropagation();
                                                handleRemoveRoute(route.id);
                                            }}
                                        />
                                    </TableCell>
                                </TableRow>
                            ))}
                        </TableBody>
                    </Table>
                </div>
            )}
        </div>
    );
};

const MapDebugPanel: React.FC = () => {
    const {
        center,
        zoom,
        setCenter,
        setZoom,
        panTo
    } = useMapContext();

    const styles = useStyles();

    // Função para atualizar o centro sem causar loop
    const handleCenterChange = (axis: 'lat' | 'lng', value: string) => {
        const numValue = Number(value);
        if (!isNaN(numValue)) {
            setCenter({
                ...center,
                [axis]: numValue
            });
        }
    };

    const { setActiveInfoWindow, addMarker, removeMarker } = useMapContext();

    // Criamos alguns marcadores iniciais para demonstração
    const initialMarkers: Marker[] = [
        {
            id: 'marker-vv-hq',
            position: { lat: -3.7691711, lng: -38.6569162 },
            title: 'VaiVuado HQ',
            draggable: true,
            icon: '/assets/map-icons/map-marker-orange-64.png',
            label: 'HQ',
            infoContent: (<Card
                appearance='subtle'>
                <CardHeader
                    header={<Title3>Vai Vuado HQ</Title3>}
                    action={<Button
                        icon={<Dismiss16Regular />}
                        appearance='subtle'
                        onClick={() => setActiveInfoWindow(null)}
                    />}
                />
                <div>
                    <p>Sede da empresa Vai Vuado</p>
                    <p>Este é um marcador de exemplo com ícone personalizado.</p>
                </div>
            </Card>)
        }
    ];

    useEffect(() => {
        // Adiciona os marcadores iniciais ao mapa
        initialMarkers.forEach(marker => {
            removeMarker(marker.id);
            addMarker(marker);
        });
    }, []);

    // Função para atualizar o zoom sem causar loop
    const handleZoomChange = (_ev: any, data: { value: number }) => {
        setZoom(data.value);
    };

    // Função para mover para locais predefinidos
    const handleGoToLocation = (newCenter: MapCoordinates) => {
        panTo(newCenter);
    };

    const locations: { name: string; center: MapCoordinates }[] = [
        { name: 'Fortaleza', center: { lat: -3.7788041, lng: -38.5405467 } },
        { name: 'VaiVuado HQ', center: { lat: -3.7691711, lng: -38.6569162 } },
        { name: 'Praia do Futuro', center: { lat: -3.7269, lng: -38.5006 } },
        { name: 'Centro de Fortaleza', center: { lat: -3.7172, lng: -38.5433 } },
        { name: 'Parque do Cocó', center: { lat: -3.7475, lng: -38.5089 } },
        { name: 'Iguatemi Shopping', center: { lat: -3.7751, lng: -38.5262 } },
        { name: 'Mercado Central', center: { lat: -3.7175, lng: -38.5261 } },
        { name: 'Praça do Ferreira', center: { lat: -3.7172, lng: -38.5433 } },
        { name: 'Aterro da Praia de Iracema', center: { lat: -3.7172, lng: -38.5261 } },
        { name: 'Parque do Povo', center: { lat: -3.7475, lng: -38.5089 } },
        { name: 'Centro Dragão do Mar de Arte e Cultura', center: { lat: -3.7172, lng: -38.5433 } },
        { name: 'Praia de Canoa Quebrada', center: { lat: -4.3400, lng: -37.4900 } },
        { name: 'Praia de Jericoacoara', center: { lat: -2.7895, lng: -40.5128 } },
    ];

    return (
        <div className={styles.debugPanel}>
            <CardHeader
                header={<Title3>Painel de Debug do Mapa</Title3>}
                description={<Caption1
                    style={{
                        opacity: 0.7,
                    }}>
                    Controle e visualize os elementos do mapa
                </Caption1>}
            />

            <Accordion
                multiple
                collapsible>
                <AccordionCardItem value="0" header={<Subtitle2>Centro e Offset do Mapa</Subtitle2>}>
                    <CenterOffsetPanel />

                    <Divider style={{ margin: '16px 0' }} />

                    <Field label="Latitude:">
                        <Input
                            type="number"
                            value={center.lat.toString()}
                            onChange={(e) => handleCenterChange('lat', e.target.value)}
                            step="0.0001"
                        />
                    </Field>

                    <Field label="Longitude:">
                        <Input
                            type="number"
                            value={center.lng.toString()}
                            onChange={(e) => handleCenterChange('lng', e.target.value)}
                            step="0.0001"
                        />
                    </Field>
                </AccordionCardItem>

                <AccordionCardItem value="1" header={<Subtitle2>Nível de zoom</Subtitle2>}>
                    <Field label={`Zoom: ${zoom}`}>
                        <Slider
                            min={1}
                            max={20}
                            step={1}
                            value={zoom}
                            onChange={handleZoomChange}
                        />
                    </Field>
                </AccordionCardItem>

                <AccordionCardItem value="2" header={<Subtitle2>Localizações predefinidas</Subtitle2>}>
                    <div className={styles.locationsButtons}>
                        {locations.map((location) => (
                            <Button
                                key={location.name}
                                onClick={() => handleGoToLocation(location.center)}
                            >
                                {location.name}
                            </Button>
                        ))}
                    </div>
                </AccordionCardItem>

                <AccordionCardItem value="3" header={<Subtitle2>Gerenciar marcadores</Subtitle2>}>
                    <MarkersPanel locations={locations} />
                </AccordionCardItem>

                <AccordionCardItem value="4" header={<Subtitle2>Gerenciar rotas</Subtitle2>}>
                    <RoutesPanel />
                </AccordionCardItem>
            </Accordion>
        </div >
    );
};



const AccordionCardItem: React.FC<{ value: string; header: ReactNode; children: ReactNode }> = ({ value, header, children }) => {
    const styles = useStyles();

    return <AccordionItem value={value}>
        <Card
            className={styles.glassCard}
            appearance='outline'
            style={{
                padding: 0,
                marginBottom: '10px',
            }}>
            <AccordionHeader>{header}</AccordionHeader>
            <AccordionPanel>
                {children}
                <div style={{ marginTop: '10px' }} />
            </AccordionPanel>
        </Card>
    </AccordionItem>
}

// Componente para exibir as linhas de centro do mapa
const CenterLines: React.FC = () => {
    const { showCenterLines } = useCenterLines();

    if (!showCenterLines) {
        return null;
    }

    return (
        <div style={{
            position: 'absolute',
            top: 0,
            left: 0,
            width: '100%',
            height: '100%',
            pointerEvents: 'none', // Para não interferir com os cliques no mapa
            zIndex: 10, // Acima do mapa mas abaixo dos controles
        }}>
            {/* Linha vertical que marca o centro do mapa */}
            <div style={{
                position: 'absolute',
                top: 0,
                bottom: 0,
                left: '50%',
                width: '2px',
                backgroundColor: 'rgba(255, 0, 0, 0.4)',
                transform: 'translateX(-50%)',
                boxShadow: '0 0 3px rgba(255, 0, 0, 0.7)',
            }} />
            {/* Linha horizontal que marca o centro do mapa */}
            <div style={{
                position: 'absolute',
                left: 0,
                right: 0,
                top: '50%',
                height: '2px',
                backgroundColor: 'rgba(255, 0, 0, 0.4)',
                transform: 'translateY(-50%)',
                boxShadow: '0 0 3px rgba(255, 0, 0, 0.7)',
            }} />
            {/* Ponto central */}
            <div style={{
                position: 'absolute',
                top: '50%',
                left: '50%',
                width: '10px',
                height: '10px',
                borderRadius: '50%',
                backgroundColor: 'red',
                boxShadow: '0 0 5px rgba(255, 0, 0, 1)',
                transform: 'translate(-50%, -50%)',
            }} />
        </div>
    );
};

// Componente de mapa com offset para a interface sobreposta
const MapWithOffset: React.FC<{ darkMode?: boolean }> = ({ darkMode = false }) => {
    const { setDefaultOffset } = useMapContext();
    const mapContainerRef = useRef<HTMLDivElement>(null);

    useEffect(() => {
        // Configurar o deslocamento inicial para acomodar o painel de controle
        setDefaultOffset({ x: 0, y: 0 });

        return () => {
            // Limpar o offset quando o componente for desmontado
            setDefaultOffset({ x: 0, y: 0 });
        };
    }, [setDefaultOffset]);

    return (
        <div className="map-container" ref={mapContainerRef} style={{ position: 'relative', width: '100%', height: '100%' }}>
            <Map
                height="100%"
                darkMode={darkMode}
            />
            <CenterLines />
        </div>
    );
};

// Estilos para o layout da página
const usePageStyles = makeStyles({
    container: {
        width: '100%',
        height: '100%',
    }
});

// Componente principal da página
const MapDebugPage: React.FC = () => {
    // Valores iniciais para o mapa
    const initialCenter: MapCoordinates = { lat: -3.7788041, lng: -38.5405467 };
    const initialZoom = 11;
    const styles = usePageStyles();
    const isDarkMode = utils.isDarkMode();

    return (
        <div className="map-page-root">
            <CenterLinesProvider>
                <MapProvider
                    initialCenter={initialCenter}
                    initialZoom={initialZoom}
                    initialMarkers={[]}
                    initialOffset={{ x: 0, y: 0 }}
                >
                    <div className="map-page-popup-root">
                        <MapDebugPanel />
                    </div>
                    <MapWithOffset darkMode={isDarkMode} />
                </MapProvider>
            </CenterLinesProvider>
        </div>
    );
};

export default MapDebugPage;
