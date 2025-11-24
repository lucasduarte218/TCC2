import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/shipment_status_ext.dart';
import 'package:ontrack_courier/view/components/shipment/card/shipment_card_actions.dart';
import 'package:ontrack_courier/view/components/shipment/shipment_status_icon.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';

class ShipmentCardHeader extends StatelessWidget {
  final ShipmentViewModel _shipment;

  const ShipmentCardHeader({super.key, required ShipmentViewModel shipment})
    : _shipment = shipment;

  @override
  Widget build(BuildContext context) {
    return ListTile(
      contentPadding: EdgeInsets.fromLTRB(18.0, 0.0, 8.0, 0),
      enabled: true,
      leading: Text(
        '${_shipment.orderId}',
        style: Theme.of(context).textTheme.titleLarge,
      ),
      title: Text(_shipment.description, overflow: TextOverflow.ellipsis),
      subtitle: Row(
        children: [
          Padding(
            padding: const EdgeInsets.only(right: 4.0),
            child: ShipmentStatusIcon(status: _shipment.status),
          ),
          Text(
            _shipment.status.format(),
            style: TextStyle(color: _shipment.status.getColor(context)),
          ),
        ],
      ),
      trailing: ShipmentCardActions(shipment: _shipment),
    );
  }
}
