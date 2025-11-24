import React, { useEffect } from 'react';
import { Navigate } from 'react-router-dom';
import utils from 'utils/Utils';
import api from 'services/api';
import AuthData from 'utils/AuthData';

export default function Logout({ onLogout }) {
    const doLogout = () => {
        if (utils.getAuthData()) {
            api.post(
                '/auth/revoke-token',
                null,
                {
                    ignoreAuth: true,
                    headers: {
                        Authorization: 'Bearer ' + utils.getAuthData()?.refreshToken
                    }
                }
            ).catch(e => { });
        }
        AuthData.saveData(null);
        onLogout?.();
    }

    useEffect(() => {
        doLogout();
    }, []);

    return <Navigate to="/" replace />;
};