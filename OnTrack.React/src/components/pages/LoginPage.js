import {
    React,
    useState,
    useEffect
} from 'react';
import { useNavigate } from 'react-router-dom';

import {
    Button,
    Input,
    Field,
    ProgressBar,
    Checkbox,
    Link,
    Card,
    CardPreview,
    Caption1
} from "@fluentui/react-components";

import api from "services/api";
import utils from 'utils/Utils';
import 'styles/LoginPage.css';
import usePageTitle from 'services/hooks/UsePageTitle';

export default function LoginPage({ onLoginSuccess }) {

    usePageTitle('Login');

    const navigate = useNavigate();

    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [usernameMessageError, setUsernameMessageError] = useState("")
    const [passwordMessageError, setPasswordMessageError] = useState("")
    const [error, setError] = useState();
    const [loading, setLoading] = useState();
    const [keepConnected, setKeepConnected] = useState(true);

    const saveKeepConnected = e => {
        setKeepConnected(e)
    }

    const handleSubmit = async e => {
        e.preventDefault();

        if (username.trim() === '') {
            setUsernameMessageError("O usuário não pode ficar em branco")
            return;
        }

        if (password.trim() === '') {
            setPasswordMessageError("A senha não pode ficar em branco")
            return;
        }

        setError(null)
        setLoading(true);
        try {
            const response = await api.post(
                "/auth/login",
                { username, password },
                { ignoreAuth: true }
            );
            utils.saveAuthData(response.data.data);
            onLoginSuccess?.(response.data.data);

        } catch (err) {
            setError(utils.getOrFallback(() => err.response.data.message, 'Não foi possível se conectar ao servidor'));
        }
        finally {
            setLoading(false)
        }
    };

    const usernameChanged = args => {
        setUsername(args)
        setUsernameMessageError(args ? "" : "O usuário não pode ficar em branco");
    }

    const passwordChanged = args => {
        setPassword(args)
        setPasswordMessageError(args ? "" : "A senha não pode ficar em branco");
    }

    useEffect(() => {
        var data = utils.getAuthData();
        if (data != null && data != undefined) {
            navigate("/");
        }
    }, []);

    return (<div style={{
        width: '100vw',
        height: '100vh',
        background: 'var(--colorBrandBackground2)',
        alignItems: 'center',
        display: 'flex',
        justifyContent: 'center'
    }}>
        <Card appearance='filled-alternative'
            style={{
                borderRadius: '12px',
                alignSelf: 'center',
                width: '80%',
                maxWidth: '500px'
            }}>
            <form onSubmit={(loading ? null : handleSubmit)}
                style={{
                    display: 'grid',
                    gap: '6px',
                    padding: '12px 12px 32px 12px',
                }}>
                <img
                    src={utils.isDarkMode() ? "/assets/logos/logo-text-orange-and-white.png" : "/assets/logos/logo-text-orange-and-black.png"}
                    width={'1181'}
                    height={'325'}
                    style={{
                        marginLeft: 'auto',
                        marginRight: 'auto',
                        width: '50%',
                        height: '100%'
                    }}
                    alt="vai vuado logotipo" />
                <Field label="Usuário" validationMessage={usernameMessageError}>
                    <Input onChange={e => usernameChanged(e.target.value)} type='text' placeholder='exemplo@vaivuado.com.br' />
                </Field>
                <Field label="Senha" validationMessage={passwordMessageError}>
                    <Input onChange={e => passwordChanged(e.target.value)} type='password' placeholder='Digite sua senha'></Input>
                </Field>
                <Checkbox disabled checked={keepConnected} onChange={(_, args) => saveKeepConnected(args.checked)} label='Manter conectado'></Checkbox>
                <Button disabled={loading} type="submit" appearance="primary">Login</Button>
                {loading && <ProgressBar />}
                {error && <div
                    style={{
                        color: 'var(--colorPaletteCranberryBorderActive)'
                    }}>
                    {error}
                </div>
                }
                <div style={{
                    display: 'flex',
                    justifyContent: 'space-between'
                }}>
                    <Link href="/request-password-reset" onClick={(_) => navigate('/request-password-reset')}>Esqueci minha senha</Link>
                    <Link href="/privacy" onClick={(_) => navigate('/privacy')} >Privacidade</Link>
                </div>
            </form>
            <CardPreview
                style={{
                    padding: '12px'
                }}>
                <div
                    style={{
                        display: 'flex',
                        justifyContent: 'center',

                    }}>
                    <Caption1
                        style={{
                            opacity: '0.4',
                            textAlign: 'center'
                        }}>
                        Desenvolvido por LL Valley Software • {new Date().getFullYear()}
                    </Caption1>
                </div>
            </CardPreview>
        </Card>
    </div>
    );
}
