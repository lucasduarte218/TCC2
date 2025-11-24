import 'package:flutter/widgets.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/model/address.dart';
import 'package:ontrack_courier/model/company.dart';
import 'package:ontrack_courier/model/delivery_windows.dart';
import 'package:ontrack_courier/model/enums/delivery_window_status.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/model/order.dart';
import 'package:ontrack_courier/model/payment.dart';

class OrderViewModel extends ChangeNotifier {
  late Order _order;
  late Function(DeliveryWindowStatus?) _statusUpdateCallback;

  OrderViewModel(
      {required Order order,
      required Function(DeliveryWindowStatus?) statusUpdateCallback}) {
    _order = order;
    _statusUpdateCallback = statusUpdateCallback;
  }

  int get orderId => _order.orderId;

  String get description => _order.description;

  OrderStatus get status => _order.status;

  DateTime? get deliveredAt => _order.deliveredAt;

  String? get customerName => _order.customerName;

  DateTime get createdAt => _order.createdAt;

  Address? get origin => _order.origin;

  Address? get destination => _order.destination;

  Payment? get payment => _order.payment;

  Company? get company => _order.company;

  DeliveryWindow? get deliveryWindow => _order.deliveryWindow;

  String? get comments => _order.comments;

  DateTime? get updatedAt => _order.updatedAt;

  int? get deliveryPosition => _order.deliveryPosition;

  Future<void> updateStatus(OrderStatus status) async {
    final apiService = OnTrackApiService();
    _order = await apiService.updateOrderStatus(orderId, status);
    _statusUpdateCallback(_order.deliveryWindow?.status);
    notifyListeners();
  }
}
