import 'package:flutter/material.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/extensions/date_time_ext.dart';
import 'package:ontrack_courier/extensions/order_status_ext.dart';
import 'package:ontrack_courier/extensions/set_state_extension.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/model/order_status_historic.dart';
import 'package:timelines_plus/timelines_plus.dart';

class OrderStatusTimeline extends StatefulWidget {
  final int orderId;

  const OrderStatusTimeline({super.key, required this.orderId});

  @override
  _OrderStatusTimelineState createState() => _OrderStatusTimelineState();
}

class _OrderStatusTimelineState extends State<OrderStatusTimeline> {
  final apiService = OnTrackApiService();
  OrderStatusHistoryList? history;
  bool isLoading = true;
  bool isOnError = false;

  @override
  void initState() {
    super.initState();
    fetchHistoryItems();
  }

  Future<void> fetchHistoryItems() async {
    try {
      setStateIfMounted(() {
        isLoading = true;
        isOnError = false;
      });
      var response = await apiService.getOrderHistory(widget.orderId);
      setStateIfMounted(() {
        history = response;
      });
    } catch (e) {
      setStateIfMounted(() {
        isOnError = true;
      });
    } finally {
      setStateIfMounted(() {
        isLoading = false;
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    if (isLoading) {
      return const Padding(
        padding: EdgeInsets.symmetric(horizontal: 12.0, vertical: 32.0),
        child: Center(child: CircularProgressIndicator()),
      );
    }

    if (isOnError) {
      return Padding(
        padding: const EdgeInsets.all(32.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Text(
              "Erro ao carregar o histórico. Tente novamente",
              textAlign: TextAlign.center,
              style: TextStyle(
                color: Colors.black.withOpacity(0.7),
                fontStyle: FontStyle.italic,
              ),
            ),
            ElevatedButton(
              onPressed: fetchHistoryItems,
              child: const Text('Tente novamente'),
            ),
          ],
        ),
      );
    }

    if (history == null || history!.histories.isEmpty) {
      return const Center(child: Text("Nenhum item no histórico"));
    }
    final histories = history!.histories;

    return Timeline.tileBuilder(
      shrinkWrap: true,
      theme: TimelineThemeData(nodePosition: 0.5),
      physics: const NeverScrollableScrollPhysics(),
      builder: TimelineTileBuilder.connected(
        contentsAlign: ContentsAlign.reverse,
        oppositeContentsBuilder: (context, index) => Padding(
          padding: const EdgeInsets.all(18.0),
          child: Text(
            histories[index].status.format(),
            style: TextStyle(color: histories[index].status.getColor(context)),
          ),
        ),
        contentsBuilder: (context, index) => Padding(
          padding: const EdgeInsets.symmetric(horizontal: 16.0, vertical: 24.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.end,
            children: [
              Text(histories[index].user!.name, textAlign: TextAlign.end),
              Text(
                histories[index].date.format("dd/MM/yyyy HH:mm"),
                textAlign: TextAlign.end,
                style: TextStyle(
                  fontSize: 13,
                  color: Theme.of(
                    context,
                  ).colorScheme.onSurface.withOpacity(0.6),
                ),
              ),
            ],
          ),
        ),
        indicatorBuilder: (context, index) {
          return DotIndicator(
            color: histories[index].status.getColor(context),
            child: Padding(
              padding: const EdgeInsets.all(8.0),
              child: _getIndicatorIcon(histories[index].status),
            ),
          );
        },
        connectorBuilder: (context, index, ___) => SolidLineConnector(
          color: histories[index].status.getColor(context),
          thickness: 4,
        ),
        itemCount: histories.length,
      ),
    );
  }

  Widget _getIndicatorIcon(OrderStatus status) {
    //Color color = status.getColor();
    Color color = Theme.of(context).colorScheme.background;

    switch (status) {
      case OrderStatus.created:
        return Icon(Icons.create, color: color);
      case OrderStatus.inTransit:
        return Icon(Icons.local_shipping, color: color);
      case OrderStatus.delivered:
        return Icon(Icons.check_circle, color: color);
      case OrderStatus.canceled:
        return Icon(Icons.cancel, color: color);
      case OrderStatus.deliveryFail:
        return Icon(Icons.warning, color: color);
    }
  }
}
