import { useContext, useEffect, useState } from "react";
import {
    Button,
    Caption2,
    Card,
    CardFooter,
    CardHeader,
    Tab,
    TabList
} from "@fluentui/react-components";
import * as signalR from "@microsoft/signalr";
import TrackingConnector from "services/Tracking/TrackingConnector";
import { ArrowClockwise16Regular } from "@fluentui/react-icons";

export default function TrackingComponetCard({ ...props }) {

    const tabOptions = Object.freeze({
        ORDERS: 0,
        DELIVERY_WINDOWS: 1,
        COURIERS: 2
    });

    const connStateDicMap = {
        [signalR.HubConnectionState.Disconnected]: "Desconectado",
        [signalR.HubConnectionState.Connecting]: "Conectando",
        [signalR.HubConnectionState.Connected]: "Conectado",
        [signalR.HubConnectionState.Disconnecting]: "Desconectando",
        [signalR.HubConnectionState.Reconnecting]: "Reconectando"
    };

    const connStateColorKey = {
        [signalR.HubConnectionState.Disconnected]: "colorStatusDangerForeground1",
        [signalR.HubConnectionState.Connecting]: "colorStatusWarningForeground1",
        [signalR.HubConnectionState.Connected]: "colorStatusSuccessForeground1",
        [signalR.HubConnectionState.Disconnecting]: "colorStatusWarningForeground2",
        [signalR.HubConnectionState.Reconnecting]: "colorStatusWarningForeground3"
    }

    const [connector, setConnector] = useState();
    const [selectedTab, setSelectedTab] = useState(tabOptions.ORDERS);
    const [connectionState, setConnectionState] = useState();

    const connect = async (connection) => {
        try {
            setConnector(connection);
            connection.onStateChanged(state => setConnectionState(state));
            connection.onPositionUpdate(position => {
                console.log(position);
            });
            let conn = connection.connect();
            setConnectionState(connection.state);
            await conn;
        }
        catch { }
        finally {
            setConnectionState(connection?.state ?? signalR.HubConnectionState.Disconnected);
        }
    }

    const disconnect = (conn) => conn.disconnect();

    useEffect(() => {
        const connection = new TrackingConnector();
        connect(connection);
        return () => disconnect(connection);
    }, []);

    return (<Card appearance='filled-alternative'
        style={{
            position: "sticky",
            top: 0,
            zIndex: 1
        }}>
        <CardHeader
            /* action={<HeaderActions selectedTab={selectedTab} />} */
            header={<>
                <TabList onTabSelect={(_, data) => setSelectedTab(data.value)}
                    selectedValue={selectedTab}>
                    <Tab value={tabOptions.ORDERS}>Entregas</Tab>
                    <Tab value={tabOptions.DELIVERY_WINDOWS}>Rotas</Tab>
                    <Tab value={tabOptions.COURIERS}>Entregadores</Tab>
                </TabList>
            </>}>
        </CardHeader>
        <CardFooter action={connectionState === signalR.HubConnectionState.Disconnected &&
            <Button size="small" onClick={_ => connect(connector)} appearance="subtle" icon={<ArrowClockwise16Regular />} />}>
            <Caption2>Status da conexão com servidor: <b style={{
                color: `var(--${connStateColorKey[connectionState]})`
            }}>{connStateDicMap[connectionState]}</b> </Caption2>
        </CardFooter>
    </Card>)
}