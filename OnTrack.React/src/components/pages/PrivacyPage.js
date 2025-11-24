import { AppHeader } from 'components/export'
import { useNavigate } from 'react-router-dom'

export default function PrivacyPolice() {

    const navigate = useNavigate();

    return (
        <div>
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
                    <img
                        style={{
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
            </AppHeader>
            <div style={{
                textAlign: 'justify',
                padding: '0px 12px 24px 12px',
                height: 'calc(100vh - var(--app-header-height) - 24px)',
                overflowY: 'auto'
            }}>
                <div style={{
                    maxWidth: '640px',
                    marginLeft: 'auto',
                    marginRight: 'auto',
                }}>
                    <h1>Política de Privacidade</h1>
                    Caro usuário,
                    <br />
                    <br />
                    Agradecemos por utilizar o serviço Vai Vuado. Sua privacidade é uma prioridade para nós e estamos empenhados em proteger os seus dados pessoais. Esta Política de Privacidade descreve como coletamos, usamos, armazenamos e protegemos as informações fornecidas por você ao utilizar nosso serviço. Por favor, leia atentamente as informações a seguir.
                    <br />
                    <h2>Informações coletadas:</h2>
                    Ao criar um usuário no Vai Vuado, solicitamos algumas informações pessoais, incluindo seu nome, endereço de e-mail e endereço físico. Esses dados são necessários para a prestação do serviço e para facilitar a sua interação conosco. Além disso, podemos coletar informações adicionais relacionadas ao seu uso do serviço, como preferências e histórico de compras.
                    <br />
                    <h2>Uso das informações:</h2>
                    Utilizamos as informações coletadas para fornecer e aprimorar o serviço Vai Vuado. Seu nome e endereço de e-mail são utilizados para identificação e comunicação com você sobre sua conta e transações relacionadas ao serviço. O endereço físico é necessário para o envio de produtos ou serviços contratados por você.
                    <br />
                    <h2>Compartilhamento de informações:</h2>
                    Garantimos que as informações pessoais fornecidas por você não serão compartilhadas, vendidas, alugadas ou divulgadas a terceiros, exceto nos casos descritos nesta política de privacidade ou quando exigido por lei. No entanto, podemos compartilhar seus dados com prestadores de serviços de confiança que nos auxiliam na operação do serviço, desde que eles estejam sujeitos a obrigações contratuais de confidencialidade.
                    <br />
                    <h2>Segurança dos dados:</h2>
                    Implementamos medidas técnicas e organizacionais adequadas para proteger suas informações pessoais contra acesso não autorizado, uso indevido, alteração ou divulgação. Mantemos procedimentos de segurança para garantir a segurança dos dados coletados. No entanto, é importante ressaltar que nenhum método de transmissão ou armazenamento de dados é totalmente seguro, e não podemos garantir a segurança absoluta das informações.
                    <br />
                    <h2>Retenção de dados:</h2>
                    Retemos seus dados pessoais apenas pelo tempo necessário para cumprir as finalidades para as quais foram coletados, a menos que uma retenção mais longa seja exigida ou permitida por lei. Quando não precisarmos mais das suas informações, iremos excluí-las de forma segura.
                    <br />
                    <h2>Cookies e tecnologias similares:</h2>
                    Podemos utilizar cookies e outras tecnologias similares para coletar informações sobre o uso do nosso serviço. Essas informações nos ajudam a melhorar a experiência do usuário, personalizar o conteúdo e analisar o desempenho do serviço. Você pode configurar seu navegador para recusar todos os cookies ou ser notificado quando um cookie for enviado. No entanto, isso pode afetar o funcionamento adequado do serviço.
                    <br />
                    <h2>Links para sites de terceiros:</h2>
                    Nosso serviço pode conter links para sites de terceiros. Esta Política de Privacidade se aplica somente ao Vai Vuado, portanto, recomendamos que você revise as políticas de privacidade de quaisquer outros sites acessados através dos links fornecidos.
                    <br />
                    <h2>Consentimento:</h2>
                    Ao utilizar o serviço Vai Vuado, você consente com a coleta, uso e armazenamento das suas informações pessoais de acordo com esta Política de Privacidade.
                    <br />
                    <h2>Alterações na Política de Privacidade:</h2>
                    Podemos atualizar esta Política de Privacidade de tempos em tempos. Quaisquer alterações serão publicadas nesta página, e a data de vigência será atualizada abaixo. Recomendamos que você revise periodicamente esta Política de Privacidade para se manter informado sobre como suas informações estão sendo protegidas e utilizadas.
                    <br />
                    <br />
                    Se você tiver dúvidas ou preocupações sobre esta Política de Privacidade, entre em contato conosco através dos canais de suporte fornecidos no serviço Vai Vuado.
                    <br />
                    <br />
                    Data de vigência: 18 de junho de 2023.
                    <br />
                    <br />
                </div>
            </div>
        </div>)
}