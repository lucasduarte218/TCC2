import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/custom_theme_data.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';
import 'package:ontrack_courier/view_model/order_view_model.dart';

extension OrderStatusExtension on OrderStatus {
  String format() {
    switch (this) {
      case OrderStatus.created:
        return "Criado";
      case OrderStatus.inTransit:
        return "Em trânsito";
      case OrderStatus.delivered:
        return "Entregue";
      case OrderStatus.canceled:
        return "Cancelado";
      case OrderStatus.deliveryFail:
        return "Falha na entrega";
    }
  }

  Color getColor(BuildContext context, {bool? isDarkMode}) {
    return Theme.of(context).getOrderStatusColor(this, isDarkMode: isDarkMode);
  }
}

extension OrderExtension on OrderViewModel {
  String getDisplayName() => '#$orderId $description';
}

extension DeliveryWindowExtension on DeliveryWindowViewModel {
  String getDisplayName() => '#$deliveryWindowId $description';
}
