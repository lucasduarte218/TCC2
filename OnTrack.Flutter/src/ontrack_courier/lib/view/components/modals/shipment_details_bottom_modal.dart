import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/address_ext.dart';
import 'package:ontrack_courier/extensions/shipment_status_ext.dart';
import 'package:ontrack_courier/helpers/maps_launcher.dart';
import 'package:ontrack_courier/view/components/icon_text_row.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';

class ShipmentDetailsBottomModal {
  static void showShipmentInfoModal(
    BuildContext context,
    ShipmentViewModel shipment, {
    Iterable<Widget>? footerItems,
  }) {
    showModalBottomSheet<void>(
      context: context,
      scrollControlDisabledMaxHeightRatio: 0.9,
      builder: (context) {
        return SafeArea(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              _bottomModalHeader(context, shipment),
              Flexible(
                child: SingleChildScrollView(
                  padding: const EdgeInsets.symmetric(
                    horizontal: 16.0,
                    vertical: 6.0,
                  ),
                  child: _bottomModalBody(context, shipment),
                ),
              ),
              if (footerItems != null && footerItems.isNotEmpty)
                const Divider(),
              if (footerItems != null)
                for (Widget widget in footerItems)
                  Padding(
                    padding: const EdgeInsets.fromLTRB(16.0, 0.0, 16.0, 2.0),
                    child: SizedBox(width: double.infinity, child: widget),
                  ),
            ],
          ),
        );
      },
    );
  }

  static Widget _bottomModalHeader(
    BuildContext context,
    ShipmentViewModel shipment,
  ) => Container(
    padding: const EdgeInsets.fromLTRB(16, 4.0, 16, 0.0),
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        const Center(child: Icon(Icons.horizontal_rule)),
        Text(
          shipment.description,
          style: const TextStyle(fontSize: 24, fontWeight: FontWeight.bold),
        ),
        const Padding(padding: EdgeInsets.all(2.0)),
        Row(
          mainAxisAlignment: MainAxisAlignment.spaceBetween,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  shipment.type.format(),
                  style: TextStyle(
                    overflow: TextOverflow.ellipsis,
                    color: Theme.of(
                      context,
                    ).colorScheme.onSurface.withAlpha((0.7 * 255).toInt()),
                  ),
                ),
                Text(
                  shipment.status.format(),
                  style: TextStyle(
                    overflow: TextOverflow.ellipsis,
                    color: shipment.status.getColor(context),
                  ),
                ),
              ],
            ),
          ],
        ),
        const Divider(),
      ],
    ),
  );

  static Widget _bottomModalBody(
    BuildContext context,
    ShipmentViewModel shipment,
  ) {
    return ListBody(
      children: [
        IconTextRow(
          iconData: Icons.compare_arrows_sharp,
          label: "Tipo",
          text: shipment.type.format(),
        ),
        if (shipment.address.format().isNotEmpty)
          IconTextRow(
            iconData: Icons.place,
            label: "Endereço",
            text: shipment.address.format(),
            maxLines: 3,
            onTap: () => MapHelper.tryLaunchMap(
              context,
              shipment.address,
              shipment.getDisplayName(),
            ),
          ),
        IconTextRow(
          iconData: Icons.access_time_filled,
          label: "Status",
          text: shipment.status.format(),
        ),
      ],
    );
  }
}
