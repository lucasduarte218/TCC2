import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/delivery_window_status_ext.dart';
import 'package:ontrack_courier/extensions/order_status_ext.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/view/components/blinking_component.dart';
import 'package:ontrack_courier/view/components/modals/delivery_window_details_bottom_modal.dart';
import 'package:ontrack_courier/view/components/modals/user_notifier_snackbar.dart';
import 'package:ontrack_courier/view/components/shipment/card/shipment_card.dart';
import 'package:ontrack_courier/view_model/delivery_manager.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';
import 'package:provider/provider.dart';

class CurrentDeliveryWindowPage extends StatelessWidget {
  const CurrentDeliveryWindowPage({super.key});

  @override
  Widget build(BuildContext context) {
    return RefreshIndicator(
      onRefresh: context.read<DeliveryManager>().refreshItem,
      child: Selector<DeliveryManager, DeliveryWindowViewModel?>(
        selector: (_, provider) => provider.currentDeliveryWindow,
        shouldRebuild: (previous, next) => previous != next,
        builder: (_, currentWindow, __) {
          if (currentWindow == null) {
            return Stack(
              children: [
                ListView(
                  physics: const AlwaysScrollableScrollPhysics(),
                  children: [Container()],
                ),
                const Center(
                  child: Padding(
                    padding: EdgeInsets.all(12.0),
                    child: Text('Nenhuma rota ativa no momento'),
                  ),
                ),
              ],
            );
          }
          return ChangeNotifierProvider.value(
            value: currentWindow,
            child: Consumer<DeliveryWindowViewModel>(
              builder: (context, viewModel, child) =>
                  CurrentDeliveryWindowCard(deliveryWindow: viewModel),
            ),
          );
        },
      ),
    );
  }
}

class CurrentDeliveryWindowCard extends StatelessWidget {
  final DeliveryWindowViewModel deliveryWindow;

  const CurrentDeliveryWindowCard({super.key, required this.deliveryWindow});

  @override
  Widget build(BuildContext context) {
    return ListView(
      padding: const EdgeInsets.fromLTRB(6.0, 0.0, 6.0, 12.0),
      children: [
        _deliveryWindowHeader(context),
        ...deliveryWindow.shipments.map((s) => ShipmentCard(shipment: s)),
      ],
    );
  }

  _deliveryWindowHeader(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: 8.0),
      child: Row(
        mainAxisAlignment: MainAxisAlignment.spaceBetween,
        crossAxisAlignment: CrossAxisAlignment.end,
        children: [
          Expanded(
            child: InkWell(
              onTap: () {
                DeliveryWindowDetailsModal.showDeliveryWindowInfoModal(
                  context,
                  deliveryWindow,
                );
              },
              child: Text(
                deliveryWindow.getDisplayName(),
                style: Theme.of(context).textTheme.titleLarge,
                overflow: TextOverflow.fade,
                maxLines: 2,
              ),
            ),
          ),
          BlinkingComponent(
            child: Text(
              deliveryWindow.status.format(),
              style: TextStyle(
                fontSize: Theme.of(context).textTheme.labelLarge?.fontSize,
                color: OrderStatus.inTransit.getColor(context),
              ),
            ),
          ),
        ],
      ),
    );
  }

  _currentShipment(BuildContext context, ShipmentViewModel shipment) {
    return Column(
      children: [
        Card(
          elevation: 4.0,
          color: Theme.of(context).colorScheme.primaryContainer,
          child: InkWell(
            child: Padding(
              padding: const EdgeInsets.symmetric(
                horizontal: 18.0,
                vertical: 12.0,
              ),
              child: ShipmentCard(shipment: deliveryWindow.currentShipment!),
            ),
          ),
        ),
      ],
    );
  }

  _shipmentCard(context, ShipmentViewModel shipment) {
    return ShipmentCard(shipment: shipment);
  }

  _shipmentCard3(context, ShipmentViewModel shipment) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.symmetric(horizontal: 18.0, vertical: 12.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            ShipmentCard(shipment: shipment),
            Container(
              width: double.infinity,
              constraints: const BoxConstraints(maxWidth: 360),
              child: ElevatedButton.icon(
                onPressed: () async {
                  INotifier notifier = UserNotifierSnackBar(
                    context: context,
                    asyncOperation: () =>
                        shipment.updateStatus(ShipmentStatus.inTransit),
                    onGoingMessage:
                        "Iniciando entrega do pedido ${shipment.description}",
                    onErrorMessageGetter: (e) => e.toString(),
                    onSuccessGetter: (_) {
                      return "Entrega do ${shipment.description} iniciada";
                    },
                  );
                  notifier.initOperation();
                },
                icon: const Icon(Icons.start),
                label: const Text('Iniciar entrega'),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
