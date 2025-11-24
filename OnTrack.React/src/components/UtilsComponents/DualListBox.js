import { useEffect, useState } from 'react';
import { useMediaQuery } from 'react-responsive';
import { DragDropContext, Droppable, Draggable, } from '@hello-pangea/dnd'
import { Button, Card, CardHeader, Option, Select, Subtitle1, Title3, Tooltip, } from '@fluentui/react-components'

import utils from 'utils/Utils';
import './DualListBox.css'
import ErrorState from './ErrorState';

export default function DualListBox({ firstList: list1,
    secondList: list2,
    height,
    identifier,
    textLabel,
    firstListHeader,
    secondListHeader,
    onChange,
    itemRender,
    dragDisableCondition,
    ...props }) {

    const [firstListItems, setFirstListItems] = useState(list1);
    const [secondListItems, setSecondListItems] = useState(list2);
    const [list1UpdatePending, setList1UpdatePending] = useState(false);
    const [list2UpdatePending, setList2UpdatePending] = useState(false);

    const move = (item, oldIndex, newIndex, setSource, setDestination) => {

        setSource(prev => {
            return prev.filter((_, index) => index !== oldIndex);
        });

        setDestination(prev => {
            const newItems = [...prev];
            newItems.splice(newIndex, 0, item);
            return newItems;
        });
    };

    useEffect(() => {
        setFirstListItems(list1);
        setSecondListItems(list2);

    }, [list1, list2]);

    useEffect(() => {
        if (list1UpdatePending && list2UpdatePending) {
            setList1UpdatePending(false);
            setList2UpdatePending(false);
            onChange?.({
                firstList: firstListItems,
                secondList: secondListItems
            });
        }

    }, [list1UpdatePending, list2UpdatePending])


    if (!identifier) {
        throw new Error(
            `Prop 'identifier' is required`
        );
    }
    return (
        <DragDropContext onDragEnd={(event) => {
            if (event.destination !== null
                && (event.source.droppableId !== event.destination.droppableId || event.source.index !== event.destination.index)) {

                const oldIndex = event.source.index;
                const newIndex = event.destination.index;
                switch (event.source.droppableId + event.destination.droppableId) {
                    case "00":
                        move(firstListItems[oldIndex], oldIndex, newIndex, setFirstListItems, setFirstListItems);
                        break;
                    case "01":
                        move(firstListItems[oldIndex], oldIndex, newIndex, setFirstListItems, setSecondListItems);
                        break;
                    case "10":
                        move(secondListItems[oldIndex], oldIndex, newIndex, setSecondListItems, setFirstListItems);
                        break;
                    case "11":
                        move(secondListItems[oldIndex], oldIndex, newIndex, setSecondListItems, setSecondListItems);
                        break;
                }
                setList1UpdatePending(true);
                setList2UpdatePending(true);
            }

        }}>
            <div {...props}
                style={{
                    display: 'flex',
                    gap: '6px',
                    justifyContent: 'space-between',
                    height: '100%',
                }}>

                {utils.zip(utils.range(2), [firstListItems, secondListItems], [firstListHeader, secondListHeader]).map(item => ({
                    key: item[0],
                    list: item[1],
                    header: item[2]
                })).map(item => (
                    <Droppable key={item.key} droppableId={item.key.toString()}
                    >
                        {(provided, snapshot) => (
                            <div ref={provided.innerRef}
                                {...provided.droppableProps}
                                style={{
                                    display: 'flex',
                                    flexFlow: 'column',
                                    height: 'auto',
                                    width: '100%',
                                    gap: '6px',
                                    border: '1px solid var(--colorCompoundBrandForeground1)',
                                    borderRadius: '4px',
                                    padding: '6px',
                                    overflowX: 'hidden',
                                    //overflowY: 'scroll',
                                    height: '100%'
                                }}>
                                <Subtitle1>{item.header}</Subtitle1>
                                {item.list.length === 0 &&
                                    <div style={{
                                        height: '100%',
                                        display: 'flex',
                                        alignContent: 'center',
                                        alignItems: 'center',
                                        textAlign: 'center',
                                        justifyContent: 'center'
                                    }}>
                                        <ErrorState
                                            errorCode={'empty'}
                                            message={'Lista de entregas vazia'}
                                            subtitle={item.key === 0 ? 'Arraste entregas para adicionar nesta rota' : ' '} />
                                    </div>
                                }

                                {item.list.map((listItem, index) =>
                                (
                                    <Draggable key={listItem[identifier]}
                                        index={index}
                                        {...provided.draggableProps}
                                        {...provided.dragHandleProps}
                                        isDragDisabled={dragDisableCondition?.(listItem)}
                                        draggableId={`${listItem[identifier]}`}>
                                        {(provided, snapshot) => (
                                            <div ref={provided.innerRef}
                                                {...provided.draggableProps}
                                                {...provided.dragHandleProps}>
                                                {itemRender != null ? itemRender({
                                                    item: listItem,
                                                    index,
                                                    listIndex: item.key,
                                                    disabled: dragDisableCondition?.(listItem)
                                                }) : listItem[identifier]}
                                            </div>
                                        )}
                                    </Draggable>
                                ))}
                                {provided.placeholder}
                            </div>
                        )}
                    </Droppable>
                ))}
            </div>
        </DragDropContext>
    )
}