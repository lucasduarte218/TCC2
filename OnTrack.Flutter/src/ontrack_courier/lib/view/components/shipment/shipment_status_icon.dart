import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/shipment_status_ext.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/view/components/blinking_component.dart';

class ShipmentStatusIcon extends StatelessWidget {
  final ShipmentStatus status;
  final double? size;

  const ShipmentStatusIcon({super.key, required this.status, this.size});

  @override
  Widget build(BuildContext context) {
    switch (status) {
      case ShipmentStatus.awaiting:
        return Icon(
          Icons.access_time_filled_outlined,
          size: size,
          color: ShipmentStatus.awaiting.getColor(context),
        );
      case ShipmentStatus.inTransit:
        return BlinkingComponent(
          child: Icon(
            Icons.local_shipping,
            size: size,
            color: ShipmentStatus.inTransit.getColor(context),
          ),
        );
      case ShipmentStatus.completed:
        return Icon(
          Icons.check_circle_outline,
          size: size,
          color: ShipmentStatus.completed.getColor(context),
        );
      default:
        return Icon(Icons.error_outline, color: Colors.red);
    }
  }
}
