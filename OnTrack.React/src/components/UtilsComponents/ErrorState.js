import { Body1, Subtitle1 } from '@fluentui/react-components';
import utils from '../../utils/Utils';

export default function ErrorState({ error, errorCode, message: title, subtitle }) {

    const ErrorComponent = ({ message, subtitle, url }) => (
        <div
            style={{
                display: 'flex',
                flexDirection: 'column',
                alignItems: 'center',
                textAlign: 'center',
                justifyContent: 'center',
                height: 'calc(100% - 30px)',
                padding: '15px',
                gap: '6px'
            }}>
            <img style={{
                width: '75%',
                maxWidth: '400px',
                maxHeight: '80%'
            }}
                src={url}
                alt='Ilustração de erro' />
            <Subtitle1 align='center'>{message}</Subtitle1>
            <Body1 align='center'>{subtitle}</Body1>
        </div>
    );

    const getTitleMessage = (errorStatus) => {
        switch (errorStatus) {
            case "ERR_NETWORK": return "Erro de Conexão";
            case "ECONNABORTED": return "Tempo limite excedido";
            case "401": return "Acesso não autorizado";
            case "403": return "Acesso negado";
            case "404": return "Recurso não encontrado";
            case "408": return "Tempo limite excedido";
            case "500": return "Erro interno do servidor";
            case "504": return "Tempo limite excedido";
            default: return "Algo deu errado";
        }
    }

    const getSubtitleMessage = (errorStatus) => {
        switch (errorStatus) {
            case "ERR_NETWORK": return "Não foi possível estabelecer uma conexão com a internet. Verifique sua conexão e tente novamente.";
            case "ECONNABORTED": return "O servidor demorou muito para responder. Isso pode ocorrer devido a uma conexão lenta ou instável. Por favor, tente novamente mais tarde.";
            case "401": return "Sua sessão expirou ou suas credenciais não são válidas. Por favor, faça login novamente para acessar este recurso.";
            case "403": return "Você não tem permissão para acessar este recurso. Por favor, contate o administrador do sistema para obter acesso.";
            case "404": return "O item que você está procurando não pôde ser encontrado. Verifique se a URL está correta e tente novamente.";
            case "500": return "Houve um erro interno no servidor. Por favor, tente novamente mais tarde.";
            case "504": return "O servidor demorou muito para responder. Isso pode ocorrer devido a uma conexão lenta ou instável. Por favor, tente novamente mais tarde.";
            default: return "Ocorreu um erro. Por favor, tente novamente mais tarde.";
        }
    }


    const getImageUrl = (errorStatus) => {
        switch (errorStatus) {
            case "ERR_NETWORK": return "/assets/illustrations/error-connection-illustration.svg";
            case "ECONNABORTED": return "/assets/illustrations/error-504-illustration.svg";
            case "empty": return "/assets/illustrations/empty-state-illustration.svg"
            case "401": return "/assets/illustrations/error-401-illustration.svg";
            case "403": return "/assets/illustrations/error-403-illustration.svg";
            case "404": return "/assets/illustrations/error-404-illustration.svg";
            case "500": return "/assets/illustrations/error-500-illustration.svg";
            case "504": return "/assets/illustrations/error-504-illustration.svg";
            default: return "/assets/illustrations/error-404-illustration-2.svg";
        }
    };



    const errorStatus = errorCode ?? utils.getOrFallback(() => error.response.status, error?.code);

    const selectedTitle = title || utils.getOrFallback(() => error.response.data.message, getTitleMessage(`${errorStatus}`));
    const selectedSubtitle = subtitle || getSubtitleMessage(`${errorStatus}`) || (error && error.response && error.response.data && error.response.data.message);
    const selectedImage = getImageUrl(`${errorStatus}`);

    return <ErrorComponent message={selectedTitle}
        url={selectedImage}
        subtitle={selectedSubtitle} />
}