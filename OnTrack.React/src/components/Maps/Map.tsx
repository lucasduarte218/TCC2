import React, { useEffect, useRef, useCallback, useMemo } from 'react';
import { GoogleMap, useJsApiLoader, MarkerF, InfoWindowF, PolylineF } from '@react-google-maps/api';
import { MapCoordinates, Marker as MapMarker, MapOffset, Route as MapRoute, useMapContext } from './MapContext';
import mapStyle from './MapStyle';

// Define o tipo para o ícone do marcador compatível com a API do Google Maps
interface MarkerIcon {
    url: string;
    labelOrigin?: google.maps.Point;
    anchor?: google.maps.Point;
    scaledSize?: google.maps.Size;
}

interface MapProps {
    width?: string;
    height?: string;
    darkMode?: boolean;
    readonly?: boolean;
}

const Map: React.FC<MapProps> = ({
    width = '100%',
    height = 'calc(100vh - var(--app-header-height))',
    darkMode = false,
    readonly = false,
}) => {
    const {
        center,
        zoom,
        markers,
        routes,
        activeInfoWindowId,
        defaultOffset,
        setCenter,
        setZoom,
        updateMarker,
        setActiveInfoWindow
    } = useMapContext();

    const mapRef = useRef<google.maps.Map | null>(null);
    // Flag para ignorar eventos durante atualizações programáticas
    const ignoreEvents = useRef<boolean>(false);

    const { isLoaded } = useJsApiLoader({
        id: 'google-map-script',
        googleMapsApiKey: process.env.REACT_APP_MAP_API_KEY || '',
    });

    const onMapLoad = useCallback((map: google.maps.Map) => {
        mapRef.current = map;
    }, []);

    // Função para ajustar os limites do mapa para mostrar todas as coordenadas
    const fitMapBounds = useCallback((coordinates: MapCoordinates[], padding: number = 50) => {
        if (!mapRef.current || coordinates.length === 0) return;

        const bounds = new google.maps.LatLngBounds();
        coordinates.forEach(coord => bounds.extend(new google.maps.LatLng(coord.lat, coord.lng)));

        mapRef.current.fitBounds(bounds, padding);

        // Se só temos um ponto, ajustamos o zoom
        if (coordinates.length === 1) {
            mapRef.current.setZoom(16);
        }
    }, []);

    /**
     * Calcula o novo centro do mapa considerando um deslocamento em pixels
     * @param latlng Centro base em coordenadas geográficas
     * @param offsetx Deslocamento horizontal em pixels (positivo = direita)
     * @param offsety Deslocamento vertical em pixels (positivo = para cima)
     * @returns Novas coordenadas do centro deslocado ou undefined se não for possível calcular
     */
    const calculateOffsetCenter = useCallback((
        latlng: google.maps.LatLng,
        offsetx: number,
        offsety: number
    ): google.maps.LatLng | undefined => {
        if (!mapRef.current || !mapRef.current.getProjection()) return undefined;

        const scale = Math.pow(2, mapRef.current.getZoom() || 0);
        const worldCoordinateCenter = mapRef.current.getProjection()?.fromLatLngToPoint(latlng);

        if (!worldCoordinateCenter) return undefined;

        // Criar o ponto de offset (inversão no eixo X para mover na direção correta)
        const pixelOffset = new google.maps.Point((offsetx / scale) || 0, (offsety / scale) || 0);

        // Calcular o novo centro em coordenadas de mundo
        const worldCoordinateNewCenter = new google.maps.Point(
            worldCoordinateCenter.x - pixelOffset.x,
            worldCoordinateCenter.y + pixelOffset.y
        );

        // Converter de volta para coordenadas geográficas
        const newLatLng = mapRef.current.getProjection()?.fromPointToLatLng(worldCoordinateNewCenter);
        return newLatLng || undefined;
    }, []);

    const onUnmount = useCallback(() => {
        mapRef.current = null;
    }, []);

    // Efeito para aplicar mudanças de centro ao mapa com offset
    useEffect(() => {
        if (!mapRef.current) return;

        // Ignorar eventos temporariamente
        ignoreEvents.current = true;

        // Criar objeto LatLng a partir do centro
        const centerLatLng = new google.maps.LatLng(center.lat, center.lng);

        // Verificar se estamos em um arrasto do usuário
        if (userDragging.current) {
            // Durante o arrasto do usuário, usamos sempre o centro real
            console.log("Durante arrasto, usando centro real:", center);
            mapRef.current.setCenter(centerLatLng);
        }
        // Se não estamos arrastando e temos offset, aplicamos o offset
        else if (defaultOffset.x !== 0 || defaultOffset.y !== 0) {
            const offsettedCenter = calculateOffsetCenter(centerLatLng, defaultOffset.x, defaultOffset.y);

            if (offsettedCenter) {
                // Aplicamos o centro com offset
                mapRef.current.setCenter(offsettedCenter);
                console.log("Centro com offset aplicado:", offsettedCenter.lat(), offsettedCenter.lng());
            } else {
                // Se não conseguimos calcular o offset, usamos o centro normal
                mapRef.current.setCenter(centerLatLng);
                console.log("Centro normal aplicado (offset falhou):", center);
            }
        }
        // Se não temos offset, usamos o centro normal
        else {
            mapRef.current.setCenter(centerLatLng);
            console.log("Centro normal aplicado (sem offset):", center);
        }

        // Reativar eventos após um breve período
        const timeoutId = setTimeout(() => {
            ignoreEvents.current = false;
        }, 50);

        return () => clearTimeout(timeoutId);
    }, [center, defaultOffset, calculateOffsetCenter]);

    // Função auxiliar para aplicar offset personalizado quando necessário
    const applyCustomOffset = useCallback((center: MapCoordinates, additionalOffset?: MapOffset) => {
        if (!additionalOffset && (defaultOffset.x === 0 && defaultOffset.y === 0)) {
            return center; // Sem offset para aplicar
        }

        // Combinar o offset padrão com o offset adicional, se fornecido
        const totalOffsetX = defaultOffset.x + (additionalOffset?.x || 0);
        const totalOffsetY = defaultOffset.y + (additionalOffset?.y || 0);

        if (totalOffsetX === 0 && totalOffsetY === 0) {
            return center; // Sem offset para aplicar
        }

        const centerLatLng = new google.maps.LatLng(center.lat, center.lng);
        const offsettedCenter = calculateOffsetCenter(centerLatLng, totalOffsetX, totalOffsetY);

        if (!offsettedCenter) return center;

        return {
            lat: offsettedCenter.lat(),
            lng: offsettedCenter.lng()
        };
    }, [defaultOffset, calculateOffsetCenter]);

    // Efeito para aplicar mudanças de zoom ao mapa
    useEffect(() => {
        if (!mapRef.current) return;

        // Ignorar eventos temporariamente
        ignoreEvents.current = true;

        // Atualizar o mapa
        mapRef.current.setZoom(zoom);

        // Reativar eventos após um breve período
        const timeoutId = setTimeout(() => {
            ignoreEvents.current = false;
        }, 50);

        return () => clearTimeout(timeoutId);
    }, [zoom]);

    // Flag para identificar se estamos processando um evento de arrastar
    const userDragging = useRef<boolean>(false);

    // Manipulador para quando o usuário começa a arrastar o mapa
    const handleDragStart = useCallback(() => {
        // Define a flag que indica que o usuário está arrastando o mapa
        userDragging.current = true;
        console.log("Drag started, setting userDragging flag to true");

        // Garantimos que o mapa esteja usando o centro real durante o arrasto
        if (mapRef.current && (defaultOffset.x !== 0 || defaultOffset.y !== 0)) {
            const currentCenter = mapRef.current.getCenter();
            if (currentCenter) {
                // Não aplicamos nenhuma mudança aqui, apenas registramos que o arrasto começou
                console.log("Arrasto iniciado com centro:", currentCenter.lat(), currentCenter.lng());
            }
        }
    }, [defaultOffset]);

    // Manipulador para quando o usuário termina de arrastar o mapa
    const handleDragEnd = useCallback(() => {
        console.log("Drag ended, updating center and resetting userDragging flag");

        // Obtém o centro atual do mapa
        if (mapRef.current) {
            const mapCenter = mapRef.current.getCenter();
            if (mapCenter) {
                // Captura o centro real do mapa (sem offset)
                const newCenter = {
                    lat: mapCenter.lat(),
                    lng: mapCenter.lng()
                };

                // Importante: Mantemos a flag de arrasto ativa durante a atualização
                // para garantir que o useEffect do centro não aplique offset nesta atualização
                ignoreEvents.current = true;
                setCenter(newCenter);

                // Atrasamos a redefinição das flags para garantir que o centro seja atualizado primeiro
                setTimeout(() => {
                    // Agora sim redefinimos a flag de arrasto
                    userDragging.current = false;
                    ignoreEvents.current = false;
                    console.log("userDragging resetado após atualização do centro");
                }, 100);

                console.log("Centro atualizado após arrastar:", newCenter);
            }
        }
    }, [setCenter]);

    const handleZoomChanged = useCallback(() => {
        if (!mapRef.current || ignoreEvents.current) return;

        const mapZoom = mapRef.current.getZoom();
        if (mapZoom === undefined) return;

        // Capturar o centro atual do mapa
        const currentCenter = mapRef.current.getCenter();
        if (!currentCenter) return;

        // Atualizar o zoom
        ignoreEvents.current = true;
        setZoom(mapZoom);

        // Atualizar também o centro atual do mapa
        // Durante o zoom, tratamos como uma interação do usuário
        // para que o centro seja mantido sem offset
        userDragging.current = true;

        const newCenter = {
            lat: currentCenter.lat(),
            lng: currentCenter.lng()
        };
        setCenter(newCenter);

        // Resetamos a flag após a atualização
        setTimeout(() => {
            ignoreEvents.current = false;
            userDragging.current = false;
            console.log("Zoom changed, center updated:", newCenter);
        }, 50);
    }, [setZoom, setCenter]);    // Handler para arrastar marcadores
    const handleMarkerDragEnd = useCallback((markerId: string, e: google.maps.MapMouseEvent) => {
        if (!e.latLng) return;

        const newPosition: MapCoordinates = {
            lat: e.latLng.lat(),
            lng: e.latLng.lng()
        };

        updateMarker(markerId, { position: newPosition });

        // Se o marcador tiver um callback customizado para o evento de arrastar, chame-o
        const marker = markers.find(m => m.id === markerId);
        if (marker?.onDragEnd) {
            marker.onDragEnd(newPosition);
        }
    }, [markers, updateMarker]);

    // Handler para clicar em um marcador
    const handleMarkerClick = useCallback((marker: MapMarker) => {
        // Se o marcador tiver um callback de clique customizado, chame-o
        if (marker.onClick) {
            marker.onClick(marker);
        }

        // Se o marcador tiver conteúdo para a janela de informações, mostre-a
        if (marker.infoContent) {
            setActiveInfoWindow(marker.id);
        }
    }, [setActiveInfoWindow]);

    // Handler para clicar em uma rota
    const handleRouteClick = useCallback((route: MapRoute) => {
        if (route.onClick) {
            route.onClick(route);
        }

        // Podemos ajustar o mapa para mostrar a rota completa
        if (route.path && route.path.length > 0) {
            fitMapBounds(route.path);
        }
    }, [fitMapBounds]);

    // Implementar a funcionalidade fitBounds do contexto
    useEffect(() => {
        // Adicione aqui qualquer lógica necessária para o fitBounds vindo do contexto
    }, []);

    if (!isLoaded) return <div>Carregando mapa...</div>;

    return (
        <GoogleMap
            mapContainerStyle={{
                width,
                height,
            }}
            center={center} // O offset será aplicado via useEffect
            onDragStart={handleDragStart} // Detectar quando o usuário começa a arrastar
            onDragEnd={handleDragEnd} // Detectar quando o usuário termina de arrastar
            zoom={zoom}
            onLoad={onMapLoad}
            onUnmount={onUnmount}
            onZoomChanged={handleZoomChanged}
            options={{
                disableDefaultUI: true,
                scrollwheel: !readonly,
                zoomControl: !readonly,
                draggable: !readonly,
                mapTypeControl: false,
                scaleControl: false,
                streetViewControl: false,
                keyboardShortcuts: !readonly,
                rotateControl: !readonly,
                fullscreenControl: !readonly,
                clickableIcons: false,
                styles: [...mapStyle.disablePoiStyle, ...(darkMode ? mapStyle.darkModeStyle : [])],
            }}
        >
            {/* Renderiza todas as rotas */}
            {routes.map(route => (
                <PolylineF
                    key={route.id}
                    path={route.path}
                    options={{
                        strokeColor: route.options?.strokeColor || '#FF6B00',
                        strokeOpacity: route.options?.strokeOpacity || 1.75,
                        strokeWeight: route.options?.strokeWeight || 6,
                        visible: route.options?.visible !== false,
                        zIndex: route.options?.zIndex || 1,
                    }}
                    onClick={() => route.onClick && route.onClick(route)}
                />
            ))}

            {/* Renderiza todos os marcadores */}
            {markers.map(marker => (
                <MarkerF
                    key={marker.id}
                    position={marker.position}
                    title={marker.title}
                    draggable={marker.draggable}
                    onClick={() => handleMarkerClick(marker)}
                    onDragEnd={(e) => handleMarkerDragEnd(marker.id, e)}
                    zIndex={marker.zIndex}
                    icon={marker.icon ? {
                        url: marker.icon,
                        labelOrigin: new google.maps.Point(16, -10),
                        anchor: new google.maps.Point(16, 16),
                        scaledSize: new google.maps.Size(32, 32)
                    } : undefined}
                    label={marker.label ? {
                        text: marker.label,
                        className: 'marker_label',
                        color: 'var(--vai-vuado-color)'
                    } : undefined}
                >
                    {marker.infoContent && activeInfoWindowId === marker.id && (
                        <InfoWindowF
                            options={{ minWidth: 320 }}
                            onCloseClick={() => setActiveInfoWindow(null)}
                            position={marker.position}
                        >
                            <div className="info-window-content">
                                {marker.infoContent}
                            </div>
                        </InfoWindowF>
                    )}
                </MarkerF>
            ))}
        </GoogleMap>
    );
};

export default Map;
