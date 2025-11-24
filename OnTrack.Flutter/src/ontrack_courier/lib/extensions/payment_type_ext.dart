import 'package:ontrack_courier/model/enums/payment_order_type.dart';

extension PaymentTypeExtension on PaymentOrderType {
  String format() {
    switch (this) {
      case PaymentOrderType.credit:
        return "Crédito";
      case PaymentOrderType.debit:
        return "Débito";
      case PaymentOrderType.money:
        return "Dinheiro";
      case PaymentOrderType.pix:
        return "Pix";
    }
  }
}
