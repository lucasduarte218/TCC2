import {
    Button,
    Popover,
    PopoverSurface,
    PopoverTrigger,
    Spinner,
} from "@fluentui/react-components";
import { ErrorState } from "components/export";
import { useEffect, useRef, useState } from "react";

import api from "services/api";

export default function InfoCardHover({
    loadingPlaceholder,
    id,
    endPoint,
    loadDelay,
    dataMapper,
    children }) {

    const [data, setData] = useState(null);
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(false);
    const [pendingLoad, setPendingLoad] = useState(false);
    const abortControllerRef = useRef(null);

    useEffect(() => {
        if (pendingLoad && !data) {
            setLoading(true);
            setError(null);
            const timer = setTimeout(() => {
                handleLoadData();
            }, loadDelay || 300);

            return () => {
                setLoading(false);
                clearTimeout(timer);
            }
        }
    }, [pendingLoad]);

    const handleLoadData = async () => {
        abortControllerRef.current = new AbortController();
        setLoading(true);
        setError(null);
        try {
            const response = await api.get(`${endPoint}/${id}`, {
                signal: abortControllerRef.current.signal,
            });
            setData(response.data);
        } catch (err) {
            if (err.name !== "CanceledError") {
                setError(err);
            }
        } finally {
            setLoading(false);
        }
    };


    return (
        <div>
            <Popover
                trapFocus
                openOnHover
                withArrow={true}
                positioning={"before-top"}
                onOpenChange={(_, eventData) => {
                    if (eventData.open) {
                        setPendingLoad(true);
                    } else {
                        setPendingLoad(false);
                        if (loading && abortControllerRef.current) {
                            abortControllerRef.current.abort();
                            abortControllerRef.current = null;
                        }
                    }
                }}

            >
                <PopoverTrigger disableButtonEnhancement>
                    <div style={{
                        display: "flex",
                        cursor: "pointer",
                    }}>
                        {children}
                    </div>
                </PopoverTrigger>
                <PopoverSurface
                    tabIndex={-1}
                    style={{
                        padding: "0px",
                        maxWidth: "300px",
                    }}>
                    <div>
                        {loading && (
                            loadingPlaceholder ? (
                                loadingPlaceholder()
                            ) : (
                                <div style={{ padding: "12px" }}>
                                    <Spinner size="extra-large" />
                                </div>
                            )
                        )}

                        {error && <ErrorState error={error} />}

                        {data && dataMapper(data)}
                    </div>
                </PopoverSurface>
            </Popover>
        </div >
    );
}