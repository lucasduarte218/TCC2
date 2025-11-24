import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/address_ext.dart';
import 'package:ontrack_courier/extensions/custom_theme_data.dart';
import 'package:ontrack_courier/extensions/shipment_status_ext.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/view/components/flippable_container.dart';
import 'package:ontrack_courier/view/components/icon_text_row.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';
import 'package:timelines_plus/timelines_plus.dart';

const kTileHeight = 12.0;

class ShipmentDeliveryTimeline extends StatefulWidget {
  final List<ShipmentViewModel> shipments;

  const ShipmentDeliveryTimeline({super.key, required this.shipments});

  @override
  State<ShipmentDeliveryTimeline> createState() =>
      _ShipmentDeliveryTimelineState();
}

class _ShipmentDeliveryTimelineState extends State<ShipmentDeliveryTimeline> {
  @override
  Widget build(BuildContext context) {
    final data = widget.shipments;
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
            color: Theme.of(
              context,
            ).getShipmentStatusBackgroundColor(data[index].status),
            elevation: 3.0,
            child: InkWell(
              splashColor: Colors.black12,
              borderRadius: const BorderRadius.all(Radius.circular(8.0)),
              onTap: () => {},
              //onTap: () => ShipmentDetailsBottomModal.showShipmentInfoModal(context, data[index]),
              child: Padding(
                padding: const EdgeInsets.all(12.0),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      data[index].getDisplayName(),
                      style: const TextStyle(
                        fontWeight: FontWeight.bold,
                        fontSize: 16,
                      ),
                      maxLines: 1,
                      overflow: TextOverflow.ellipsis,
                    ),
                    IconTextRow(
                      iconData: Icons.place,
                      iconColor: Theme.of(context).colorScheme.onSurface,
                      label: 'Endereço',
                      maxLines: 2,
                      text: data[index].address.format(),
                    ),
                  ],
                ),
              ),
            ),
          );
        },
        connectorBuilder: (context, index, __) {
          if (data[index].status != ShipmentStatus.completed) {
            return const DashedLineConnector(
              color: Colors.grey,
              indent: 2,
              gap: 5,
              thickness: 4,
            );
          } else {
            return SolidLineConnector(
              color: Theme.of(
                context,
              ).getShipmentStatusBackgroundColor(data[index].status),
              thickness: 4,
            );
          }
        },
        indicatorBuilder: (context, index) {
          return DotIndicator(
            color: Colors.transparent,
            child: FlippableContainer(
              size: 50.0,
              radius: 25.0,
              initialSide: InitialSide.front,
              backBackgroundColor: Theme.of(
                context,
              ).getShipmentStatusBackgroundColor(data[index].status),
              frontBackgroundColor: Theme.of(
                context,
              ).getShipmentStatusBackgroundColor(data[index].status),
              frontChild: Center(
                child: Icon(_getIndicatorIcon(data[index].status), size: 25),
              ),
              backChild: Center(
                child: Text(
                  '${index + 1}',
                  style: TextStyle(fontWeight: FontWeight.bold, fontSize: 20),
                ),
              ),
            ),
          );
        },
      ),
    );
  }

  IconData _getIndicatorIcon(ShipmentStatus status) {
    switch (status) {
      case ShipmentStatus.awaiting:
        return Icons.hourglass_empty;
      case ShipmentStatus.inTransit:
        return Icons.local_shipping;
      case ShipmentStatus.completed:
        return Icons.check_circle;
      case ShipmentStatus.cancelled:
        return Icons.cancel;
      case ShipmentStatus.failed:
        return Icons.error;
    }
  }
}
