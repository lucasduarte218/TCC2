import utils from "./Utils";

class ErrorHandler {
    static getTitleMessage(errorStatus: string): string {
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

    static getSubtitleMessage(errorStatus: string): string {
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

    static getImageUrl(errorStatus: string): string {
        switch (errorStatus) {
            case "ERR_NETWORK": return "/assets/illustrations/error-connection-illustration.svg";
            case "ECONNABORTED": return "/assets/illustrations/error-504-illustration.svg";
            case "empty": return "/assets/illustrations/empty-state-illustration.svg";
            case "401": return "/assets/illustrations/error-401-illustration.svg";
            case "403": return "/assets/illustrations/error-403-illustration.svg";
            case "404": return "/assets/illustrations/error-404-illustration.svg";
            case "500": return "/assets/illustrations/error-500-illustration.svg";
            case "504": return "/assets/illustrations/error-504-illustration.svg";
            default: return "/assets/illustrations/error-404-illustration-2.svg";
        }
    }

    static getErrorDetails(error: any, title?: string, subtitle?: string) {
        const errorStatus: any = error?.code ?? utils.getOrFallback(() => error.response?.status, error?.code);

        const selectedTitle = title || utils.getOrFallback(() => error.response?.data?.message, this.getTitleMessage(`${errorStatus}`));
        const selectedSubtitle = subtitle || this.getSubtitleMessage(`${errorStatus}`) || error?.response?.data?.message;
        const selectedImage = this.getImageUrl(`${errorStatus}`);

        return {
            title: selectedTitle,
            subtitle: selectedSubtitle,
            imageUrl: selectedImage
        };
    }
}

export default ErrorHandler;