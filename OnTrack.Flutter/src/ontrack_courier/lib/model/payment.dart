import 'package:ontrack_courier/extensions/enum_ext.dart';
import 'package:ontrack_courier/model/enums/payment_order_status.dart';
import 'package:ontrack_courier/model/enums/payment_order_type.dart';

class Payment {
  double amount;
  PaymentOrderStatus status;
  PaymentOrderType type;
  DateTime? paidAt;

  Payment({
    required this.amount,
    required this.status,
    required this.type,
    this.paidAt,
  });

  factory Payment.fromJson(Map<String, dynamic> json) {
    return Payment(
        amount: double.parse(json['amount'].toString()),
        status: EnumExtension.parse(json["status"], PaymentOrderStatus.values),
        type: EnumExtension.parse(json["type"], PaymentOrderType.values),
        paidAt: json['paidAt'] != null ? DateTime.parse(json["paidAt"]) : null);
  }
}
