import React from "react";
import { Order } from 'types';
import './OrderStatusTimeline.css'
import TimelineItem from "./TimelineItem";
import { ExtendedOrder } from "components/Context/Orders/types";

interface OrderStatusTimelineProps {
    order: ExtendedOrder | null;
    highlightItemIndex: number;
}

export default function OrderStatusTimeline({ order, highlightItemIndex }: OrderStatusTimelineProps) {

    return (
        <div style={{ position: 'relative' }}>
            <div className="order-status-timeline-line" />
            <ul className="order-status-timeline-list">
                {order?.statusHistory.map((item, index) => (<TimelineItem key={index}
                    highlight={index === highlightItemIndex}
                    history={item} />))}
            </ul>

        </div >)
}