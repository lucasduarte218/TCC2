import 'package:ontrack_courier/extensions/enum_ext.dart';
import 'package:ontrack_courier/model/address.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/model/enums/shipment_type.dart';

class Shipment {
  int orderId;
  String orderDescription;
  ShipmentType type;
  ShipmentStatus status;
  Address address;

  Shipment({
    required this.orderId,
    required this.type,
    required this.status,
    required this.address,
    this.orderDescription = "",
  });

  factory Shipment.fromJson(Map<String, dynamic> json) {
    return Shipment(
      orderId: json['orderId'],
      orderDescription: json['orderDescription'] ?? "",
      type: EnumExtension.parse(json['type'], ShipmentType.values),
      status: EnumExtension.parse(json['status'], ShipmentStatus.values),
      address: json["address"] != null
          ? Address.fromJson(json['address'])
          : Address(),
    );
  }
}
