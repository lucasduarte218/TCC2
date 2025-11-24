import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/address_ext.dart';
import 'package:ontrack_courier/extensions/custom_theme_data.dart';
import 'package:ontrack_courier/extensions/order_status_ext.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/view/components/flippable_container.dart';
import 'package:ontrack_courier/view/components/icon_text_row.dart';
import 'package:ontrack_courier/view/components/modals/order_details_bottom_modal.dart';
import 'package:ontrack_courier/view_model/order_view_model.dart';
import 'package:timelines_plus/timelines_plus.dart';

const kTileHeight = 50.0;

class OrderDeliveryTimeline extends StatefulWidget {
  final List<OrderViewModel> orders;

  const OrderDeliveryTimeline({super.key, required this.orders});

  @override
  State<OrderDeliveryTimeline> createState() => _OrderDeliveryTimelineState();
}

class _OrderDeliveryTimelineState extends State<OrderDeliveryTimeline> {
  @override
  Widget build(BuildContext context) {
    final data = widget.orders;
    return Timeline.tileBuilder(
      shrinkWrap: true,
      physics: const NeverScrollableScrollPhysics(),
      padding: const EdgeInsets.only(bottom: 6.0),
      theme: TimelineThemeData(nodePosition: 0.0),
      builder: TimelineTileBuilder.connected(
        itemExtentBuilder: (_, __) => kTileHeight + 100,
        itemCount: data.length,
        contentsBuilder: (context, index) {
          return Card(
            //margin: const EdgeInsets.only(left: 6.0, top: 6.0, bottom: 6.0),
            color: Theme.of(
              context,
            ).getOrderStatusBackgroundColor(data[index].status),
            elevation: 3.0,
            child: InkWell(
              splashColor: Colors.black12,
              borderRadius: const BorderRadius.all(Radius.circular(8.0)),
              onTap: () => OrderDetailsBottomModal.showOrderInfoModal(
                context,
                data[index],
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                mainAxisAlignment: MainAxisAlignment.center,
                children: [
                  Padding(
                    padding: const EdgeInsets.all(12.0),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          textAlign: TextAlign.start,
                          '#${data[index].orderId} ${data[index].description}',
                          overflow: TextOverflow.ellipsis,
                          style: const TextStyle(
                            fontWeight: FontWeight.bold,
                            fontSize: 16,
                          ),
                          maxLines: 1,
                        ),
                        IconTextRow(
                          iconData: Icons.start,
                          iconColor: Theme.of(context).colorScheme.onSurface,
                          label: 'Origem',
                          maxLines: 1,
                          text: data[index].origin.format(),
                        ),
                        IconTextRow(
                          iconData: Icons.place,
                          iconColor: Theme.of(context).colorScheme.onSurface,
                          label: 'Destino',
                          maxLines: 2,
                          text: data[index].destination.format(),
                        ),
                      ],
                    ),
                  ),
                ],
              ),
            ),
          );
        },
        connectorBuilder: (context, index, __) {
          if (data[index].status != OrderStatus.delivered) {
            return const DashedLineConnector(
              color: Colors.grey,
              indent: 2,
              gap: 5,
              thickness: 4,
            );
          } else {
            return SolidLineConnector(
              color: data[index].status.getColor(context),
              thickness: 4,
            );
          }
        },
        indicatorBuilder: (context, index) {
          return DotIndicator(
            color: Colors.transparent,
            child: Padding(
              padding: const EdgeInsets.all(2),
              child: FlippableContainer(
                size: 50.0,
                radius: 25.0,
                initialSide: InitialSide.front,
                backBackgroundColor: data[index].status.getColor(context),
                frontBackgroundColor: data[index].status.getColor(context),
                frontChild: Center(
                  child: Icon(
                    _getIndicatorIcon(data[index].status),
                    size: 25,
                    color: Theme.of(context).colorScheme.background,
                  ),
                ),
                backChild: Center(
                  child: Text(
                    '${data[index].deliveryPosition != null ? (data[index].deliveryPosition!) : ''}',
                    style: TextStyle(
                      color: Theme.of(context).colorScheme.background,
                      fontWeight: FontWeight.bold,
                      fontSize: 20,
                    ),
                  ),
                ),
              ),
            ),
          );
        },
      ),
    );
  }

  IconData _getIndicatorIcon(OrderStatus status) {
    switch (status) {
      case OrderStatus.created:
        return Icons.create;
      case OrderStatus.inTransit:
        return Icons.local_shipping;
      case OrderStatus.delivered:
        return Icons.check_circle;
      case OrderStatus.canceled:
        return Icons.cancel;
      case OrderStatus.deliveryFail:
        return Icons.warning;
    }
  }
}
