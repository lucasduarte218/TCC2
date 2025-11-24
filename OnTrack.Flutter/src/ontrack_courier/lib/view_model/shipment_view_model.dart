import 'package:flutter/material.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/model/address.dart';
import 'package:ontrack_courier/model/enums/delivery_window_status.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/model/enums/shipment_type.dart';
import 'package:ontrack_courier/model/shipment.dart';

class ShipmentViewModel extends ChangeNotifier {
  late Shipment _shipment;
  late Function(DeliveryWindowStatus?) _statusUpdateCallback;

  ShipmentViewModel({
    required Shipment shipment,
    required Function(DeliveryWindowStatus?) statusUpdateCallback,
  }) {
    _shipment = shipment;
    _statusUpdateCallback = statusUpdateCallback;
  }

  ShipmentType get type => _shipment.type;

  String get description => _shipment.orderDescription;

  int get orderId => _shipment.orderId;

  ShipmentStatus get status => _shipment.status;

  Address get address => _shipment.address;

  Future<void> updateStatus(ShipmentStatus status, {String? comments}) async {
    final apiService = OnTrackApiService();
    switch (status) {
      case ShipmentStatus.inTransit:
        await apiService.startShipment(_shipment.orderId, _shipment.type);
        _shipment.status = ShipmentStatus.inTransit;
        _statusUpdateCallback(null);
        break;

      case ShipmentStatus.completed:
        var newDeliveryWindowStatus = await apiService.completeShipment(
          _shipment.orderId,
          _shipment.type,
          comments,
        );
        _shipment.status = ShipmentStatus.completed;
        _statusUpdateCallback(newDeliveryWindowStatus);
        break;
      case ShipmentStatus.awaiting:
        // TODO: Handle this case.
        throw UnimplementedError();
      case ShipmentStatus.cancelled:
        // TODO: Handle this case.
        throw UnimplementedError();
      case ShipmentStatus.failed:
        // TODO: Handle this case.
        throw UnimplementedError();
    }
    notifyListeners();
  }
}
