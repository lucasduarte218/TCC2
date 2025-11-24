import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

import { Label, Spinner } from "@fluentui/react-components";

import utils from "utils/Utils";
import api from "services/api";

export default function LoadingPage(props) {

    const navigate = useNavigate();
    const [message, setMessage] = useState();

    const getUserInfo = async () => {
        if (props.token?.username == null) {
            navigate("/logout");
            return;
        }
        var data = utils.getUserDataFromCache();
        if (!data || data?.username != props.token.username) {
            try {
                data = (await api.get('/users/' + props.token.username)).data.data;
                utils.saveUserDataOnCache(data);
                props.onCacheUpdated(data);

            }
            catch (err) {
                setMessage("Não foi possível carregar o seu perfil");
                return;
            }
        }
        navigate('/home');
    }

    useEffect(() => {
        getUserInfo();
    }, []);

    return (
        <div style={{
            height: '100vh',
            display: 'grid',
            gridTemplateRows: '1fr'
        }}>
            {message && <Label>{message}</Label>}
            <Spinner label='Aguarde' labelPosition="below" />
        </div>
    )
}
