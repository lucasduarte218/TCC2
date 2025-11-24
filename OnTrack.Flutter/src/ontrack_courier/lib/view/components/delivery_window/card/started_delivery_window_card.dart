import 'package:flutter/material.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/view/components/blinking_component.dart';
import 'package:ontrack_courier/view/components/modals/delivery_window_details_bottom_modal.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';

class StartedDeliveryWindowCard extends StatefulWidget {
  final DeliveryWindowViewModel deliveryWindow;

  const StartedDeliveryWindowCard({super.key, required this.deliveryWindow});

  @override
  State<StartedDeliveryWindowCard> createState() =>
      _StartedDeliveryWindowCardState();
}

class _StartedDeliveryWindowCardState extends State<StartedDeliveryWindowCard> {
  late DeliveryWindowViewModel _window;

  @override
  void initState() {
    super.initState();
    _window = widget.deliveryWindow;
  }

  @override
  Widget build(BuildContext context) {
    return Card(
      color: Theme.of(context).colorScheme.primaryContainer,
      child: Padding(
        padding: const EdgeInsets.symmetric(horizontal: 16.0, vertical: 8.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            ListTile(
              contentPadding: EdgeInsets.zero,
              shape: RoundedRectangleBorder(
                  borderRadius: BorderRadius.circular(4.0)),
              onTap: () =>
                  DeliveryWindowDetailsModal.showDeliveryWindowInfoModal(
                      context, _window),
              title:
                  Text('#${_window.deliveryWindowId} ${_window.description}'),
              subtitle: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    children: [
                      BlinkingComponent(
                        child: Icon(
                          Icons.fiber_manual_record_rounded,
                          color:
                              Theme.of(context).colorScheme.onPrimaryContainer,
                        ),
                      ),
                      Text(
                        'Rota em progresso',
                        style: TextStyle(
                          color:
                              Theme.of(context).colorScheme.onPrimaryContainer,
                        ),
                      ),
                      Expanded(
                        child: Padding(
                          padding: const EdgeInsets.only(left: 8.0),
                          child: Text(
                            '${_window.shipments.where((s) => [
                                  ShipmentStatus.awaiting,
                                  ShipmentStatus.inTransit
                                ].contains(s.status)).length} pedidos pendentes',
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
    );
  }
}
