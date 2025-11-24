// priceSlice.js
import { createSlice } from '@reduxjs/toolkit';

const initialState = {
    prices: [] // Estado inicial vazio
};

const priceSlice = createSlice({
    name: 'prices',
    initialState,
    reducers: {
        addPriceRange: (state) => {
            const lastPriceRange = state.prices[state.prices.length - 1];
            const newId = state.prices.length > 0 ? state.prices[state.prices.length - 1].id + 1 : 0;
            const newEndInMeters = lastPriceRange ? lastPriceRange.endInMeters + 5000 : 5000;
            const newPrice = lastPriceRange ? lastPriceRange.price + 10 : 10;
            state.prices.push({ id: newId, endInMeters: newEndInMeters, price: newPrice });
        },
        removePriceRange: (state, action) => {
            state.prices = state.prices.filter(p => p.id !== action.payload);
        },
        updateKm: (state, action) => {
            const { id, km } = action.payload;
            const price = state.prices.find(p => p.id === id);
            if (price) {
                price.endInMeters = km * 1000;
            }
        },
        updatePrice: (state, action) => {
            const { id, price } = action.payload;
            const priceRange = state.prices.find(p => p.id === id);
            if (priceRange) {
                priceRange.price = parseFloat(price);
            }
        },
        setPrices: (state, action) => {
            state.prices = action.payload;
        }
    }
});

export const { addPriceRange, removePriceRange, updateKm, updatePrice, setPrices } = priceSlice.actions;
export default priceSlice.reducer;
