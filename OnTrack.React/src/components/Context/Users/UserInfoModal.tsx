import React, {
    forwardRef,
    useEffect,
    useImperativeHandle,
    useState
} from "react";
import {
    Avatar,
    Button,
    Caption1,
    Dialog,
    DialogBody,
    DialogContent,
    DialogSurface,
    DialogTitle,
    DialogTrigger,
    Divider,
    Field,
    Input,
    Label,
    Link,
    MessageBar,
    MessageBarBody,
    MessageBarTitle,
    Spinner,
    Title3
} from "@fluentui/react-components";
import {
    Dismiss24Regular,
} from "@fluentui/react-icons";
import api from "services/api";
import utils from "utils/Utils";
import { useNavigate } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import { ApiResponse, User } from "types";
import { queryClient } from "services/queryClient";
import { useUserActions } from "./useUserActions";

// Definição para o status do usuário
type UserStatus = 'Inactive' | 'Active' | 'Blocked' | 'WaitingActivation';

// Extensão do tipo User para incluir os campos adicionais que estão sendo usados
interface ExtendedUser extends User {
    company?: {
        name: string;
    };
    status: UserStatus;
    createdAt: string;
}

interface UserInfoModalProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    username: string | null;
}

interface UserInfoModalRef {
    // Não precisa de ações especiais para este modal, apenas exibição
}

const UserInfoModal = forwardRef<UserInfoModalRef, UserInfoModalProps>(
    ({ open, onOpenChange, username }, ref) => {

        const navigate = useNavigate();
        const [error, setError] = useState<string | null>(null);
        const [isBusy, setIsBusy] = useState<boolean>(false);

        const { editUser } = useUserActions();

        const {
            refetch: fetchUserData,
            data: userInfo,
            isFetching: fetching,
            error: fetchError,
            isStale: isUserQueryStale,
        } = useQuery<ExtendedUser>({
            queryKey: ["getUserByUsername", username],
            queryFn: async ({ signal }) => {
                try {
                    if (!username) throw new Error("Username é necessário para buscar os dados do usuário");

                    const response = await api.get<ApiResponse<ExtendedUser>>(`/users/${username}`, { signal });
                    const user = response.data.data;
                    return user;
                } catch (error: any) {
                    throw new Error(error.response?.data?.message || "Erro ao buscar dados do usuário");
                }
            },
            enabled: !!username && open,
            staleTime: 1000 * 60 * 5,
            retry: false,
        });

        useEffect(() => {
            if (fetchError)
                setError(fetchError.message || "Erro ao buscar dados do usuário.");
            else
                setError(null);
        }, [fetchError]);

        useEffect(() => {
            setIsBusy(fetching);
        }, [fetching]);

        useEffect(() => {
            if (!open) {
                return;
            }

            if (username && ((!userInfo || isUserQueryStale))) {
                fetchUserData();
            }

            return () => {
                queryClient.cancelQueries({
                    queryKey: ["getUserByUsername", username]
                });
            }
        }, [open, username, fetchUserData, userInfo, isUserQueryStale]);

        useImperativeHandle(ref, () => ({}));

        const Body = ({ user }: { user: ExtendedUser }) => (
            <div style={{ display: 'grid', gap: '4px' }}>
                <Divider>Informações do usuário</Divider>

                <Field label="Usuário">
                    <Input readOnly value={user.username} />
                </Field>

                <Field label='E-mail'>
                    <Input readOnly value={user.email || ''} />
                </Field>

                {user.company && <Field label="Empresa">
                    <Input readOnly value={user.company.name} />
                </Field>}

                {user.phone && <Field label='Telefone'>
                    <Input readOnly value={utils.formatPhoneNumber(user.phone)} />
                </Field>}

                <div>
                    <Field label='Status'>
                        <Label
                            style={{
                                color: utils.userStatusColorMap[user.status]
                            }}
                        >{utils.userStatusMap[user.status]}</Label>
                    </Field>

                    <Field label='Tipo'>
                        <Label>{utils.userTypeMap[user.type]}</Label>
                    </Field>
                </div>

                <Divider />

                <Caption1>Criado em {utils.formatDate(user.createdAt)}</Caption1>
            </div>
        );

        return (
            <Dialog
                open={open}
                modalType={fetching ? 'alert' : 'modal'}
                onOpenChange={(_, { open }) => onOpenChange(open)}>
                <DialogSurface>
                    <DialogBody>
                        <DialogTitle action={
                            <DialogTrigger action="close">
                                <Button
                                    appearance="subtle"
                                    aria-label="close"
                                    icon={<Dismiss24Regular />} />
                            </DialogTrigger>
                        }>
                            {userInfo && (
                                <div style={{
                                    display: 'flex',
                                    gap: '6px',
                                    alignItems: 'center'
                                }}>
                                    <Avatar
                                        size={72}
                                        name={userInfo?.name}
                                        color="colorful"
                                    />
                                    <div style={{ display: 'grid' }}>
                                        <Title3>{userInfo?.name}</Title3>
                                        <Link
                                            onClick={_ => editUser(username!!)}
                                        >Editar</Link>
                                    </div>
                                </div>
                            )}
                        </DialogTitle>
                        <DialogContent>
                            {isBusy ? (
                                <div style={{ display: "flex", justifyContent: "center", padding: "20px" }}>
                                    <Spinner label="Carregando dados do usuário" />
                                </div>
                            ) : userInfo ? (
                                <Body user={userInfo} />
                            ) : (
                                <div>
                                    {error && (
                                        <MessageBar intent="error" style={{ marginTop: '16px' }}>
                                            <MessageBarBody>
                                                <MessageBarTitle>Algo deu errado</MessageBarTitle>
                                                {" "}
                                                {error}
                                            </MessageBarBody>
                                        </MessageBar>
                                    )}
                                </div>
                            )}
                        </DialogContent>
                    </DialogBody>
                </DialogSurface>
            </Dialog>
        );
    }
);

UserInfoModal.displayName = "UserInfoModal";

export default UserInfoModal;
