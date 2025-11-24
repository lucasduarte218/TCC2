import { useState } from 'react';
import { useNavigate } from "react-router-dom";

import {
    Button,
    Field,
    Input,
    Label,
    Spinner,
} from '@fluentui/react-components'

import { AppHeader } from 'components/export'

import { ArrowCircleLeft48Regular } from "@fluentui/react-icons";

import api from 'services/api';
import utils from 'utils/Utils';

export default function RequestPasswordResetPage() {
    const [isLoading, setIsLoading] = useState(false);
    const [canSubmit, setCanSubmit] = useState(false);
    const [username, setUserName] = useState("");
    const [error, setError] = useState();
    const [usernameMessageError, setUsernameMessageError] = useState("")
    const [successMessage, setSuccessMessage] = useState(false);

    const navigate = useNavigate();

    const usernameChanged = args => {
        setUserName(args)
        setUsernameMessageError(args ? "" : "O usuário não pode ficar em branco");
        setCanSubmit(args ? true : false);
    }

    const handleSubmit = async e => {
        e.preventDefault();
        setIsLoading(true);
        try {
            let response = await api.post('/users/request-reset-password', {
                "username": username
            });
            setSuccessMessage(response.data.message)
        } catch (err) {
            setError(utils.getOrFallback(() => err.response.data.message, "Não foi possível processar a sua solicitação"));
        }
        finally {
            setIsLoading(false);
        }

    }

    const goToLoginPage = e => {
        e.preventDefault();
        navigate("/login");
    }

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
            <form onSubmit={(handleSubmit)}
                style={{
                    display: 'grid',
                    rowGap: '18px',
                    padding: '0px 18px',
                    maxWidth: '380px',
                    margin: 'auto',
                    alignSelf: 'center',
                    justifyContent: 'center'
                }}>
                {successMessage
                    ? <Label>{successMessage}</Label>
                    : (
                        <div style={{
                            display: 'grid',
                            gap: '6px',
                        }}>
                            <Label size='large' weight='semibold'>Redefinição de senha</Label>
                            <Label>Digite o endereço de e-mail associado a sua conta da Vai Vuado</Label>
                            <Field label="Usuário" validationMessage={usernameMessageError}>
                                <Input disabled={isLoading} onChange={e => usernameChanged(e.target.value)}
                                    placeholder='Digite seu usuário'></Input>
                            </Field>
                            <Field validationMessage={error}>
                                <Button disabled={isLoading || !canSubmit} type='submit' appearance='primary'>Redefinir senha</Button>
                            </Field>
                            {isLoading && <Spinner />}
                        </div>
                    )}
                <Button appearance='transparent' onClick={goToLoginPage} icon={<ArrowCircleLeft48Regular />}>Voltar para página de login</Button>
            </form>
        </div >
    )
}