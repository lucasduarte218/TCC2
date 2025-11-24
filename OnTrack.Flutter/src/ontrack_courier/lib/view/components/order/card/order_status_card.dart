import 'package:flutter/material.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/view/components/order/card/created_order_status_card.dart';
import 'package:ontrack_courier/view/components/order/card/intransit_order_status_card.dart';
import 'package:ontrack_courier/view_model/order_view_model.dart';

class OrderStatusCard extends StatelessWidget {
  final OrderViewModel _order;

  const OrderStatusCard({super.key, required OrderViewModel order})
      : _order = order;

  @override
  Widget build(BuildContext context) {
    switch (_order.status) {
      case OrderStatus.created:
        return CreatedOrderStatusCard(order: _order);
      case OrderStatus.inTransit:
        return InTransitOrderCard(order: _order);
      default:
        return const Text('Ainda não implementado');
    }
  }
}
