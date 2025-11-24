import React, { createContext, useState, useContext, useEffect } from 'react';
import api from 'services/api';

const OrderDetailsContext = createContext();

export const OrderDetailsProvider = ({ children }) => {
    const [orderId, setOrderId] = useState(null);
    const [order, setOrder] = useState(null);
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(false);
    const [abortController, setAbortController] = useState(null);

    const fetchOrderDetails = async (id) => {
        const controller = new AbortController();
        setAbortController(controller);
        try {
            setLoading(true);
            setOrder(null);
            setError(null);
            const response = await api.get(`/orders/${id}`, {
                signal: controller.signal,
            });
            setOrder(response.data.data);
        } catch (err) {
            if (err.name !== 'CanceledError') {
                setError(err);
            }
        } finally {
            setLoading(false);
            setAbortController(null);
        }
    };

    const updateOrderId = (id) => {
        if (id !== orderId) {
            if (abortController) {
                abortController.abort();
            }
            setOrderId(id);
            fetchOrderDetails(id);
        }
    };

    const cancel = () => abortController?.abort();

    useEffect(() => {
        if (orderId) {
            fetchOrderDetails(orderId);
        } else {
            setOrder(null);
        }

        return () => {
            if (abortController) {
                abortController.abort();
            }
        };
    }, [orderId]);


    return (
        <OrderDetailsContext.Provider
            value={{
                order,
                error,
                loading,
                setOrderId: updateOrderId,
                cancel,
            }}
        >
            {children}
        </OrderDetailsContext.Provider>
    );
};

export const useOrderDetails = () => {
    const context = useContext(OrderDetailsContext);
    if (!context) {
        throw new Error('useOrderDetails must be used within an OrderDetailsProvider');
    }
    return context;
};
