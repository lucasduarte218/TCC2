import 'package:flutter/material.dart';
import 'package:maps_launcher/maps_launcher.dart';
import 'package:ontrack_courier/error_handle.dart';
import 'package:ontrack_courier/extensions/address_ext.dart';
import 'package:ontrack_courier/extensions/shipment_status_ext.dart';
import 'package:ontrack_courier/view/components/icon_text_row.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';

class ShipmentCardBody extends StatelessWidget {
  final ShipmentViewModel _shipment;

  const ShipmentCardBody({super.key, required ShipmentViewModel shipment})
    : _shipment = shipment;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.fromLTRB(18.0, 0.0, 18.0, 4.0),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          IconTextRow(
            iconData: Icons.compare_arrows,
            label: 'Tipo',
            text: _shipment.type.format(),
          ),
          if (_shipment.address.format().isNotEmpty)
            IconTextRow(
              iconData: Icons.place,
              label: 'Endereço',
              maxLines: 3,
              text: _shipment.address.format(),
              onTap: () {
                if (_shipment.address.latitude != null &&
                    _shipment.address.longitude != null) {
                  String displayName = _shipment.getDisplayName();
                  double latitude = _shipment.address.latitude!;
                  double longitude = _shipment.address.longitude!;
                  _launchMapWithCoordinatesAndName(
                    latitude,
                    longitude,
                    displayName,
                  );
                }
                if (_shipment.address.format().isNotEmpty) {
                  _launchMapWithAddress(_shipment.address.format());
                } else {
                  ErrorHandle.errorHandling(
                    context,
                    "Não há endereço cadastrado neste envio",
                  );
                }
              },
            ),
        ],
      ),
    );
  }

  void _launchMapWithCoordinatesAndName(
    double latitude,
    double longitude,
    String displayName,
  ) {
    String query = "$latitude,$longitude ($displayName)";
    MapsLauncher.launchQuery(query);
  }

  void _launchMapWithAddress(String address) {
    MapsLauncher.launchQuery(address);
  }
}
