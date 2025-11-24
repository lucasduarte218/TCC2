import { useEffect, useState } from "react";
import {
    Body1Strong,
    Button,
    Dialog,
    DialogActions,
    DialogBody,
    DialogContent,
    DialogSurface,
    DialogTitle,
    DialogTrigger,
    MessageBar,
    MessageBarBody,
    MessageBarTitle,
    Spinner,
} from "@fluentui/react-components";
import { Delete16Regular } from "@fluentui/react-icons"
import utils from "utils/Utils";
import 'styles/DeleteItemModal.css'
import { useEntity } from "components/Context/EntityContext";

const itemTypeEnum = Object.freeze({
    ORDER: 0,
    DELIVERY_WINDOW: 1,
    USER: 2,
    COMPANY: 3
});

export default function DeleteItemModal({ item, onDeleted, onOpenChanged, ...props }) {

    const { deleteItem } = useEntity();

    const [deleting, setDeleting] = useState(false);
    const [open, setOpen] = useState(false);
    const [error, setError] = useState(null);
    const [itemType, setItemType] = useState();

    const runDeleteItem = async () => {
        setDeleting(true);
        setError(null);
        try {
            let seletor, id;
            switch (itemType) {
                case itemTypeEnum.ORDER:
                    seletor = (o) => o.orderId;
                    id = item.orderId;
                    break;
                case itemTypeEnum.DELIVERY_WINDOW:
                    seletor = (dw) => dw.deliveryWindowId;
                    id = item.deliveryWindowId;
                    break;
                case itemTypeEnum.USER:
                    seletor = (u) => u.username;
                    id = item.username;
                    break;
                case itemTypeEnum.COMPANY:
                    seletor = (c) => c.companyId;
                    id = item.companyId;
                    break;
            }
            await deleteItem(seletor, id);
            onDeleted?.({ item })
            setOpen(false);
        }
        catch (err) {
            const message = utils.getOrFallback(() => err.response.data.message, "Não foi possível deletar, tente novamente mais tarde");
            setError(message);
        }
        finally {
            setDeleting(false);
        }
    }

    const updateItemType = (item) => {
        if (item?.orderId) {
            setItemType(itemTypeEnum.ORDER);
        }
        else if (item?.deliveryWindowId) {
            setItemType(itemTypeEnum.DELIVERY_WINDOW);
        }
        else if (item?.username) {
            setItemType(itemTypeEnum.USER);
        }
        else if (item?.companyId) {
            setItemType(itemTypeEnum.COMPANY);
        }
        else {
            setItemType(null);
        }
    }

    const Title = () => {
        let title = "Tem certeza que deseja deletar ";
        if (itemType === itemTypeEnum.ORDER)
            title += "esta entrega?"
        if (itemType === itemTypeEnum.DELIVERY_WINDOW)
            title += "esta rota?"
        if (itemType === itemTypeEnum.USER)
            title += "este usuário?"
        if (itemType === itemTypeEnum.COMPANY)
            title += "esta empresa?"
        return title;
    }

    const OrderTable = ({ order }) => (
        <table className="delete-item-modal-table">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Descrição</th>
                    <th>Status</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>{order.orderId}</td>
                    <td>{order.description}</td>
                    <td>{utils.orderStatusMap[order.status]}</td>
                </tr>
            </tbody>
        </table>
    )

    const DeliveryWindowTable = ({ deliveryWindow }) => (
        <div>
            <table className="delete-item-modal-table">
                <thead>
                    <tr>
                        <th>Descrição</th>
                        <th>Entregador</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>{deliveryWindow.description}</td>
                        <td>{deliveryWindow.courier?.name ?? <i>[Sem entregador]</i>}</td>
                        <td><span
                            style={{
                                color: utils.deliveryWindowStatusColorMap[deliveryWindow.status]
                            }}>{utils.deliveryWindowStatusMap[deliveryWindow.status]}</span></td>
                    </tr>
                </tbody>
            </table>
            {deliveryWindow.status === "InProgress" &&
                <div className="delete-item-modal-message-bar-root">
                    <MessageBar intent="warning">
                        <MessageBarBody>
                            <MessageBarTitle>
                                <Body1Strong>
                                    Esta rota já foi iniciada pelo entregador {deliveryWindow.courier?.name}
                                </Body1Strong>
                            </MessageBarTitle>
                        </MessageBarBody>
                    </MessageBar>
                </div>}
        </div>
    )

    const UserTable = ({ user }) => (
        <table className="delete-item-modal-table">
            <thead>
                <tr>
                    <th>Nome</th>
                    <th>CPF</th>
                    <th>Tipo</th>
                    <th>Usuário</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>{user?.name}</td>
                    <td>{utils.formatCpf(user?.cpf)}</td>
                    <td>{utils.userTypeMap[user?.type]}</td>
                    <td>{user?.username}</td>
                </tr>
            </tbody>
        </table>
    )

    const CompanyTablet = ({ company }) => (
        <table className="delete-item-modal-table">
            <thead>
                <tr>
                    <th>Id</th>
                    <th>Nome</th>
                    <th>CNPJ</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>{company?.companyId}</td>
                    <td>{company?.name}</td>
                    <td>{utils.formatCnpj(company?.cnpj)}</td>
                </tr>
            </tbody>
        </table>
    )

    useEffect(() => {
        updateItemType(item);
        if (item) {
            setError(null);
            setOpen(true);
        }
    }, [item]);


    return (
        <Dialog
            {...props}
            modalType={deleting ? 'alert' : 'modal'}
            open={open}
            onOpenChange={(e, data) => {
                setOpen(data.open);
                onOpenChanged?.(e, data)
            }}>
            <DialogSurface>
                <DialogBody>
                    <DialogTitle>
                        <Title />
                    </DialogTitle>
                    <DialogContent>

                        {itemType === itemTypeEnum.ORDER && item && <OrderTable order={item} />}

                        {itemType === itemTypeEnum.DELIVERY_WINDOW && item && <DeliveryWindowTable deliveryWindow={item} />}

                        {itemType === itemTypeEnum.USER && item && <UserTable user={item} />}

                        {itemType === itemTypeEnum.COMPANY && item && <CompanyTablet company={item} />}

                        {error &&
                            <MessageBar intent="error">
                                <MessageBarBody>
                                    <MessageBarTitle>Algo deu errado  {" "}</MessageBarTitle>
                                    <span style={{ textWrap: 'wrap', wordBreak: 'break-word' }} >
                                        {error}
                                    </span>
                                </MessageBarBody>
                            </MessageBar>}
                    </DialogContent>
                    <DialogActions>
                        <DialogTrigger>
                            <Button appearance="subtle"
                                disabled={deleting}
                                onClick={(e) => {

                                }}>Cancelar</Button>
                        </DialogTrigger>
                        <Button
                            color="red"
                            onClick={deleting ? null : runDeleteItem}
                            appearance="primary"
                            icon={deleting ? null : <Delete16Regular />}>{deleting ? <Spinner appearance="inverted" size="tiny" /> : 'Deletar'}</Button>

                    </DialogActions>
                </DialogBody>
            </DialogSurface>
        </Dialog>)
}