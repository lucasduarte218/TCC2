import 'package:flutter/material.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/extensions/delivery_window_status_ext.dart';
import 'package:ontrack_courier/extensions/order_status_ext.dart';
import 'package:ontrack_courier/model/enums/delivery_window_status.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/view/components/blinking_component.dart';
import 'package:ontrack_courier/view/components/shipment/shipments_delivery_timeline.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';

class DeliveryWindowDetailsModal {
  static void showDeliveryWindowInfoModal(
    BuildContext context,
    DeliveryWindowViewModel deliveryWindow, {
    Iterable<Widget>? footerItems,
  }) {
    final detailsFuture = _loadDeliveryWindowDetails(
      deliveryWindow.deliveryWindowId,
    );
    showModalBottomSheet<void>(
      context: context,
      scrollControlDisabledMaxHeightRatio: 0.9,
      builder: (context) {
        return FutureBuilder<DeliveryWindowViewModel>(
          future: detailsFuture,
          builder: (builder, snapshot) =>
              _buildContent(context, snapshot, footerItems),
        );
      },
    );
  }

  static Widget _buildContent(
    BuildContext context,
    AsyncSnapshot<DeliveryWindowViewModel> snapshot,
    footerItems,
  ) {
    if (snapshot.connectionState == ConnectionState.waiting) {
      return const Center(child: CircularProgressIndicator());
    } else if (snapshot.hasError) {
      return Center(child: Text("Erro ao carregar detalhes.${snapshot.error}"));
    } else if (!snapshot.hasData) {
      return const Center(child: Text("Nenhum dado encontrado."));
    }

    final deliveryWindow = snapshot.data!;
    return SafeArea(
      child: Column(
        mainAxisSize: MainAxisSize.min,
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Center(
            child: Padding(
              padding: const EdgeInsets.fromLTRB(16.0, 4.0, 16.0, 4.0),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  const Icon(Icons.horizontal_rule),
                  Text(
                    'Rota: #${deliveryWindow.deliveryWindowId} ${deliveryWindow.description}',
                    textAlign: TextAlign.center,
                    maxLines: 2,
                    style: const TextStyle(
                      fontSize: 24,
                      fontWeight: FontWeight.bold,
                    ),
                  ),
                  Padding(
                    padding: const EdgeInsets.symmetric(horizontal: 12.0),
                    child: Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        Expanded(
                          child: Text(
                            '${deliveryWindow.shipments.length} pedido(s)',
                            style: TextStyle(
                              color: Theme.of(context).colorScheme.primary,
                            ),
                          ),
                        ),
                        Row(
                          children: [
                            if (deliveryWindow.status ==
                                DeliveryWindowStatus.inProgress)
                              BlinkingComponent(
                                child: Padding(
                                  padding: const EdgeInsets.symmetric(
                                    horizontal: 4.0,
                                  ),
                                  child: Icon(
                                    Icons.fiber_manual_record,
                                    color: _getStatusColor(
                                      context,
                                      deliveryWindow.status,
                                    ),
                                  ),
                                ),
                              ),
                            Text(
                              deliveryWindow.status.format(),
                              style: TextStyle(
                                color: _getStatusColor(
                                  context,
                                  deliveryWindow.status,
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
            ),
          ),
          const Divider(),
          Flexible(
            child: SingleChildScrollView(
              padding: const EdgeInsets.symmetric(horizontal: 16.0),
              child: deliveryWindow.shipments.isEmpty
                  ? const Center(
                      child: Padding(
                        padding: EdgeInsets.symmetric(
                          horizontal: 20.0,
                          vertical: 12.0,
                        ),
                        child: Text(
                          textAlign: TextAlign.center,
                          'Ainda não há nenhum pedido cadastrado nesta rota',
                        ),
                      ),
                    )
                  : ShipmentDeliveryTimeline(
                      shipments: deliveryWindow.shipments,
                    ),
            ),
          ),
          if (footerItems != null && footerItems.isNotEmpty) const Divider(),
          if (footerItems != null)
            for (Widget widget in footerItems)
              Padding(
                padding: const EdgeInsets.fromLTRB(16.0, 0.0, 16.0, 6.0),
                child: SizedBox(width: double.infinity, child: widget),
              ),
        ],
      ),
    );
  }

  static Future<DeliveryWindowViewModel> _loadDeliveryWindowDetails(
    int deliveryWindowId,
  ) async {
    final apiService = OnTrackApiService();
    return DeliveryWindowViewModel(
      deliveryWindow: await apiService.getDeliveryWindow(deliveryWindowId),
      statusUpdateCallback: (d) => {},
    );
  }

  static Color _getStatusColor(
    BuildContext context,
    DeliveryWindowStatus status,
  ) {
    switch (status) {
      case DeliveryWindowStatus.created:
        return OrderStatus.created.getColor(context);
      case DeliveryWindowStatus.inProgress:
        return OrderStatus.inTransit.getColor(context);
      case DeliveryWindowStatus.completed:
        return OrderStatus.delivered.getColor(context);
    }
  }
}
