import { Button, Caption1, Combobox, Field, Label, ProgressBar } from "@fluentui/react-components";
import { useState, useEffect, useId, useMemo } from "react";
import utils from "../../utils/Utils";
import api from "../../services/api";
import { React } from "react";

const AsyncComboBox = (props) => {

    const [data, setData] = useState(props.data);
    const [status, setStatus] = useState("idle");
    const [errorCode, setErrorCode] = useState();

    const fetchData = async () => {
        try {
            if (!props.url)
                return;
            setStatus("loading");
            setErrorCode()
            const response = await api.get(props.url, props.requestHeader);

            const data = props.extractData(response.data.data);
            setStatus("success");
            setData(data);
        } catch (error) {
            setStatus("error");
            let message = utils.getOrFallback(() => error.response.data.message, error.message)
                + utils.getOrFallback(() => " (StatusCode " + error.response.status + ")", '');
            setErrorCode(message);
        }
    };

    useEffect(() => {
        fetchData();
    }, [props.url]);

    return (
        <>
            <Field type="combobox" {...props} >
                <Combobox
                    id="comboId"
                    onOptionSelect={props.onOptionSelect}
                    disabled={status !== "success"}>
                    {data}
                </Combobox>
                {status === 'loading' && <Label style={{
                    fontStyle: 'italic',
                    margin: '-26px 0px 0px 8px',
                    opacity: '0.7'
                }}>Carregando opções</Label>}
                {status === 'loading' && <ProgressBar style={{ marginTop: '-2px' }} />}
                {status === "error" && <Button onClick={(e) => { e.preventDefault(); fetchData(); }}>Erro ao carregar os dados. Tentar novamente</Button>}
                {errorCode && <Caption1 style={{ color: 'var(--colorPaletteDarkRedForeground2)' }}>{errorCode} </Caption1>}
            </Field>
        </>
    );
};

export default AsyncComboBox;