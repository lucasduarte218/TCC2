import { useEffect, useMemo, useState } from 'react';
import polyline from '@mapbox/polyline';
import {
    GoogleMap,
    useJsApiLoader,
    MarkerF,
    InfoWindowF,
    PolylineF
} from '@react-google-maps/api';
import mapStyle from './MapStyle';

import 'styles/MapComponent.css'

export default function MapComponent({
    margin,
    darkMode,
    showHeadquarter,
    pinnedCoordinates,
    encodedPolyline,
    fit,
    ...props }) {

    const { isLoaded, loadError } = useJsApiLoader({
        id: 'google-map-script',
        googleMapsApiKey: process.env.REACT_APP_MAP_API_KEY,
    });

    const validPosition = (e) => e?.latitude && e?.longitude;

    const fortalezaCoordinates = useMemo(() => ({ lat: -3.7788041, lng: -38.5405467 }), []);
    const vaiVuadoHeadquarterCoordinates = useMemo(() => ({
        lat: -3.7691711,
        lng: -38.6569162
    }), []);

    const [mapRef, setMapRef] = useState();
    const [route, setRoute] = useState(null);
    const [selectedMarker, setSelectedMarker] = useState(null);
    const [origin, setOrigin] = useState(validPosition(props.origin) ? props.origin : null);
    const [destination, setDestination] = useState(validPosition(props.destination) ? props.destination : null);

    const fitBounds = (locations, map) => {
        map ??= mapRef;
        locations = locations?.filter(x => validPosition(x));
        if (map && locations?.length > 0) {
            const bounds = new window.google.maps.LatLngBounds();
            locations.forEach(({ latitude, longitude }) => bounds.extend({ lat: latitude, lng: longitude }));

            const padding = {
                top: margin?.top ?? 0,
                right: margin?.right ?? 0,
                bottom: margin?.bottom ?? 0,
                left: margin?.left ?? 0
            };
            const defaultPadding = 50;

            map.fitBounds(bounds, {
                top: defaultPadding + padding.top,
                right: defaultPadding + padding.right,
                bottom: defaultPadding + padding.bottom,
                left: defaultPadding + padding.left,
            });

            if (locations && locations.length === 1)
                map.setZoom(16);

            const center = {
                latitude: map.center.lat(),
                longitude: map.center.lng()
            }
            try {
                centerMap(center, map);
            } catch { }
        }
    }


    const centerMap = ({ latitude, longitude }, map) => {
        map ??= mapRef
        if (map) {
            const projection = map.getProjection();

            const centerPoint = projection.fromLatLngToPoint({ lat: latitude, lng: longitude });

            /*   const padding = {
                  top: margin?.top ?? 0,
                  right: margin?.right ?? 0,
                  bottom: margin?.bottom ?? 0,
                  left: margin?.left ?? 0
              };
  
              centerPoint.x += (padding?.right - padding.left) / Math.pow(2, map.getZoom());
              centerPoint.y += (padding.bottom - padding.top) / Math.pow(2, map.getZoom()); */

            const offsetLatLng = projection.fromPointToLatLng(centerPoint);

            map.panTo(offsetLatLng);
        }
    };

    useEffect(() => fitBounds(fit), [fit]);

    useEffect(() => {
        if (pinnedCoordinates) {
            centerMap(pinnedCoordinates);
        }
    }, [pinnedCoordinates]);

    useEffect(() => {
        setOrigin(props.origin);
        setDestination(props.destination);
        fitBounds([props.origin, props.destination, ...route ?? []].filter(x => x))
    }, [props.origin, props.destination]);


    useEffect(() => {
        if (encodedPolyline) {
            setOrigin(null);
            setDestination(null);
            try {
                var result = polyline.decode(encodedPolyline).map(c => ({ lat: c[0], latitude: c[0], lng: c[1], longitude: c[1] }));
                setRoute(result);
                fitBounds(result)
                setOrigin(result[0])
                setDestination(result[result.length - 1]);
            } catch { }
        }
    }, [encodedPolyline]);

    const onMapLoaded = (map) => {
        setMapRef(map);
        if (origin || destination)
            fitBounds([origin, destination], map);
    }

    return (
        !isLoaded
            ? "Carregando mapa"
            : <GoogleMap
                onLoad={onMapLoaded}
                {...props}
                mapContainerStyle={{
                    height: props.height ?? 'calc(100vh - var(--app-header-height))',
                    width: props.width ?? '100%'
                }}
                center={props.center ?? fortalezaCoordinates}
                zoom={props.zoom ?? 11}
                options={{
                    ...{
                        disableDefaultUI: true,
                        scrollwheel: !props.readonly,
                        zoomControl: !props.readonly,
                        draggable: !props.readonly,
                        mapTypeControl: false,
                        scaleControl: false,
                        streetViewControl: false,
                        keyboardShortcuts: !props.readonly,
                        rotateControl: !props.readonly,
                        fullscreenControl: !props.readonly,
                        clickableIcons: false,
                        styles: [...mapStyle.disablePoiStyle, ...(darkMode ? mapStyle.darkModeStyle : [])]
                    },
                }}>
                {/*   {showHeadquarter && <MarkerF
                    title='Sede vai Vuado'
                    position={vaiVuadoHeadquarterCoordinates}
                    onDblClick={e => fitBounds([{ latitude: e.latLng.lat(), longitude: e.latLng.lng() }])}
                    onClick={() => setSelectedMarker("headquarter_coordiantes_-3.7691711,-38.6569162")}
                    icon={{
                        url: 'assets/logos/logo-orange-and-black.webp',
                        scaledSize: {
                            height: 32,
                            width: 32
                        }
                    }}>
                    {selectedMarker === "headquarter_coordiantes_-3.7691711,-38.6569162" && <InfoWindowF
                        options={{ minWidth: '320px' }}
                        onCloseClick={() => setSelectedMarker(null)}
                        position={vaiVuadoHeadquarterCoordinates}>
                        <div
                            style={{
                                padding: '8px'
                            }}
                        >Vai Vuado Headquarter</div>
                    </InfoWindowF>}
                </MarkerF>} */}

                {route && <PolylineF
                    path={route}
                    options={{
                        strokeColor: '#FF6B00',
                        strokeOpacity: 1.75,
                        strokeWeight: '6'
                    }}
                />}

                {validPosition(origin) && <MarkerF
                    onDblClick={_ => fitBounds([origin, destination, ...route ?? []].filter(x => validPosition(x)))}
                    position={{ lat: origin.latitude, lng: origin.longitude }}
                    icon={{
                        url: '/assets/map-icons/origin_icon.png',
                        labelOrigin: {
                            x: 16,
                            y: -10
                        },
                        anchor: {
                            x: 22,
                            y: 22
                        },
                        scaledSize: {
                            width: 48,
                            height: 48,
                        },
                    }}
                    label={{
                        text: 'Origem',
                        className: 'marker_label',
                        color: 'var(--vai-vuado-color)'
                    }}
                    onDragEnd={e => {
                        let point = {
                            ...origin,
                            latitude: e.latLng.lat(),
                            longitude: e.latLng.lng()
                        }
                        setOrigin(point);
                        let { key, ...args } = point;
                        props.onOriginChanged?.(args);
                    }}
                    draggable={!props.readonly}
                />}

                {validPosition(destination) && <MarkerF
                    onDblClick={_ => fitBounds([origin, destination, ...route ?? []].filter(x => validPosition(x)))}
                    position={{ lat: destination.latitude, lng: destination.longitude }}
                    title='Destino'
                    icon={{
                        url: '/assets/map-icons/destination_icon.png',
                        labelOrigin: {
                            x: 16,
                            y: -10
                        },
                        anchor: {
                            x: 22,
                            y: 22
                        },
                        scaledSize: {
                            width: 48,
                            height: 48,
                        },
                    }}
                    label={{
                        text: 'Destino',
                        className: 'marker_label',
                        color: 'var(--vai-vuado-color)'
                    }}
                    onDragEnd={e => {
                        let point = {
                            ...destination,
                            latitude: e.latLng.lat(),
                            longitude: e.latLng.lng()
                        }
                        setDestination(point);
                        let { key, ...args } = point;
                        props.onDestinationChanged?.(args);
                    }}
                    draggable={!props.readonly}
                />}

                {props.markers && props.markers.filter(m => validPosition(m)).map(m => {
                    const { key, ...info } = m;
                    return <MarkerF
                        key={key}
                        {...info}
                        onDblClick={e => fitBounds([{ latitude: e.latLng.lat(), longitude: e.latLng.lng() }])}
                        /*onMouseOver={() => setSelectedMarker(m)}*/
                        onClick={m.onClick || (() => setSelectedMarker(key))}
                        options={{
                            optimized: true,
                            zIndex: info.zIndex
                        }}
                        label={info.label && {
                            text: info.label,
                            className: 'marker_label',
                            color: 'var(--vai-vuado-color)'
                        }}
                        icon={info.icon && {
                            url: info.icon,
                            labelOrigin: {
                                x: 16,
                                y: -12
                            },
                            anchor: {
                                x: 16,
                                y: 16
                            },
                            scaledSize: {
                                width: 32,
                                height: 32,
                            },
                        }}
                        position={{ lat: info.latitude, lng: info.longitude }}>
                        {info.infoWindowContent && selectedMarker === key && <InfoWindowF
                            options={{ minWidth: '520px' }}
                            onCloseClick={() => setSelectedMarker(null)}
                            position={{ lat: info.latitude, lng: info.longitude }}>
                            {info.infoWindowContent}
                        </InfoWindowF>}
                    </MarkerF>
                })}
            </GoogleMap>
    )
}