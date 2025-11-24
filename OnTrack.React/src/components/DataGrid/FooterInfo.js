import {
    Caption1,
    Card,
    Field,
    Select,
    Tooltip,
} from "@fluentui/react-components";
import { useEntity } from "components/Context/EntityContext";
import { Pagination } from "components/export";

export default function FooterInfo() {

    const {
        loading,
        items,
        totalItems,
        queryOptions,
        updateQueryOptions
    } = useEntity();

    const PaginationInfo = ({ currentPage, limit, totalItems }) => {
        const startItem = (currentPage - 1) * limit + 1;
        const endItem = Math.min(currentPage * limit, totalItems);
        return (<Caption1>{`${startItem}-${endItem} de ${totalItems} itens`}</Caption1>);
    };


    return (<Card
        appearance="filled-alternative"
        style={{
            padding: '0px',
            background: 'var(--colorNeutralBackground3)',
        }}>
        <div style={{
            padding: '4px',
            borderRadius: '4px',
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            flexWrap: 'wrap',
        }}>
            <div style={{
                opacity: '0.7',
                padding: '0px 8px'
            }}>
                <PaginationInfo currentPage={queryOptions.currentPage} limit={queryOptions.limit} totalItems={totalItems} />
            </div>
            {items && <Pagination
                totalItems={totalItems}
                otherPagesCount={1}
                currentPage={queryOptions.currentPage}
                disabled={loading}
                itemsPerPage={queryOptions.limit}
                onPageRequested={(page) => updateQueryOptions({ currentPage: page })} />}

            <Tooltip
                content={'Item por página'}
                showDelay={500}
                hideDelay={500}
                appearance="inverted"
                withArrow>
                <Field>
                    <Select
                        appearance="filled-lighter"
                        value={queryOptions.limit}
                        onChange={(_, data) => updateQueryOptions({ limit: data.value })}>
                        <option value={10}>10</option>
                        <option value={25}>25</option>
                        <option value={50}>50</option>
                        <option value={100}>100</option>
                    </Select>
                </Field>
            </Tooltip>
        </div>
    </Card>)
}