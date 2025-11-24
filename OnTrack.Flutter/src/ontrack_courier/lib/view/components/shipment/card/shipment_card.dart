import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/custom_theme_data.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/view/components/modals/shipment_details_bottom_modal.dart';
import 'package:ontrack_courier/view/components/modals/shipment_update_status_bottom_modal.dart';
import 'package:ontrack_courier/view/components/shipment/card/shipment_card_body.dart';
import 'package:ontrack_courier/view/components/shipment/card/shipment_card_footer.dart';
import 'package:ontrack_courier/view/components/shipment/card/shipment_card_header.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';

class ShipmentCard extends StatelessWidget {
  final ShipmentViewModel _shipment;

  const ShipmentCard({super.key, required ShipmentViewModel shipment})
    : _shipment = shipment;

  @override
  Widget build(BuildContext context) {
    return Card(
      elevation: _shipment.status == ShipmentStatus.inTransit ? 4.0 : 1.0,
      color: Theme.of(
        context,
      ).getShipmentStatusBackgroundColor(_shipment.status),
      child: InkWell(
        borderRadius: BorderRadius.all(Radius.circular(8.0)),
        onTap: () => ShipmentDetailsBottomModal.showShipmentInfoModal(
          context,
          _shipment,
          footerItems: [
            ShipmentCardFooter(shipment: _shipment, showDivider: false),
            if (_shipment.status == ShipmentStatus.inTransit)
              _updateStatus(context),
          ],
        ),
        child: Column(
          children: [
            ShipmentCardHeader(shipment: _shipment),
            ShipmentCardBody(shipment: _shipment),
            ShipmentCardFooter(
              shipment: _shipment,
              showDivider: _shipment.status != ShipmentStatus.completed,
              padding: EdgeInsets.fromLTRB(12, 0, 12, 8),
            ),
          ],
        ),
      ),
    );
  }

  _updateStatus(BuildContext context) {
    return TextButton.icon(
      label: const Text('Atualizar status da entrega'),
      icon: const Icon(Icons.refresh),
      onPressed: () {
        ShipmentUpdateStatusBottomModal.showUpdateShipmentStatusOptionsModal(
          context,
          _shipment,
          [ShipmentStatus.completed],
        );
        //Navigator.of(context).pop();
      },
    );
  }
}
