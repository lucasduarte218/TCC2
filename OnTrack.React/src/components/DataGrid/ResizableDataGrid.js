import {
    Card,
    DataGrid,
    DataGridBody,
    DataGridCell,
    DataGridHeader,
    DataGridHeaderCell,
    DataGridRow,
    Skeleton,
    SkeletonItem
} from "@fluentui/react-components";
import { useEntity } from "components/Context/EntityContext"
import { ErrorState } from "components/export";
import { useEffect } from "react";
import utils from "utils/Utils";

export default function ResizableDataGrid({
    columns,
    columnSizingOptions,
    columnResizeOptionKey
}) {

    const {
        items,
        loading,
        error,
        fetchItems,
        queryOptions,
        updateQueryOptions } = useEntity();


    useEffect(() => { fetchItems() }, []);

    if (loading)
        return (<div>
            {utils.range(10).map(x => (
                <Skeleton key={x} animation="pulse">
                    <div>
                        <div style={{
                            margin: '3px 0'
                        }}>
                            <SkeletonItem size={40} />
                        </div>
                    </div>
                </Skeleton>))}
        </div>)

    if (error)
        return (<div
            style={{
                overflow: 'auto',
            }}>
            <ErrorState error={error} />
        </div>)

    return items.length === 0
        ? <div
            style={{
                overflow: 'auto',
            }}>
            <ErrorState
                message={'Nenhum item para exibir'}
                subtitle={'A consulta não retornou resultados'}
                errorCode={'empty'} />
        </div>
        : <Card
            appearance="filled-alternative"
            style={{
                overflowY: 'auto',
                overflowX: 'auto',
                margin: '0px 0px',
                padding: '0px'
            }}>
            <div>
                {items && <DataGrid
                    resizableColumnsOptions={{
                        autoFitColumns: true
                    }}
                    onColumnResize={(_, d) => {
                        const newSize = {
                            ...columnSizingOptions,
                            [d.columnId]: {
                                ...columnSizingOptions[d.columnId],
                                idealWidth: d.width,
                                defaultWidth: d.width
                            }
                        };
                        if (columnResizeOptionKey)
                            utils.saveData(columnResizeOptionKey, newSize, localStorage)
                    }}
                    size="small"
                    items={items ?? []}
                    columns={columns}
                    sortable={true}
                    sortState={queryOptions.sortOptions}
                    onSortChange={(_, data) => updateQueryOptions({ sortOptions: data })}
                    resizableColumns
                    columnSizingOptions={columnSizingOptions}
                >
                    <DataGridHeader
                        style={{
                            background: 'var(--colorNeutralBackground3)',
                            position: 'sticky',
                            top: 0,
                            zIndex: 1
                        }}>
                        <DataGridRow>
                            {({ renderHeaderCell }, _) => <DataGridHeaderCell>{renderHeaderCell()}</DataGridHeaderCell>}
                        </DataGridRow>
                    </DataGridHeader>

                    <DataGridBody>
                        {({ item, rowId }) => (
                            <DataGridRow
                                key={rowId}
                                style={{
                                    background: rowId % 2 === 1 && 'var(--colorNeutralBackground3)',
                                    borderBlockEnd: '0px',
                                    borderBlockStart: rowId === 0 ? '' : '1px solid var(--colorNeutralStencil1)'
                                }}>
                                {({ renderCell }) => (
                                    <DataGridCell>{renderCell(item)}</DataGridCell>
                                )}
                            </DataGridRow>
                        )}
                    </DataGridBody>

                </DataGrid>}
            </div>
        </Card>
}