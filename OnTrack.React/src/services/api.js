import axios from "axios";
import utils from "../utils/Utils";
const version = 'v1';

const api = axios.create({
    baseURL: process.env.REACT_APP_API_URL + `/api/${version}`
});

function isTokenExpired(expiresAt, leewaySeconds = 30) {
    const expirationTime = new Date(expiresAt).getTime();
    return expirationTime - leewaySeconds * 1000 <= Date.now();
}

api.interceptors.request.use(async function (config) {
    const token = utils.getAuthData();

    // Aplica autenticação, exceto se ignoreAuth estiver true
    if (!config.ignoreAuth && token) {
        // Verifica se o token expirou
        if (isTokenExpired(token.expiresAt)) {
            if (!window.__refreshPromise__) {
                window.__refreshPromise__ = api.post('/auth/refresh-token',
                    { refreshToken: token.refreshToken },
                    { ignoreAuth: true }
                )
                    .then(response => {
                        const newToken = response.data.data;
                        utils.saveAuthData(newToken);
                        return newToken;
                    })
                    .catch(error => {
                        utils.saveAuthData(null);
                        throw error;
                    })
                    .finally(() => {
                        window.__refreshPromise__ = null;
                    });
            }

            const refreshedToken = await window.__refreshPromise__;
            config.headers.Authorization = 'Bearer ' + refreshedToken.accessToken;
        } else {
            config.headers.Authorization = 'Bearer ' + token.accessToken;
        }
    }

    // Aplica cache busting se necessário
    if (config.method === "get") {
        const cache_busting = utils.getData("use_cache_busting", localStorage);
        if (cache_busting && new Date(cache_busting.expires) > Date.now()) {
            config.params = {
                ...config.params,
                timestamp: Date.now()
            };
        }
    }

    return config;
});

// Interceptor de resposta
api.interceptors.response.use(
    function (response) {
        const excludeUrls = ["/auth", "/auth/refresh-token", "/auth/revoke-token"];
        const methods = ["post", "put", "patch", "delete"];
        const statuses = [200, 201];

        if (
            methods.includes(response.config.method) &&
            statuses.includes(response.status) &&
            !excludeUrls.some(url => response.config.url.endsWith(url))
        ) {
            const date = new Date();
            utils.saveData("use_cache_busting", {
                expires: new Date(date.getTime() + 2 * 60000),
            }, localStorage);
        }

        return response;
    },
    async function (error) {
        const authData = utils.getAuthData();
        const originalRequest = error.config;

        const isInvalidToken = (
            error.response &&
            error.response.status === 401 &&
            error.response.data?.reason === "invalid_token" &&
            authData &&
            !originalRequest._retry
        );

        if (isInvalidToken) {
            originalRequest._retry = true;

            if (!window.__refreshPromise__) {
                window.__refreshPromise__ = api.post('/auth/refresh-token',
                    { refreshToken: authData.refreshToken },
                    { ignoreAuth: true }
                )
                    .then(response => {
                        const newToken = response.data.data;
                        utils.saveAuthData(newToken);
                        return newToken;
                    })
                    .catch(error => {
                        utils.saveAuthData(null);
                        throw error;
                    })
                    .finally(() => {
                        window.__refreshPromise__ = null;
                    });
            }

            const refreshedToken = await window.__refreshPromise__;
            originalRequest.headers.Authorization = 'Bearer ' + refreshedToken.accessToken;
            return api(originalRequest);
        }

        return Promise.reject(error);
    }
);

export default api;
