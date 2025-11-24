import 'dart:collection';

import 'package:flutter/cupertino.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/extensions/linq.dart';
import 'package:ontrack_courier/model/delivery_windows.dart';
import 'package:ontrack_courier/model/enums/delivery_window_status.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/view_model/order_view_model.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';

class DeliveryWindowViewModel extends ChangeNotifier {
  late DeliveryWindow _deliveryWindow;
  late List<OrderViewModel> _orderViewModels;
  late List<ShipmentViewModel> _shipmentViewModels;
  late Function(DeliveryWindowViewModel) _statusUpdateCallback;
  ShipmentViewModel? _currentShipment;
  ShipmentViewModel? _nextShipment;

  DeliveryWindowViewModel({
    required DeliveryWindow deliveryWindow,
    required Function(DeliveryWindowViewModel) statusUpdateCallback,
  }) {
    _statusUpdateCallback = statusUpdateCallback;
    _deliveryWindow = deliveryWindow;
    _orderViewModels = _deliveryWindow.orders
        .map(
          (order) => OrderViewModel(
            order: order,
            statusUpdateCallback: _updateWindowInfo,
          ),
        )
        .toList();
    _shipmentViewModels = _deliveryWindow.shipments
        .map(
          (shipment) => ShipmentViewModel(
            shipment: shipment,
            statusUpdateCallback: _updateWindowInfo,
          ),
        )
        .toList();

    _sortOrders();
    _updateWindowInfo(null);
  }

  int get deliveryWindowId => _deliveryWindow.deliveryWindowId;

  String get description => _deliveryWindow.description;

  DeliveryWindowStatus get status => _deliveryWindow.status;

  UnmodifiableListView<OrderViewModel> get orders =>
      UnmodifiableListView(_orderViewModels);

  UnmodifiableListView<ShipmentViewModel> get shipments =>
      UnmodifiableListView(_shipmentViewModels);

  ShipmentViewModel? get currentShipment => _currentShipment;

  ShipmentViewModel? get nextShipment => _nextShipment;

  void _sortOrders() {
    _orderViewModels.sort((a, b) {
      var posA = a.deliveryPosition ?? 0x7FFFFFFFFFFFFFFF;
      var posB = b.deliveryPosition ?? 0x7FFFFFFFFFFFFFFF;
      return posA.compareTo(posB);
    });
  }

  void _updateWindowInfo(DeliveryWindowStatus? status) {
    _currentShipment = shipments.firstOrDefault(
      (shipment) => shipment.status == ShipmentStatus.inTransit,
    );

    _nextShipment = _findNextShipment();
    if (status != null) {
      _deliveryWindow.status = status;
      _statusUpdateCallback(this);
    }
    notifyListeners();
  }

  ShipmentViewModel? _findNextShipment() {
    var currentShipmentIndex = shipments.indexWhere(
      (shipment) => shipment == _currentShipment,
    );
    for (var i = currentShipmentIndex + 1; i < shipments.length; i++) {
      if (shipments[i].status == ShipmentStatus.inTransit &&
          shipments[i] != _currentShipment) {
        return shipments[i];
      }
    }
    for (var i = currentShipmentIndex + 1; i < shipments.length; i++) {
      if (shipments[i].status == ShipmentStatus.awaiting) {
        return shipments[i];
      }
    }
    return null;
  }

  Future<void> updateStatus(DeliveryWindowStatus status) async {
    OnTrackApiService apiService = OnTrackApiService();
    switch (status) {
      case DeliveryWindowStatus.created:
        // TODO: Handle this case.
        throw UnimplementedError();
      case DeliveryWindowStatus.inProgress:
        await apiService.startDeliveryWindow(deliveryWindowId);
        _deliveryWindow.status = DeliveryWindowStatus.inProgress;
        break;
      case DeliveryWindowStatus.completed:
        // TODO: Handle this case.
        throw UnimplementedError();
    }
    ;
    _statusUpdateCallback(this);
    notifyListeners();
  }
}
