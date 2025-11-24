import {
    ResponsiveContainer,
    AreaChart,
    Area,
    Tooltip,
    CartesianGrid,
    YAxis,
    XAxis,
    Label,
    BarChart,
    Bar,
    Rectangle,
} from 'recharts';

export default function ChartComponent({ data, yValue, xValue, title, formatter, type, layout }) {

    if (!type) {
        type = 'area'
    }

    const isVertical = layout === 'vertical'

    return (
        <ResponsiveContainer width={'100%'} height={300}>
            {type === 'area' && <AreaChart data={data}>
                <defs>
                    <linearGradient id="mainColor" x1="0" y1="0" x2="0" y2="1">
                        <stop offset="5%" stopColor="var(--vai-vuado-color)" stopOpacity={0.8} />
                        <stop offset="95%" stopColor="#8884d8" stopOpacity={0} />
                    </linearGradient>
                </defs>

                <XAxis xAxisId={0} dataKey={xValue} />
                <YAxis yAxisId={0} dataKey={yValue}  >
                    <Label value={title} position='insideBottomLeft' angle={-90}></Label>
                </YAxis>

                <CartesianGrid strokeDasharray="5 5" stroke='var(--colorNeutralStroke1)' />

                <Tooltip contentStyle={{
                    backgroundColor: 'var(--colorNeutralBackgroundAlpha)',
                    borderRadius: '4px',
                    border: '1px solid var(--colorNeutralStrokeAlpha)',
                    boxShadow: 'rgba(0, 0, 0, 0.16) 0px 1px 4px',
                    backdropFilter: 'blur(10px)',
                    WebkitBackdropFilter: 'blur(10px)',
                }}
                    formatter={value => formatter?.(value) ?? value}
                />
                <Area type="monotone"
                    yAxis={0}
                    name={title}
                    dataKey={yValue}
                    stroke="var(--vai-vuado-color)"
                    fillOpacity={1}
                    fill="url(#mainColor)" />
            </AreaChart>}

            {type === 'bar' && <BarChart data={data} layout={layout}>

                <defs>
                    <linearGradient id="mainColor" x1="0" y1="0" x2="0" y2="1">
                        <stop offset="5%" stopColor="var(--vai-vuado-color)" stopOpacity={0.8} />
                        <stop offset="95%" stopColor="#8884d8" stopOpacity={0} />
                    </linearGradient>
                </defs>
                <Tooltip contentStyle={{
                    backgroundColor: 'var(--colorNeutralBackgroundAlpha)',
                    borderRadius: '4px',
                    border: '1px solid var(--colorNeutralStrokeAlpha)',
                    boxShadow: 'rgba(0, 0, 0, 0.16) 0px 1px 4px',
                    backdropFilter: 'blur(10px)',
                    WebkitBackdropFilter: 'blur(10px)',
                }}
                    formatter={value => formatter?.(value) ?? value}
                />
                <CartesianGrid strokeDasharray="5 5" stroke='var(--colorNeutralStroke1)' />

                <Bar dataKey={yValue} fill='var(--vai-vuado-color)'
                    activeBar={<Rectangle fill='var(--colorNeutralForeground2BrandPressed)' stroke='#url(mainColor)' />}
                    name={title}
                />

                <XAxis xAxisId={0} type={isVertical ? 'number' : 'category'} dataKey={isVertical ? yValue : xValue} />
                <YAxis yAxisId={0}
                    dataKey={isVertical ? xValue : yValue}
                    type={isVertical ? 'category' : 'number'}>
                    {!isVertical && <Label value={title} position={'insideBottomLeft'} angle={-90}></Label>}
                </YAxis>

            </BarChart>}
        </ResponsiveContainer>)
}

