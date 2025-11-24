import { useState, useEffect } from 'react';
import utils from 'utils/Utils';

function useUpdateListener() {
    const [updateAvailable, setUpdateAvailable] = useState(utils.getData("UpdateAvailable", localStorage) ?? false);

    useEffect(() => {
        function handleUpdate() {
            setUpdateAvailable(true);
        }
        document.addEventListener('UpdateAvailable', handleUpdate);

        return () => document.removeEventListener('UpdateAvailable', handleUpdate);
    }, []);

    return updateAvailable;
}

export default useUpdateListener;
