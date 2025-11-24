import { useState, useEffect } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";

import { Button, Field, Input, Label, Spinner } from "@fluentui/react-components";
import { ArrowCircleLeft48Regular } from "@fluentui/react-icons";

import { AppHeader } from "components/export";
import api from "services/api";
import utils from "utils/Utils";

export default function ResetPassword() {

    const [data, setData] = useState({
        username: '',
        newPassword: '',
        confirmPassword: ''
    });

    const [isLoading, setIsLoading] = useState(false);
    const [passwordErrorMessage, setPasswordErrorMessage] = useState();
    const [error, setError] = useState();
    const [success, setSuccess] = useState(false);
    const navigate = useNavigate();
    const [searchParams, _] = useSearchParams();

    const goToLoginPage = event => {
        event.preventDefault();
        navigate("/login");
    }

    const handleSubmit = async event => {
        event.preventDefault();
        setIsLoading(true);
        setError();
        try {
            if (data.newPassword != data.confirmPassword) {
                setPasswordErrorMessage("As senhas não coincidem");
                return;
            }

            let response = await api.post('/users/reset-password', {
                ...data
            });
            setSuccess(response.data.message);
            if (!response.data.success) {
                throw new Error(response.data.message);
            }
        } catch (err) {
            setError(utils.getOrFallback(() => err.response.data.message, "Não foi possível processar a sua solicitação"));
        }
        finally {
            setIsLoading(false);
        }
    }

    const updateData = (value, field) => {
        setData(prevData => ({
            ...prevData,
            [field]: value
        }));
        setPasswordErrorMessage("")
    };

    useEffect(() => {
        document.title = "Redefinir senha | Vai Vuado";
        var token = searchParams.get("token");
        var username = searchParams.get("username") ?? '';
        updateData(username, 'username');
        if (!token) {
            navigate("/login");
        }
        else {
            updateData(token, 'token');
        }
    }, []);

    return (
        <div style={{
            height: '100vh',
            display: 'grid',
            gridTemplateRows: 'auto 1fr',
        }}>
            <AppHeader showMenu={false}>
                <div
                    style={{
                        display: 'flex',
                        flexFlow: 'column',
                        height: '100%',
                        alignItems: 'center',
                        justifyContent: 'center'
                    }}
                >
                    <img style={{
                        cursor: 'pointer'
                    }}
                        onClick={(event) => {
                            if (event.ctrlKey) {
                                window.open("/login", '_blank', 'rel=noopener noreferrer')
                            } else {
                                navigate("/login")
                            }
                        }}
                        src='/assets/logos/logo-text-white-and-black.png'
                        alt='Vai Vuado logotipo'
                        height={40}
                    />
                </div>
            </AppHeader >
            {
                success ? (
                    <div style={{
                        display: 'grid',
                        rowGap: '18px',
                        padding: '0px 18px',
                        maxWidth: '380px',
                        margin: 'auto',
                        alignSelf: 'center',
                        justifyContent: 'center'
                    }}>
                        <Label size="large">{success}</Label>
                        <Button appearance='transparent' onClick={goToLoginPage} icon={<ArrowCircleLeft48Regular />}>Fazer login</Button>
                    </div>
                ) : (
                    <form style={{
                        display: 'grid',
                        rowGap: '18px',
                        padding: '0px 18px',
                        maxWidth: '380px',
                        margin: 'auto',
                        alignSelf: 'center',
                        justifyContent: 'center'
                    }} onSubmit={(handleSubmit)}>
                        <Label size='large' weight='semibold'>Alteração de senha</Label>
                        <Label>Digite o seu usuário da sua conta da Vai Vuado</Label>
                        <Field label="Usuário" required>
                            <Input value={data.username} disabled={isLoading} onChange={e => updateData(e.target.value, 'username')}
                                placeholder='Digite seu usuário'></Input>
                        </Field>

                        <Field validationMessage={passwordErrorMessage} label="Nova senha" required>
                            <Input disabled={isLoading} type="password" onChange={e => updateData(e.target.value, 'newPassword')}
                                placeholder='Digite sua nova senha'></Input>
                        </Field>

                        <Field validationMessage={passwordErrorMessage} label="Confirme a nova senha" required>
                            <Input disabled={isLoading} type="password" onChange={e => updateData(e.target.value, 'confirmPassword')}
                                placeholder='Repita sua nova senha'></Input>
                        </Field>

                        <Button disabled={isLoading} type='submit' appearance='primary'>Redefinir senha</Button>
                        {!isLoading && error && <div className="error-message">{error}</div>}
                        {isLoading && <Spinner />}
                    </form>
                )
            }
        </div>
    )
}