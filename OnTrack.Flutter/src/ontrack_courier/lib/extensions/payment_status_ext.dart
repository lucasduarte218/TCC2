import 'package:ontrack_courier/model/enums/payment_order_status.dart';

extension PaymentStatusExtension on PaymentOrderStatus {
  String format() {
    switch (this) {
      case PaymentOrderStatus.paid:
        return "Pago";
      case PaymentOrderStatus.unpaid:
        return "Não pago";
    }
  }
}
