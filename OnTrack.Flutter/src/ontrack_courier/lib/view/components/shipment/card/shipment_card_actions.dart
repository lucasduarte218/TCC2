import 'package:flutter/material.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/view/components/modals/shipment_update_status_bottom_modal.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';

class ShipmentCardActions extends StatelessWidget {
  final ShipmentViewModel _shipment;

  const ShipmentCardActions({super.key, required ShipmentViewModel shipment})
    : _shipment = shipment;

  @override
  Widget build(BuildContext context) {
    if (_shipment.status != ShipmentStatus.inTransit) {
      return const SizedBox.shrink();
    }
    return PopupMenuButton<String>(
      onSelected: (value) => _onSelected(context, value),
      itemBuilder: _menuPopupBuilder,
      iconColor: Theme.of(context).colorScheme.secondary,
      icon: const Icon(Icons.more_vert),
    );
  }

  List<PopupMenuEntry<String>> _menuPopupBuilder(BuildContext context) {
    return [
      /*const PopupMenuItem<String>(
        value: 'details',
        child: ListTile(leading: Icon(Icons.info), title: Text('Detalhes')),
      ),
      const PopupMenuDivider(),*/
      const PopupMenuItem<String>(
        value: 'status',
        child: ListTile(
          leading: Icon(Icons.done),
          title: Text('Atualizar status da entrega'),
        ),
      ),
    ];
  }

  void _onSelected(BuildContext context, String value) {
    switch (value) {
      case "details":
        //OrderDetailsBottomModal.showOrderInfoModal(context, _order);
        break;
      case "status":
        ShipmentUpdateStatusBottomModal.showUpdateShipmentStatusOptionsModal(
          context,
          _shipment,
          [ShipmentStatus.completed],
        );
        break;
    }
  }
}
