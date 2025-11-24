import 'package:ontrack_courier/extensions/enum_ext.dart';
import 'package:ontrack_courier/model/address.dart';
import 'package:ontrack_courier/model/company.dart';
import 'package:ontrack_courier/model/delivery_windows.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/model/payment.dart';

class Order {
  int orderId;
  String description;
  OrderStatus status;
  DateTime? deliveredAt;
  String? customerName;
  DateTime createdAt;
  Address? origin;
  Address? destination;
  Payment? payment;
  Company? company;
  DeliveryWindow? deliveryWindow;
  String? comments;
  DateTime? updatedAt;
  int? deliveryPosition;

  Order(
      {required this.orderId,
      required this.description,
      required this.status,
      this.deliveredAt,
      this.customerName,
      required this.createdAt,
      this.origin,
      this.destination,
      this.payment,
      this.company,
      this.deliveryWindow,
      this.comments,
      this.updatedAt,
      this.deliveryPosition});

  factory Order.fromJson(Map<String, dynamic> json) {
    return Order(
      orderId: json['orderId'],
      description: json['description'],
      status: EnumExtension.parse(json['status'], OrderStatus.values),
      deliveredAt: json['deliveredAt'] != null
          ? DateTime.parse(json['deliveredAt'])
          : null,
      customerName: json['customerName'],
      createdAt: DateTime.parse(json['createdAt']),
      origin: json['origin'] != null ? Address.fromJson(json['origin']) : null,
      destination: json['destination'] != null
          ? Address.fromJson(json['destination'])
          : null,
      payment:
          json['payment'] != null ? Payment.fromJson(json['payment']) : null,
      deliveryWindow: json['deliveryWindow'] != null
          ? DeliveryWindow.fromJson(json["deliveryWindow"])
          : null,
      company: json['company'] != null
          ? Company.CreateCompanyFromMap(json['company'])
          : null,
      comments: json['comments'],
      updatedAt:
          json['updatedAt'] != null ? DateTime.parse(json['updatedAt']) : null,
      deliveryPosition: json['deliveryPosition'],
    );
  }
}
