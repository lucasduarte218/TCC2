import 'package:flutter/material.dart';
import 'package:maps_launcher/maps_launcher.dart';
import 'package:ontrack_courier/error_handle.dart';
import 'package:ontrack_courier/extensions/address_ext.dart';
import 'package:ontrack_courier/extensions/order_status_ext.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/view/components/modals/order_details_bottom_modal.dart';
import 'package:ontrack_courier/view/components/modals/user_notifier_snackbar.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';
import 'package:ontrack_courier/view_model/order_view_model.dart';
import 'package:provider/provider.dart';

class CreatedOrderStatusCard extends StatelessWidget {
  final OrderViewModel _order;

  const CreatedOrderStatusCard({super.key, required OrderViewModel order})
    : _order = order;

  @override
  Widget build(BuildContext context) {
    return InkWell(
      borderRadius: BorderRadius.circular(4.0),
      //splashColor: Theme.of(context).colorScheme.tertiary,
      onTap: () {
        OrderViewModel? currentOrder = Provider.of<DeliveryWindowViewModel>(
          context,
          listen: false,
        ).orders.firstOrNull;
        OrderDetailsBottomModal.showOrderInfoModal(
          context,
          _order,
          footerItems: <Widget>[
            TextButton.icon(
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
            FilledButton.icon(
              onPressed: () {
                OrderViewModel order = _order;
                Navigator.pop(context);
                INotifier notifier = UserNotifierSnackBar(
                  context: context,
                  asyncOperation: () =>
                      order.updateStatus(OrderStatus.inTransit),
                  onGoingMessage:
                      "Atualizando status do pedido #${order.orderId} ${order.description} para ${OrderStatus.inTransit.format()}",
                  onErrorMessageGetter: (e) => e.toString(),
                  onSuccessGetter: (_) {
                    return "Pedido #${order.orderId} ${order.description} atualizado para ${OrderStatus.inTransit.format()}";
                  },
                );
                notifier.initOperation();
              },
              label: const Text('Iniciar entrega'),
              icon: const Icon(Icons.start),
            ),
            if (currentOrder != null)
              Text(
                'Atenção: o pedido #${currentOrder.orderId} ${currentOrder.description} ainda está em status de entrega',
                style: TextStyle(color: Theme.of(context).colorScheme.error),
              ),
          ],
        );
      },
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.center,
        children: [
          Container(
            constraints: const BoxConstraints(minWidth: 40),
            child: Text(
              '${_order.deliveryPosition ?? 0}º',
              style: Theme.of(context).textTheme.titleLarge,
            ),
          ),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                Text(
                  _order.getDisplayName(),
                  maxLines: 3,
                  style: const TextStyle(fontSize: 16),
                ),
                Row(
                  children: [
                    Padding(
                      padding: const EdgeInsets.only(right: 4.0),
                      child: Icon(
                        Icons.access_time,
                        color: _order.status.getColor(context),
                      ),
                    ),
                    Expanded(
                      child: Text(
                        'Aguardando',
                        style: TextStyle(
                          color: _order.status.getColor(context),
                        ),
                      ),
                    ),
                  ],
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  static void _launchMapWithCoordinatesAndName(
    double latitude,
    double longitude,
    String displayName,
  ) {
    String query = "$latitude,$longitude ($displayName)";
    MapsLauncher.launchQuery(query);
  }

  static void _launchMapWithAddress(String address) {
    MapsLauncher.launchQuery(address);
  }
}
