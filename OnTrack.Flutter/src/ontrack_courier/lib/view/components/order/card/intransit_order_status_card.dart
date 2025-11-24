import 'package:flutter/material.dart';
import 'package:maps_launcher/maps_launcher.dart';
import 'package:ontrack_courier/error_handle.dart';
import 'package:ontrack_courier/extensions/address_ext.dart';
import 'package:ontrack_courier/extensions/order_status_ext.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/view/components/blinking_component.dart';
import 'package:ontrack_courier/view/components/icon_text_row.dart';
import 'package:ontrack_courier/view/components/modals/order_details_bottom_modal.dart';
import 'package:ontrack_courier/view/components/modals/order_update_status_bottom_modal.dart';
import 'package:ontrack_courier/view_model/order_view_model.dart';

class InTransitOrderCard extends StatelessWidget {
  final OrderViewModel _order;

  const InTransitOrderCard({super.key, required OrderViewModel order})
    : _order = order;

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        Text(_order.getDisplayName(), style: const TextStyle(fontSize: 16)),
        Row(
          children: [
            Padding(
              padding: const EdgeInsets.only(right: 4.0),
              child: Icon(
                Icons.delivery_dining,
                color: OrderStatus.inTransit.getColor(context),
              ),
            ),
            BlinkingComponent(
              duration: const Duration(seconds: 1),
              child: Text(
                'Entregando',
                style: TextStyle(
                  color: OrderStatus.inTransit.getColor(context),
                ),
              ),
            ),
          ],
        ),
        if (_order.origin.format().isNotEmpty)
          IconTextRow(
            iconData: Icons.start,
            label: 'De',
            maxLines: 3,
            text: _order.origin.format(),
          ),
        if (_order.destination.format().isNotEmpty)
          IconTextRow(
            iconData: Icons.place,
            label: 'Para',
            maxLines: 3,
            text: _order.destination.format(),
          ),
        Row(
          children: [
            Expanded(
              child: SizedBox(
                width: double.infinity,
                child: FilledButton.icon(
                  onPressed: () {
                    if (_order.destination?.latitude != null &&
                        _order.destination?.longitude != null) {
                      String displayName = _order.description;
                      double latitude = _order.destination!.latitude!;
                      double longitude = _order.destination!.longitude!;
                      _launchMapWithCoordinatesAndName(
                        latitude,
                        longitude,
                        displayName,
                      );
                    }
                    if (_order.destination.format().isNotEmpty) {
                      _launchMapWithAddress(_order.destination.format());
                    } else {
                      ErrorHandle.errorHandling(
                        context,
                        "Não há endereço cadastrado neste pedido",
                      );
                    }
                  },
                  label: const Text('Abrir no Mapa'),
                  icon: const Icon(Icons.map_outlined),
                ),
              ),
            ),
            PopupMenuButton<String>(
              onSelected: (value) {
                switch (value) {
                  case "details":
                    OrderDetailsBottomModal.showOrderInfoModal(context, _order);
                    break;
                  case "status":
                    OrderUpdateStatusBottomModal.showUpdateOrderStatusOptionsModal(
                      context,
                      _order,
                      [OrderStatus.deliveryFail, OrderStatus.delivered],
                    );
                    break;
                }
              },
              itemBuilder: (context) => <PopupMenuEntry<String>>[
                /*const PopupMenuItem<String>(
                  value: 'details',
                  child: ListTile(
                    leading: Icon(Icons.info),
                    title: Text('Detalhes'),
                  ),
                ),
                const PopupMenuDivider(),*/
                const PopupMenuItem<String>(
                  value: 'status',
                  child: ListTile(
                    leading: Icon(Icons.done),
                    title: Text('Atualizar status da entrega'),
                  ),
                ),
              ],
              iconColor: Theme.of(context).colorScheme.secondary,
              icon: const Icon(Icons.more_horiz),
            ),
          ],
        ),
      ],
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
