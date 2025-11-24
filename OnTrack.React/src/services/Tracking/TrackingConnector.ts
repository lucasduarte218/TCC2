import * as signalR from "@microsoft/signalr";
import AuthData from "../../utils/AuthData";
import * as api from "./../api";
import utils from "../../utils/Utils";

const URL = process.env.REACT_APP_API_URL + "/api/v1/tracking";
const SIGNALR_KEEP_ALIVE_INTERVAL_IN_MILISECONDS = 120 * 1000; // 2 minutes
const SERVER_TIMEOUT_IN_MILESECONDS = 240 * 1000; // 4 minutes

declare module 'axios' {
    interface AxiosRequestConfig {
        ignoreAuth?: boolean;
    }
}

class Position {
    constructor(public latitude: number, public longitude: number, public date: Date, public user: User) { }
}

class User {
    constructor(public username: string, public name: string) { }
}

class TrackingConnector {
    private connection: signalR.HubConnection;
    private needToUpdateToken: boolean = false;

    public onPositionUpdate: (onPositionUpdate: (position: Position) => void) => void;
    public onStateChanged: (onStateChanged: (state: signalR.HubConnectionState) => void) => void;

    constructor() {
        this.connection = new signalR.HubConnectionBuilder()
            .withUrl(URL, {
                accessTokenFactory: async () => {

                    if (this.needToUpdateToken) {
                        try {
                            await this.refreshToken();
                            this.needToUpdateToken = false;
                        } catch { }
                    }

                    const data: AuthData | null = AuthData.loadData();
                    if (data) {
                        return data.accessToken;
                    }
                    return "";
                }
            })
            .withKeepAliveInterval(SIGNALR_KEEP_ALIVE_INTERVAL_IN_MILISECONDS)
            .withAutomaticReconnect([5 * 1000, 15 * 1000, 30 * 1000])
            .configureLogging(signalR.LogLevel.None)
            .build();

        this.connection.serverTimeoutInMilliseconds = SERVER_TIMEOUT_IN_MILESECONDS;

        this.onPositionUpdate = (onPositionUpdate) => this.connection.on("OnPositionUpdate", position => onPositionUpdate(position));
        this.onStateChanged = (onStateChanged) => {
            this.connection.onclose(e => onStateChanged(this.connection.state));
            this.connection.onreconnected(_ => onStateChanged(this.connection.state));
            this.connection.onreconnecting(e => onStateChanged(this.connection.state));
        }

        this.connection.onreconnecting(_ => this.needToUpdateToken = true);
        this.connection.onreconnected(_ => this.needToUpdateToken = false);
    }

    get state(): signalR.HubConnectionState {
        return this.connection.state;
    }

    public async connect(): Promise<void> {
        try {
            return await this.connection.start();
        }
        catch (error: any) {
            if (this.isUnauthorizedError(error?.message ?? "")) {
                let tokenUpdated = await this.refreshToken();
                if (tokenUpdated) {
                    return await this.connection.start();
                }
            }
        }
    }

    public disconnect() {
        this.connection.stop();
    }

    private async refreshToken(): Promise<boolean> {
        try {
            const authData: AuthData | null = AuthData.loadData();

            if (authData) {
                const refreshResponse = await api.default.post(
                    '/api/auth/refresh-token',
                    null,
                    {
                        ignoreAuth: true,
                        headers: {
                            Authorization: 'Bearer ' + authData.refreshToken
                        }
                    }
                );
                utils.saveAuthData(refreshResponse.data.data);
                return true;
            }

        } catch (error: any) {
            if (error.response && error.response.status === 400) {
                utils.saveAuthData(null);
            }
        }
        return false;
    }


    private isUnauthorizedError(message: string): boolean {
        return (message + "").includes("Status code '401'");
    }
}
export default TrackingConnector