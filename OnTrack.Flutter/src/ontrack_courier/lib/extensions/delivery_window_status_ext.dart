import 'package:ontrack_courier/model/enums/delivery_window_status.dart';

extension DeliveryWindowStatusExtension on DeliveryWindowStatus {
  static DeliveryWindowStatus fromString(String statusAsString) {
    return DeliveryWindowStatus.values.firstWhere(
      (status) => status.toString().split('.').last == statusAsString,
      orElse: () => throw ArgumentError('Status inválido: $statusAsString'),
    );
  }

  String format() {
    switch (this) {
      case DeliveryWindowStatus.created:
        return "Criada";
      case DeliveryWindowStatus.inProgress:
        return "Em progresso";
      case DeliveryWindowStatus.completed:
        return "Finalizada";
    }
  }
}
