// store.js
import { configureStore } from '@reduxjs/toolkit';
import priceReducer from 'services/slices/PriceSlice'
import DeliveryWindowManagerReducer from 'services/slices/deliveryWindowManagementSlice';

export const store = configureStore({
    reducer: {
        prices: priceReducer,
        deliveryWindowManager: DeliveryWindowManagerReducer
    }
});
