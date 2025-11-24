import React, {
    forwardRef,
    useEffect,
    useImperativeHandle,
    useState
} from "react";
import {
    Dialog,
    DialogSurface,
    DialogBody,
    DialogTitle,
    DialogContent,
    DialogActions,
    Button,
    MessageBar,
    MessageBarBody,
    Spinner,
    Text,
    Title3,
    MessageBarTitle,
    DialogTrigger
} from "@fluentui/react-components";
import api from "services/api";
import { User } from "types";
import { useMutation, useQuery } from "@tanstack/react-query";
import { Warning20Filled } from "@fluentui/react-icons";
import DestructiveButton from "components/UtilsComponents/DestructiveButton";
import { queryClient } from "services/queryClient";

interface UserActionDeleteModalProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    username: string | null;
    onDelete: () => void;
}

interface UserActionDeleteModalRef {
    delete: () => Promise<{ success: boolean; message?: string }>;
}

const UserActionDeleteModal = forwardRef<UserActionDeleteModalRef, UserActionDeleteModalProps>((
    ({ open, onOpenChange, username, onDelete }, ref) => {

        const [error, setError] = useState<string | null>(null);
        const [isBusy, setIsBusy] = useState<boolean>(false);

        const {
            refetch: fetchUser,
            data: user,
            isFetching: fetching,
            error: fetchError,
            isStale: isUserQueryStale,
        } = useQuery<User>({
            queryKey: ['getUserByUsername', username],
            queryFn: async ({ signal }) => {
                try {
                    if (!username) throw new Error('Username is required to fetch user data');

                    const response = await api.get<{ data: User }>(`/users/${username}`, { signal });
                    const user = response.data.data;
                    return user;
                } catch (error: any) {
                    throw new Error(error.response?.data?.message || 'Erro ao buscar usuário');
                }
            },
            enabled: !!username && open,
            staleTime: 1000 * 60 * 5,
            retry: false,
        });

        const {
            mutateAsync: deleteUser,
            isPending: deleting,
            error: deleteError,
            reset: resetDelete
        } = useMutation({
            mutationFn: async () => {
                try {
                    const response = await api.delete(`/users/${username}`);
                    return response.data;
                } catch (error: any) {
                    throw new Error(error.response?.data?.message || 'Erro ao excluir usuário');
                }
            },
            retry: false,
        });

        useEffect(() => {
            if (fetchError) {
                setError(fetchError.message || "Erro ao buscar dados do usuário.");
            }
            else if (deleteError) {
                setError(deleteError.message || "Erro ao excluir usuário.");
            }
            else {
                setError(null);
            }
        }, [fetchError, deleteError, setError]);

        useEffect(() => {
            setIsBusy(fetching || deleting);
        }, [fetching, deleting]);

        useEffect(() => {
            if (!open) {
                if (!username) {
                    resetDelete();
                    setError(null);
                }
                return;
            }

            if (username && ((!user || isUserQueryStale))) {
                fetchUser();
            }

            return () => {
                queryClient.cancelQueries({
                    queryKey: ['getUserByUsername', username]
                })
            };

        }, [username, open, resetDelete, setError]);

        useImperativeHandle(ref, () => ({
            delete: async () => {
                try {
                    await deleteUser();

                    queryClient.removeQueries({
                        queryKey: ['getUserByUserId', username],
                        stale: true
                    });

                    queryClient.resetQueries({
                        queryKey: ['getUserByUserId', username],
                        exact: true
                    });

                    return {
                        success: true,
                        message: username ? "Usuário excluído com sucesso." : "Usuário criado com sucesso."
                    }
                } catch (error: any) {
                    return {
                        success: false,
                        message: error.response?.data?.message || 'Erro ao excluir usuário',
                    }
                }
            }
        }));

        return (
            <Dialog
                open={open}
                modalType={deleting ? 'alert' : 'modal'}
                onOpenChange={(_, { open }) => onOpenChange(open)}>
                <DialogSurface>
                    <DialogBody>
                        <DialogTitle>
                            <div
                                style={{
                                    display: "flex",
                                    alignItems: "center",
                                    flexDirection: "row",
                                    gap: "8px"
                                }}>
                                <div style={{
                                    display: "flex",
                                    alignItems: "center",
                                    justifyContent: "center",
                                    padding: "6px",
                                    borderRadius: "50%",
                                    backgroundColor: "#f8d7da",
                                    color: "#721c24"
                                }}>
                                    <Warning20Filled />
                                </div>
                                <Title3>Exclusão de usuário</Title3>
                            </div>
                        </DialogTitle>

                        <DialogContent>
                            {isBusy ? (
                                <div style={{ display: "flex", justifyContent: "center", padding: "20px" }}>
                                    <Spinner label={fetching ? "Carregando dados do usuário" : "Excluindo usuário"} />
                                </div>
                            ) : user ? (
                                <div
                                    style={{
                                        display: "flex",
                                        flexDirection: "column",
                                        gap: "8px"
                                    }}>
                                    <Text>
                                        Você tem certeza de que deseja excluir o usuário <strong>{user.name} ({user.username})</strong>?
                                    </Text>
                                </div>
                            ) : (
                                <Text>Carregando informações do usuário...</Text>
                            )}

                            {error && (
                                <MessageBar intent="error" style={{ marginTop: '16px' }}>
                                    <MessageBarBody>
                                        <MessageBarTitle>Algo deu errado</MessageBarTitle>
                                        {" "}
                                        {error}
                                    </MessageBarBody>
                                </MessageBar>
                            )}
                        </DialogContent>

                        <DialogActions>

                            <DialogTrigger action="close" disableButtonEnhancement>
                                <Button appearance="secondary" disabled={deleting}>
                                    Cancelar
                                </Button>
                            </DialogTrigger>

                            <DestructiveButton
                                disabled={deleting || !user}
                                onClick={onDelete}
                            >
                                {deleting ? "Excluindo..." : `Excluir usuário`}
                            </DestructiveButton>
                        </DialogActions>
                    </DialogBody>
                </DialogSurface>
            </Dialog>
        );
    }
));

UserActionDeleteModal.displayName = "UserActionDeleteModal";

export default UserActionDeleteModal;
