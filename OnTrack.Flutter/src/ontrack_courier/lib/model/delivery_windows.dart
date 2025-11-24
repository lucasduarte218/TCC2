import 'package:ontrack_courier/extensions/enum_ext.dart';
import 'package:ontrack_courier/model/enums/delivery_window_status.dart';
import 'package:ontrack_courier/model/order.dart';
import 'package:ontrack_courier/model/shipment.dart';

class DeliveryWindow {
  int deliveryWindowId;
  String description;
  DeliveryWindowStatus status;
  List<Order> orders = [];
  List<Shipment> shipments = [];

  DeliveryWindow(
      {required this.description,
      required this.status,
      required this.orders,
      required this.deliveryWindowId,
      required this.shipments});

  factory DeliveryWindow.fromJson(Map<String, dynamic> json) {
    return DeliveryWindow(
      deliveryWindowId: json['deliveryWindowId'],
      description: json['description'],
      status: json['status'] =
          EnumExtension.parse(json['status'], DeliveryWindowStatus.values),
      orders: json['orders'] != null
          ? List<Order>.from(
              json['orders'].map((orderJson) => Order.fromJson(orderJson)))
          : [],
      shipments: json['shipments'] != null
          ? List<Shipment>.from(json['shipments']
              .map((shipmentJson) => Shipment.fromJson(shipmentJson)))
          : [],
    );
  }
}
