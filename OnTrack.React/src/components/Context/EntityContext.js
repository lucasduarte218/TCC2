import React, {
    createContext,
    useContext,
    useState,
} from 'react';
import api from 'services/api';
import { useEffectSkipInitial } from 'services/hooks/useEffectSkipInitial';
import utils from 'utils/Utils';

const EntityContext = createContext();

export const EntityProvider = ({ endpoint, children, pageKeyOptions }) => {

    const defaultQueryOptions = {
        currentPage: 1,
        limit: 25,
        search: '',
        sortOptions: {
            sortColumn: null,
            sortDirection: 'ascending',
        },
    };

    const persistedOptions = { ...defaultQueryOptions, ...utils.getData(pageKeyOptions ?? '_generic', localStorage) }

    const [queryOptions, setQueryOptions] = useState(persistedOptions);
    const [items, setItems] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [totalItems, setTotalItems] = useState(0);

    const updateQueryOptions = (updates) => {
        setQueryOptions((prev) => {
            const updatedOptions = {
                ...prev,
                ...updates,
                currentPage: updates.hasOwnProperty('currentPage') ? updates.currentPage : 1
            };
            const { limit, sortOptions, currentPage, ...others } = updatedOptions;
            utils.saveData(pageKeyOptions ?? '_generic', { ...others, limit, sortOptions }, localStorage);
            return updatedOptions;
        });
    };

    const fetchItems = async () => {
        setLoading(true);
        const { currentPage, limit, search, sortOptions, ...others } = queryOptions;

        try {

            const response = await api.get(endpoint, {
                params: {
                    ...others,
                    limit: limit ?? 25,
                    offset: ((currentPage ?? 1) - 1) * limit,
                    queryTerm: search,
                    sortBy: sortOptions.sortColumn,
                    sortDirection: sortOptions.sortDirection,
                },
            });

            setItems(response.data.data);
            setTotalItems(response.data.totalItems);
        } catch (error) {
            setError(error);
        } finally {
            setLoading(false);
        }
    };

    const deleteItem = async (selector, id) => {
        await api.delete(`${endpoint}/${id}`);
        setItems(prev => prev.filter(i => selector(i) !== id));
        setTotalItems(i => i - 1);
    }

    useEffectSkipInitial(() => {
        fetchItems();
    }, [queryOptions]);

    return (
        <EntityContext.Provider
            value={{
                items,
                fetchItems,
                totalItems,
                queryOptions,
                updateQueryOptions,
                loading,
                error,
                deleteItem,
            }}
        >
            {children}
        </EntityContext.Provider>
    );
};

export const useEntity = () => {
    const context = useContext(EntityContext);
    if (!context) {
        throw new Error('useEntity must be used within an EntityProvider');
    }
    return context;
};
