import {
    Card,
    CardHeader,
    Skeleton,
    SkeletonItem,
    Subtitle1,
} from "@fluentui/react-components";
import { ChartComponent } from "components/export";

export default function WaveChartCard({ data, title, isLoading, xValue, yValue, formatter }) {

    return (
        <Card appearance='filled-alternative'>
            <CardHeader header={<Subtitle1>{title}</Subtitle1>} />
            {isLoading
                ? <Skeleton appearance='opaque'
                    animation='pulse'>
                    <div style={{
                        display: 'flex',
                        height: '300px',
                        gap: '2px'
                    }}>
                        <SkeletonItem size={18} />
                        <SkeletonItem size={18} />
                        <SkeletonItem size={18} />
                        <SkeletonItem size={18} />
                        <SkeletonItem size={18} />
                        <SkeletonItem size={18} />
                    </div>
                </Skeleton>
                : (
                    <div className='dashboard-page-charts-cards-content'>
                        <ChartComponent
                            title={title}
                            type={'area'}
                            layout={'vertical'}
                            data={data}
                            yValue={yValue}
                            formatter={formatter}
                            isLoading={isLoading}
                            xValue={xValue} />
                    </div>
                )}
        </Card>
    )
}