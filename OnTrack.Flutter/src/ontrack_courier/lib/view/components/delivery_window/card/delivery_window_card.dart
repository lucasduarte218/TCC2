import 'package:flutter/cupertino.dart';
import 'package:ontrack_courier/model/enums/delivery_window_status.dart';
import 'package:ontrack_courier/view/components/delivery_window/card/completed_delivery_window_card.dart';
import 'package:ontrack_courier/view/components/delivery_window/card/created_delivery_window_card.dart';
import 'package:ontrack_courier/view/components/delivery_window/card/started_delivery_window_card.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';

class DeliveryWindowCard extends StatelessWidget {
  final DeliveryWindowViewModel window;

  const DeliveryWindowCard({super.key, required viewModel})
      : window = viewModel;

  @override
  Widget build(BuildContext context) {
    switch (window.status) {
      case DeliveryWindowStatus.created:
        return CreatedDeliveryWindowCard(deliveryWindow: window);
      case DeliveryWindowStatus.inProgress:
        return StartedDeliveryWindowCard(deliveryWindow: window);
      case DeliveryWindowStatus.completed:
        return CompletedDeliveryWindowCard(deliveryWindow: window);
    }
  }
}
