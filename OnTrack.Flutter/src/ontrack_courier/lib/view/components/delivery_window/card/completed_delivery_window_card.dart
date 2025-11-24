import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/order_status_ext.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/view/components/modals/delivery_window_details_bottom_modal.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';

class CompletedDeliveryWindowCard extends StatelessWidget {
  final DeliveryWindowViewModel _window;

  const CompletedDeliveryWindowCard(
      {super.key, required DeliveryWindowViewModel deliveryWindow})
      : _window = deliveryWindow;

  @override
  Widget build(BuildContext context) {
    return Card(
      child: InkWell(
        onTap: () => DeliveryWindowDetailsModal.showDeliveryWindowInfoModal(
            context, _window),
        borderRadius: BorderRadius.circular(8.0),
        child: Padding(
          padding: const EdgeInsets.symmetric(horizontal: 16.0, vertical: 8.0),
          child: ListTile(
            contentPadding: EdgeInsets.zero,
            selected: false,
            title: Text('#${_window.deliveryWindowId} ${_window.description}'),
            subtitle: Text(
              'Rota finalizada',
              style: TextStyle(color: OrderStatus.delivered.getColor(context)),
            ),
          ),
        ),
      ),
    );
  }
}
