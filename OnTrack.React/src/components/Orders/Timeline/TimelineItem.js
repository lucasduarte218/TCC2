import {
    Body1,
    Caption1,
    Tooltip
} from "@fluentui/react-components";
import DefaultTimelineCircle from "./DefaultTimelineCircle";
import HighlightTimelineCircle from "./HighlightTimelineCircle";
import utils from "utils/Utils";

export default function TimelineItem({ history, highlight }) {
    return (<li className="order-status-timeline-list-item">

        {highlight ? <HighlightTimelineCircle status={history.status} /> : <DefaultTimelineCircle status={history.status} />}

        <div style={{
            display: 'flex',
            flexFlow: 'column',
            justifyContent: 'center',
        }}>
            <Body1>
                <span style={{
                    color: utils.orderStatusColorMap[history.status],
                    fontWeight: highlight && 'bold'
                }}>
                    {utils.orderStatusMap[history.status]}
                </span>
                <i>{highlight && ' (Status atual)'}</i>
            </Body1>

            <Caption1>
                <span style={{ opacity: '0.8' }}>{history.user.name}</span>
                <Tooltip content={`há ${utils.formatTimeSpan(history.date)}`} showDelay={500}>
                    <span style={{ opacity: '0.6' }}> • {utils.formatDate(history.date)}</span>
                </Tooltip>
            </Caption1>
        </div>
    </li>)
}