import {
    Controller,
    useForm,
} from "react-hook-form";
import {
    useLocation,
    useNavigate,
    useParams,
} from "react-router-dom";
import React, { useEffect, useImperativeHandle, useState } from "react";
import {
    Combobox,
    Field,
    MessageBar,
    MessageBarBody,
    MessageBarTitle,
    Option,
    OptionGroup,
    Persona,
    ProgressBar,
    Spinner,
} from "@fluentui/react-components";
import TextBox from "components/UtilsComponents/TextBox";
import utils from "utils/Utils";
import api from "services/api";

export default React.forwardRef(function NewDeliveryWindow(props, ref) {

    const { id } = props;
    const isUpdate = id !== undefined && id !== null;

    const { control, getValues, setValue, watch } = useForm({
        defaultValues: {
            deliveryWindowId: id ?? 0,
            description: '',
            courier: {
                username: '',
                name: 'Nenhum',
            },
        }
    });

    useImperativeHandle(ref, () => ({
        save: onSubmit,
    }));

    const [couriers, setCouriers] = useState(null);
    const [isLoading, setIsLoading] = useState(false);
    const [errorOnSaveMessage, setError] = useState(null);
    const [saving, setSaving] = useState(false);

    const loadDeliveryWindow = async (id) => {
        setIsLoading(true);
        try {
            const response = await api.get(`/deliveryWindows/${id}`);
            const data = response.data;

            Object.keys(data.data).forEach(key => {
                setValue(key, data.data[key]);
            });
        } catch (err) {
        }
        finally {
            setIsLoading(false);
        }
    }

    const loadCouriers = async () => {
        try {
            const params = {
                type: 'courier',
                offset: 0,
                limit: 10000,
                status: 'active',
            }
            const response = await api.get(`/users`, { params });
            setCouriers(response.data.data);
        } catch { }
    }

    const onSubmit = async () => {
        setError(null);
        setSaving(true);

        try {
            const data = getValues();
            data.courierUsername = data.courier?.username;
            let response;

            if (isUpdate)
                response = await api.patch(`/deliveryWindows/${id}`, data);
            else
                response = await api.post('/deliveryWindows', data);
            return response.data;
        }
        catch (err) {
            return { success: false, message: utils.getOrFallback(() => err.response.data.message, "Algo deu errado, tente novamente.") }

        } finally {
            setIsLoading(false);
        }
    }

    useEffect(() => {
        if (isUpdate) {
            loadDeliveryWindow(id);
        }
        loadCouriers();
    }, []);

    return (
        <div>
            {errorOnSaveMessage &&
                <div style={{ margin: '12px' }}>
                    <MessageBar intent='error'>
                        <MessageBarBody>
                            <MessageBarTitle>Algo deu errado</MessageBarTitle>
                            {errorOnSaveMessage}
                        </MessageBarBody>
                    </MessageBar>
                </div>}

            {isLoading
                ? (<Spinner />)
                : (<div style={{
                    display: 'grid',
                    gap: '6px',
                    maxWidth: '1024px',
                    marginLeft: 'auto',
                    marginRight: 'auto',
                }}>
                    <div style={{
                        display: 'grid',
                        gap: '6px'
                    }}>
                        <Controller
                            name="description"
                            control={control}
                            render={({ field }) =>
                                <TextBox
                                    {...field}
                                    required
                                    label='Descrição'
                                    validationMessage='A descrição não pode ficar em branco'
                                    placeholder='Escreva uma descrição para a rota'
                                    type='text'
                                />}
                        />
                        <div>
                            <Field label={'Entregador'}>

                                {couriers ? (
                                    <Combobox
                                        defaultSelectedOptions={[`${getValues().courier?.username ?? ''}`]}
                                        defaultValue={getValues().courier?.name ?? "Nenhum"}
                                        onOptionSelect={(_, o) => {
                                            const selectedCourier = couriers.find(c => `${c.username}` === o.optionValue);
                                            if (selectedCourier) {
                                                setValue("courier", selectedCourier);
                                            } else {
                                                setValue("courier", { username: '' });
                                            }
                                        }}
                                        type='text'>
                                        <OptionGroup>
                                            <Option key={0} value={""}>Nenhum</Option>
                                        </OptionGroup>
                                        <OptionGroup label={'Entregadores'}>
                                            {couriers.map(c => (
                                                <Option key={c.username} value={`${c.username}`} text={c.name}>
                                                    <Persona
                                                        avatar={{ color: "colorful", "aria-hidden": true }}
                                                        name={c.name}
                                                        secondaryText={c.username}
                                                    />
                                                </Option>
                                            ))}
                                        </OptionGroup>
                                    </Combobox>
                                ) : <ProgressBar />}
                            </Field>
                        </div>
                    </div>

                    {saving && <Spinner />}

                </div>)
            }
        </div>
    )
});