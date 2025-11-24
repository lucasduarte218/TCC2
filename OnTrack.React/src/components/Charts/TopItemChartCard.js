import {
    Button,
    Card,
    CardFooter,
    CardHeader,
    Skeleton,
    SkeletonItem,
    Subtitle1,
    Tab,
    TabList
} from "@fluentui/react-components";

import {
    ChevronLeft16Regular,
    ChevronRight16Regular
} from "@fluentui/react-icons";
import { ChartComponent } from "components/export";
import { useEffect, useState } from "react";

export default function TopItemChartCard({ data: inputData, maxItems, title, isLoading, items }) {

    const [selectedTabIndex, setSelectedTabIndex] = useState(0);
    const [skipItems, setSkipItems] = useState(0);
    const [data, setData] = useState(null);

    const recalculateData = () => {
        if (inputData) {
            const dataSorted = inputData.toSorted((a, b) => {
                var property = [items?.[selectedTabIndex].value];
                return a[property] > b[property] ? -1 : 1;
            });
            setData(dataSorted.slice(skipItems ?? 0, maxItems + skipItems));
        }
    }

    useEffect(() => {
        if (skipItems !== 0) {
            setSkipItems(0)
        } else {
            recalculateData()
        }
    }, [selectedTabIndex, inputData, maxItems])

    useEffect(() => recalculateData(), [skipItems]);

    const Actions = () => (
        <div>
            <Button icon={<ChevronLeft16Regular />}
                appearance="subtle"
                disabled={(skipItems - maxItems) < 0}
                onClick={() => setSkipItems(prev => Math.max(0, prev - maxItems))} />
            {" "}
            <Button icon={<ChevronRight16Regular />}
                appearance="subtle"
                disabled={(skipItems + maxItems) >= inputData?.length ?? 0}
                onClick={() => setSkipItems(prev => prev + maxItems)} />
        </div>
    )

    return (
        <Card appearance='filled-alternative'>
            <CardHeader header={<Subtitle1>{title}</Subtitle1>} />
            <TabList disabled={isLoading} onTabSelect={(_, data) => setSelectedTabIndex(data.value)}
                selectedValue={selectedTabIndex}>
                {items && items.map((item, index) => <Tab key={item.name} value={index}>{item.name}</Tab>)}
            </TabList>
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
                            title={items?.[selectedTabIndex].title}
                            type={'bar'}
                            layout={'vertical'}
                            data={data}
                            yValue={items?.[selectedTabIndex].value}
                            formatter={items?.[selectedTabIndex].formatter}
                            xValue='name' />
                    </div>
                )}
            {!isLoading && <CardFooter action={<Actions />}>
                {Math.ceil((skipItems + 1) / maxItems)} de {Math.ceil((inputData?.length ?? 0) / maxItems)}
            </CardFooter>}
        </Card>
    )
}