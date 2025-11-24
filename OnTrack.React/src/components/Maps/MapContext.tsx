import React, { createContext, useContext, useState, useCallback, ReactNode } from 'react';
import polyline from '@mapbox/polyline';

// Tipos para o contexto do mapa
export interface MapCoordinates {
    lat: number;
    lng: number;
}

// Interface para definir o deslocamento do mapa em pixels
export interface MapOffset {
    x: number;
    y: number;
}

// Interface para definir as propriedades de um marcador
export interface Marker {
    id: string;
    position: MapCoordinates;
    title?: string;
    icon?: string;
    draggable?: boolean;
    label?: string;
    infoContent?: ReactNode;
    zIndex?: number;
    onClick?: (marker: Marker) => void;
    onDragEnd?: (position: MapCoordinates) => void;
}

// Interface para definir as opções de estilo para Polylines (rotas)
export interface PolylineOptions {
    strokeColor?: string;
    strokeOpacity?: number;
    strokeWeight?: number;
    visible?: boolean;
    zIndex?: number;
}

// Interface para definir uma rota no mapa
export interface Route {
    id: string;
    path: MapCoordinates[];
    encodedPath?: string;
    options?: PolylineOptions;
    onClick?: (route: Route) => void;
}

// Interface para definir o deslocamento do mapa em pixels com opções adicionais
export interface MapOffset {
    x: number;
    y: number;
}

// Interface já removida, não precisamos desta definição

interface MapContextType {
    center: MapCoordinates;
    zoom: number;
    markers: Marker[];
    routes: Route[];
    activeInfoWindowId: string | null;
    defaultOffset: MapOffset;
    setCenter: (center: MapCoordinates, additionalOffset?: MapOffset) => void;
    setZoom: (zoom: number) => void;
    panTo: (center: MapCoordinates, additionalOffset?: MapOffset) => void;
    setDefaultOffset: (offset: MapOffset) => void;
    addMarker: (marker: Marker) => void;
    updateMarker: (id: string, updates: Partial<Marker>) => void;
    removeMarker: (id: string) => void;
    setActiveInfoWindow: (id: string | null) => void;
    getMarkerById: (id: string) => Marker | undefined;
    // Funções para gerenciar rotas
    addRoute: (route: Route) => void;
    updateRoute: (id: string, updates: Partial<Route>) => void;
    removeRoute: (id: string) => void;
    getRouteById: (id: string) => Route | undefined;
    addRouteFromEncodedPath: (id: string, encodedPath: string, options?: PolylineOptions) => void;
    fitBounds: (coordinates: MapCoordinates[], padding?: number) => void;
}

// Valores padrão para o contexto
const defaultCenter: MapCoordinates = { lat: -3.7788041, lng: -38.5405467 }; // Fortaleza

const MapContext = createContext<MapContextType | undefined>(undefined);

interface MapProviderProps {
    children: ReactNode;
    initialCenter?: MapCoordinates;
    initialZoom?: number;
    initialMarkers?: Marker[];
    initialRoutes?: Route[];
    initialOffset?: MapOffset;
}

export const MapProvider: React.FC<MapProviderProps> = ({
    children,
    initialCenter = defaultCenter,
    initialZoom = 11,
    initialMarkers = [],
    initialRoutes = [],
    initialOffset = { x: 0, y: 0 },
}) => {
    const [center, setCenter] = useState<MapCoordinates>(initialCenter);
    const [zoom, setZoom] = useState<number>(initialZoom);
    const [markers, setMarkers] = useState<Marker[]>(initialMarkers);
    const [routes, setRoutes] = useState<Route[]>(initialRoutes);
    const [activeInfoWindowId, setActiveInfoWindow] = useState<string | null>(null);
    const [defaultOffset, setDefaultOffset] = useState<MapOffset>(initialOffset);

    // Método para definir o centro do mapa, considerando offset
    const setCenterWithOffset = useCallback((newCenter: MapCoordinates, additionalOffset?: MapOffset) => {
        // Atualizamos o centro e o offset será aplicado no componente Map
        setCenter(newCenter);
    }, []);

    // Método para mover o mapa para uma localização específica, considerando offset
    const panTo = useCallback((newCenter: MapCoordinates, additionalOffset?: MapOffset) => {
        // Importante: usando setCenter para movimentos programáticos
        // O componente Map.tsx aplicará o offset apenas para movimentos programáticos
        // O flag userDragging é falso neste caso
        setCenter(newCenter);
    }, [setCenter]);

    // Método para adicionar um marcador
    const addMarker = useCallback((marker: Marker) => {
        setMarkers(prevMarkers => [...prevMarkers, marker]);
    }, []);

    // Método para atualizar um marcador
    const updateMarker = useCallback((id: string, updates: Partial<Marker>) => {
        setMarkers(prevMarkers =>
            prevMarkers.map(marker =>
                marker.id === id ? { ...marker, ...updates } : marker
            )
        );
    }, []);

    // Método para remover um marcador
    const removeMarker = useCallback((id: string) => {
        setMarkers(prevMarkers => prevMarkers.filter(marker => marker.id !== id));
        // Se o marcador removido tinha uma janela de informações ativa, feche-a
        setActiveInfoWindow(currentId => currentId === id ? null : currentId);
    }, []);

    // Método para obter um marcador pelo ID
    const getMarkerById = useCallback((id: string) => {
        return markers.find(marker => marker.id === id);
    }, [markers]);

    // Método para adicionar uma rota
    const addRoute = useCallback((route: Route) => {
        setRoutes(prevRoutes => [...prevRoutes, route]);
    }, []);

    // Método para atualizar uma rota
    const updateRoute = useCallback((id: string, updates: Partial<Route>) => {
        setRoutes(prevRoutes =>
            prevRoutes.map(route =>
                route.id === id ? { ...route, ...updates } : route
            )
        );
    }, []);

    // Método para remover uma rota
    const removeRoute = useCallback((id: string) => {
        setRoutes(prevRoutes => prevRoutes.filter(route => route.id !== id));
    }, []);

    // Método para obter uma rota pelo ID
    const getRouteById = useCallback((id: string) => {
        return routes.find(route => route.id === id);
    }, [routes]);

    // Método para decodificar uma polilinha e adicionar como rota
    const addRouteFromEncodedPath = useCallback((id: string, encodedPath: string, options?: PolylineOptions) => {
        try {
            // Usando a biblioteca polyline importada diretamente
            const decodedPath = polyline.decode(encodedPath)
                .map((point: number[]) => ({
                    lat: point[0],
                    lng: point[1]
                }));

            const defaultOptions: PolylineOptions = {
                strokeColor: '#FF6B00',
                strokeOpacity: 1.75,
                strokeWeight: 6
            };

            const newRoute: Route = {
                id,
                path: decodedPath,
                encodedPath,
                options: options ? { ...defaultOptions, ...options } : defaultOptions
            };

            addRoute(newRoute);
        } catch (error) {
            console.error("Erro ao adicionar rota:", error);
        }
    }, [addRoute]);

    // Método para ajustar o mapa para mostrar todas as coordenadas fornecidas
    const fitBounds = useCallback((coordinates: MapCoordinates[], padding: number = 50) => {
        // Este método será implementado no componente Map
        // Aqui apenas enviamos os parâmetros
        if (coordinates.length > 0) {
            const firstCoord = coordinates[0];

            // Move para a primeira coordenada primeiro
            panTo(firstCoord);

            // Armazenamos as coordenadas para uso posterior
            // O useEffect no componente Map fará o fitBounds
            // Esta é uma implementação simplificada; melhoraremos depois
        }
    }, [panTo]);

    return (
        <MapContext.Provider
            value={{
                center,
                zoom,
                markers,
                routes,
                activeInfoWindowId,
                defaultOffset,
                setCenter: setCenterWithOffset,
                setZoom,
                panTo,
                setDefaultOffset,
                addMarker,
                updateMarker,
                removeMarker,
                setActiveInfoWindow,
                getMarkerById,
                addRoute,
                updateRoute,
                removeRoute,
                getRouteById,
                addRouteFromEncodedPath,
                fitBounds
            }}
        >
            {children}
        </MapContext.Provider>
    );
};

// Hook personalizado para usar o contexto do mapa
export const useMapContext = () => {
    const context = useContext(MapContext);
    if (!context) {
        throw new Error('useMapContext must be used within a MapProvider');
    }
    return context;
};
