import {
    Button,
    Tooltip
} from "@fluentui/react-components";
import {
    ChevronLeft16Regular,
    ChevronRight16Regular,
    MoreHorizontal16Filled
} from "@fluentui/react-icons";
import { useEffect, useState } from "react";

import 'styles/Pagination.css'

export default function Pagination({ totalItems, currentPage, itemsPerPage, onPageRequested, disabled, otherPagesCount }) {

    const [pageNumbers, setPageNumbers] = useState([]);
    const [totalPages, setTotalPages] = useState(0);
    const diff = Math.max(1, otherPagesCount ?? 0 - 1);

    useEffect(() => {
        let initial = Math.max(currentPage - diff, 2);
        let final = Math.min(currentPage + diff, Math.ceil(totalItems / itemsPerPage) - 1);

        var range = [];
        for (let i = initial; i <= final; i++) {
            range.push(i);
        }
        setPageNumbers(range);
        setTotalPages(Math.ceil(totalItems / itemsPerPage));
    }, [totalItems, currentPage, itemsPerPage, otherPagesCount])


    const Ellipses = () => (<div style={{
        display: 'grid',
        alignContent: 'end'
    }}>
        <MoreHorizontal16Filled />
    </div>)

    return (<div
        style={{
            display: 'flex',
            justifyContent: 'center',
            alignItems: 'stretch',
            gap: '4px'
        }}>

        <Tooltip content={'Página anterior'} showDelay={1000}>
            <Button
                className="pagination-control-button"
                icon={<ChevronLeft16Regular />}
                disabled={currentPage === 1 || disabled}
                onClick={() => onPageRequested?.(currentPage - 1)} />
        </Tooltip>

        <Tooltip content={'Primeira página'} showDelay={1000}>
            <Button
                size="small"
                style={{
                    minWidth: '0'
                }}
                disabled={disabled}
                className="pagination-control-button"
                appearance={1 === currentPage && "primary"}
                onClick={() => onPageRequested?.(1)}>
                1
            </Button>
        </Tooltip>

        {(currentPage - diff - 1) > 1 && <Ellipses />}

        {pageNumbers.map(i => (<Tooltip key={i}
            content={`Ir para página ${i}`}
            showDelay={1000}
        ><Button
            size="small"
            style={{
                minWidth: '0'
            }}
            className="pagination-control-button"
            appearance={i === currentPage && "primary"}
            disabled={disabled}
            onClick={() => onPageRequested?.(i)}>{i}</Button></Tooltip>))
        }

        {(currentPage + diff + 1) < totalPages && <Ellipses />}

        {totalPages > 1 && <Tooltip
            content={'Última página'}
            showDelay={1000}>
            <Button
                size="small"
                style={{
                    minWidth: '0'
                }}
                className="pagination-control-button"
                appearance={totalPages === currentPage && "primary"}
                disabled={disabled}
                onClick={() => onPageRequested?.(totalPages)}>
                {totalPages}
            </Button>
        </Tooltip>}

        <Tooltip content={'Próxima página'} showDelay={1000}>
            <Button
                className="pagination-control-button"
                icon={<ChevronRight16Regular />}
                onClick={() => onPageRequested?.(currentPage + 1)}
                disabled={currentPage >= totalPages || disabled} />
        </Tooltip>
    </div >)
}