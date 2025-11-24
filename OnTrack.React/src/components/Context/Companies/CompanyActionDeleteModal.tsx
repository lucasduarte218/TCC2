import React, { forwardRef, useEffect, useImperativeHandle, useState } from 'react';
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
} from '@fluentui/react-components';
import { Warning20Filled } from '@fluentui/react-icons';
import DestructiveButton from 'components/UtilsComponents/DestructiveButton';
import { ApiResponse, Company } from 'types';
import api from 'services/api';
import { useMutation, useQuery } from '@tanstack/react-query';
import { queryClient } from 'services/queryClient';

interface CompanyActionDeleteModalProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    id: number | null;
    onDelete: () => void;
}

interface CompanyActionDeleteModalRef {
    delete: () => Promise<any>;
}

const CompanyActionDeleteModal = forwardRef<CompanyActionDeleteModalRef, CompanyActionDeleteModalProps>(
    ({ open, onOpenChange, id, onDelete }, ref) => {

        const [error, setError] = useState<string | null>(null);
        const [isBusy, setIsBusy] = useState<boolean>(false);

        // useQuery to fetch company details
        const {
            refetch: fetchCompany,
            data: company,
            isFetching: fetching,
            error: fetchError,
            isStale: isCompanyDataStale } = useQuery<Company>({
                queryKey: ['getCompanyById', id],
                queryFn: async ({ signal }) => {
                    try {
                        if (!id) throw new Error('ID is required to fetch company data');

                        const response = await api.get<ApiResponse<Company>>(`/companies/${id}`, { signal });
                        const company = response.data.data;
                        return company;
                    }
                    catch (error: any) {
                        throw new Error(error.response?.data?.message || 'Erro ao buscar empresa');
                    }
                },
                enabled: !!id && open,
                staleTime: 1000 * 60 * 5,
                retry: false,
            });

        const {
            mutateAsync: deleteCompany,
            isPending: deleting,
            error: deleteError,
            reset: resetDelete
        } = useMutation({
            mutationFn: async () => {
                try {
                    await api.delete(`/companies/${id}`);
                }
                catch (error: any) {
                    throw new Error(error.response?.data?.message || 'Erro ao excluir empresa');
                }
            },
            retry: false,
        });

        useEffect(() => {
            if (fetchError) {
                setError(fetchError.message || 'Erro ao buscar empresa');
            } else if (deleteError) {
                setError(deleteError.message || 'Erro ao excluir empresa');
            }
            else {
                setError(null);
            }
        }, [fetchError, deleteError, setError]);

        useEffect(() => {
            setIsBusy(fetching || deleting);
        }, [fetching, deleting]);

        useEffect(() => {
            // Limpar estado quando o modal fecha
            if (!open) {
                if (!id) {
                    resetDelete();
                    setError(null);
                }
                return;
            }
            if (id && (!company || isCompanyDataStale)) {
                fetchCompany();
            }

            return () => {
                queryClient.cancelQueries({
                    queryKey: ['getCompanyById', id]
                });
            };
        }, [id, open, fetchCompany, resetDelete, setError]);


        // Expor o método delete para o componente pai
        useImperativeHandle(ref, () => ({
            delete: async () => {
                try {
                    await deleteCompany();

                    queryClient.removeQueries({
                        queryKey: ['getCompanyById', id],
                        stale: true
                    });

                    queryClient.resetQueries({
                        queryKey: ['getCompanyById', id],
                        exact: true
                    });

                    return {
                        success: true,
                        message: 'Empresa excluída com sucesso!',
                        data: { id }
                    };
                } catch (error: any) {
                    console.error("Erro ao excluir empresa:", error);
                    return {
                        success: false,
                        message: error.response?.data?.message || 'Erro ao excluir empresa',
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
                                <Title3>Exclusão de empresa</Title3>
                            </div>
                        </DialogTitle>

                        <DialogContent>
                            {isBusy ? (
                                <div style={{ display: "flex", justifyContent: "center", padding: "20px" }}>
                                    <Spinner label={fetching ? "Carregando dados da empresa" : "Excluindo empresa"} />
                                </div>
                            ) : company ? (
                                <div
                                    style={{
                                        display: "flex",
                                        flexDirection: "column",
                                        gap: "8px"
                                    }}>
                                    <Text>
                                        Você tem certeza de que deseja excluir a empresa <strong>#{company.companyId} - {company.name}</strong>?
                                    </Text>
                                </div>
                            ) : (
                                <Text>Carregando informações da empresa...</Text>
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
                                disabled={deleting || !company}
                                onClick={onDelete}
                            >
                                {deleting ? "Excluindo..." : `Excluir empresa`}
                            </DestructiveButton>

                        </DialogActions>
                    </DialogBody>
                </DialogSurface>
            </Dialog>
        );
    }
);

export default CompanyActionDeleteModal;
