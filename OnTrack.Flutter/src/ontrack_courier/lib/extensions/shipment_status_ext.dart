import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/custom_theme_data.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/model/enums/shipment_type.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';

extension ShipmentStatusExtension on ShipmentStatus {
  String format() {
    switch (this) {
      case ShipmentStatus.awaiting:
        return "Aguardando";
      case ShipmentStatus.inTransit:
        return "Em trânsito";
      case ShipmentStatus.completed:
        return "Concluído";
      case ShipmentStatus.cancelled:
        return "Cancelado";
      case ShipmentStatus.failed:
        return "Falha na entrega";
    }
  }

  Color getColor(BuildContext context, {bool? isDarkMode}) {
    return Theme.of(
      context,
    ).getShipmentStatusColor(this, isDarkMode: isDarkMode);
  }
}

extension ShipmentExtension on ShipmentViewModel {
  String getDisplayName() => '#$orderId $description';
}

extension ShipmentTypeExtension on ShipmentType {
  String format() {
    switch (this) {
      case ShipmentType.delivery:
        return "Entrega";
      case ShipmentType.pickup:
        return "Coleta";
    }
  }
}
