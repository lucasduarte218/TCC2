import React, { useEffect, useState } from 'react';
import { format, parseISO, sub } from 'date-fns'
import localePtBr from 'date-fns/locale/pt-BR';
import { Calendar16Regular } from '@fluentui/react-icons'


import {
    Box24Regular,
    ArrowCircleDown16Filled,
    ArrowCircleUp16Filled,
} from '@fluentui/react-icons'

import {
    Caption1,
    Card,
    CardHeader,
    MenuButton,
    MenuGroup,
    MenuGroupHeader,
    MenuItemRadio,
    Subtitle1,
    Subtitle2,
    Title2,
    Title3,
} from '@fluentui/react-components';

import {
    ErrorState,
    PopupMenu,
    TopItemChartCard,
    WaveChartCard
} from 'components/export';

import api from 'services/api';
import utils from 'utils/Utils';
import "styles/DashboardPage.css"

export default function DashboardPage() {

    const topChartItems =
        [{
            name: 'Por entrega',
            title: 'Entregas',
            value: 'ordersCount',
        }, {
            name: 'Por receita',
            title: 'Receita',
            value: 'totalAmount',
            formatter: (value) => utils.formatCurrency(value)
        }]

    const [isLoading, setIsLoading] = useState(false);
    const [data, setData] = useState(null);
    const [todayData, setTodayData] = useState(null);
    const [sumData, setSumData] = useState(null);
    const [error, setError] = useState(null);
    const [days, setDays] = useState(utils.getData("DashboardDateRange", localStorage) ?? 7);

    const loadData = async () => {
        setIsLoading(true);
        setError(null);
        try {

            const options = {
                params: {
                    startDate: format(sub(new Date(), { days: days }), 'yyyy-MM-dd'),
                    endDate: format(new Date(), 'yyyy-MM-dd'),
                    groupBy: 'day',
                    limit: 10000
                }
            }
            const response = await api.get('/financial', options);
            let data = response.data.data.reportByDate;

            for (let i = 0; i < data.length; i++) {
                if (i > 0) {
                    const currentOrdersCount = data[i].ordersCount;
                    const previousOrdersCount = data[i - 1].ordersCount;

                    const currentAmount = data[i].totalAmount;
                    const previousAmount = data[i - 1].totalAmount;

                    const percentageOrderIncrease = Math.round(((currentOrdersCount - previousOrdersCount) / previousOrdersCount) * 100);
                    const percentageAmountIncrease = Math.round(((currentAmount - previousAmount) / previousAmount) * 100);

                    if (percentageOrderIncrease !== Infinity && !isNaN(percentageOrderIncrease))
                        data[i].percentageOrderIncrease = percentageOrderIncrease;
                    if (percentageAmountIncrease !== Infinity && !isNaN(percentageAmountIncrease))
                        data[i].percentageAmountIncrease = percentageAmountIncrease;
                }
                data[i].startDateFormatted = format(parseISO(data[i].startDate), "dd/MM", { locale: localePtBr })

            }

            setData(response.data.data);
        }
        catch (err) {
            setError(err);
        }
        finally {
            setIsLoading(false);
        }
    }

    useEffect(() => {
        loadData();
        utils.saveData("DashboardDateRange", days, localStorage)
    }, [days]);

    useEffect(() => {
        if (data) {
            setTodayData(data.reportByDate[data.reportByDate.length - 1]);

            const sum = data.reportByDate.reduce((acumulador, item) => {
                acumulador.ordersCount += item.ordersCount;
                acumulador.totalAmount += item.totalAmount;
                acumulador.paidAmount += item.paidAmount;
                acumulador.unpaidAmount += item.unpaidAmount;
                acumulador.paidOrdersCount += item.paidOrdersCount;
                acumulador.unpaidOrdersCount += item.unpaidOrdersCount;

                return acumulador;
            }, {
                ordersCount: 0,
                totalAmount: 0,
                paidAmount: 0,
                unpaidAmount: 0,
                paidOrdersCount: 0,
                unpaidOrdersCount: 0
            });

            sum.startDate = data.reportByDate[0].startDate;
            sum.endDate = data.reportByDate[data.reportByDate.length - 1].endDate;

            setSumData(sum);
        }
    }, [data])

    return (
        <div>
            {error
                ? (<div style={{ height: 'calc(100vh - var(--app-header-height) - 8px - 32px)' }}> <ErrorState error={error} /></div >)
                : (<div className='dashboard-page-root'>
                    {data &&
                        <div className='dashboard-page-page-title-container'>
                            <Title2>Dashboard</Title2>
                            {todayData?.startDate && <Subtitle2>{format(parseISO(todayData.startDate), "eeee, dd 'de' MMMM 'de' yyyy", { locale: localePtBr })}</Subtitle2>}
                        </div>
                    }

                    <div style={{
                        margin: '4px 0px 8px 0px',
                    }}>
                        <PopupMenu
                            checkedValues={{ 'days': [days] }}
                            onCheckedValueChange={(_, data) => {
                                setDays(data.checkedItems[0]);
                            }}
                            header={

                                <MenuButton icon={<Calendar16Regular />}>{days} dias</MenuButton>
                            }>
                            <MenuGroup change>
                                <MenuGroupHeader>Filto de data</MenuGroupHeader>
                                <MenuItemRadio value={7} name='days'>Últimos 7 dias</MenuItemRadio>
                                <MenuItemRadio value={15} name='days'>Últimos 15 dias</MenuItemRadio>
                                <MenuItemRadio value={30} name='days'>Últimos 30 dias</MenuItemRadio>
                            </MenuGroup>
                        </PopupMenu>
                    </div>

                    {todayData &&
                        <div className='dashboard-page-header-cards'>
                            <Card appearance='filled-alternative'>
                                <CardHeader image={
                                    <div style={{
                                        width: '42px',
                                        display: 'flex',
                                        justifyContent: 'center'
                                    }}>
                                        <Box24Regular color='var(--vai-vuado-color)' /></div>}
                                    header={<div>
                                        <div>
                                            <Title3>{todayData.ordersCount}</Title3>
                                        </div>
                                        Entregas hoje
                                    </div>}
                                    action={todayData.percentageOrderIncrease && <span
                                        className={todayData.percentageOrderIncrease > 0 ? 'positive' : 'negative'}>
                                        {todayData.percentageOrderIncrease > 0 ? <ArrowCircleUp16Filled /> : <ArrowCircleDown16Filled />}
                                        <Caption1>{todayData.percentageOrderIncrease && `${todayData.percentageOrderIncrease}%`}</Caption1>
                                    </span>}
                                />
                            </Card>

                            <Card appearance='filled-alternative'>
                                <CardHeader image={
                                    <div style={{ width: '42' }}>
                                        <img width={42}
                                            height={42}
                                            src='/assets/icons/money-bag.svg' /></div>}
                                    header={<div>
                                        <div>
                                            <Title3>{utils.formatCurrency(todayData.totalAmount)}</Title3>
                                        </div>
                                        Em receitas hoje
                                    </div>}
                                    action={todayData.percentageAmountIncrease && <span
                                        className={todayData.percentageAmountIncrease > 0 ? 'positive' : 'negative'}>
                                        {todayData.percentageAmountIncrease > 0 ? <ArrowCircleUp16Filled /> : <ArrowCircleDown16Filled />}
                                        <Caption1>{todayData.percentageAmountIncrease && `${todayData.percentageAmountIncrease}%`}</Caption1>
                                    </span>}
                                />
                            </Card>

                            <Card appearance='filled-alternative'>
                                <CardHeader image={
                                    <div style={{
                                        width: '42px',
                                        display: 'flex',
                                        justifyContent: 'center'
                                    }}>
                                        <Box24Regular color='var(--vai-vuado-color)' /></div>}
                                    header={<div>
                                        <div>
                                            <Title3>{sumData.ordersCount}</Title3>
                                        </div>
                                        Entregas nos últimos <span style={{ color: 'var(--colorBrandForeground1)' }}>{days} dias</span>
                                    </div>}
                                />
                            </Card>

                            <Card appearance='filled-alternative'>
                                <CardHeader image={
                                    <div style={{ width: '42' }}>
                                        <img width={42}
                                            height={42}
                                            src='/assets/icons/money-bag.svg' /></div>}
                                    header={<div>
                                        <div>
                                            <Title3>{utils.formatCurrency(sumData.totalAmount)}</Title3>
                                        </div>
                                        Em receitas nos últimos <span style={{ color: 'var(--colorBrandForeground1)' }} >{days} dias</span>
                                    </div>}
                                />
                            </Card>
                        </div>
                    }

                    <div className='dashboard-page-charts-cards'>
                        <WaveChartCard title={'Entregas'}
                            data={data?.reportByDate}
                            xValue='startDateFormatted'
                            yValue='ordersCount'
                            isLoading={isLoading} />


                        <WaveChartCard title={'Receita'}
                            data={data?.reportByDate}
                            xValue='startDateFormatted'
                            yValue='totalAmount'
                            formatter={(value) => (utils.formatCurrency(value))}
                            isLoading={isLoading} />


                        <TopItemChartCard title={'Top entregadores'}
                            data={data?.reportByUser}
                            items={topChartItems}
                            maxItems={5}
                            isLoading={isLoading} />

                        <TopItemChartCard title={'Top empresas'}
                            data={data?.reportByCompany}
                            items={topChartItems}
                            maxItems={5}
                            isLoading={isLoading} />
                    </div>

                </div>)}
        </div>)
}