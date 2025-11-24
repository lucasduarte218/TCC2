import 'dart:async';

import 'package:ontrack_courier/api/models/query_info.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/geolocation/location_tracking_service.dart';
import 'package:ontrack_courier/model/enums/user_position_status.dart';
import 'package:ontrack_courier/model/user_position.dart';
import 'package:ontrack_courier/view_model/base_view_model.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';

class DeliveryManager extends BaseViewModel<List<DeliveryWindowViewModel>> {
  final _locationConsumer = LocationConsumer();

  DeliveryManager() {
    refreshItem();
  }

  DeliveryWindowViewModel? _currentWindow;

  DeliveryWindowViewModel? get currentDeliveryWindow => _currentWindow;

  @override
  Future<List<DeliveryWindowViewModel>> getItem() async {
    OnTrackApiService apiService = OnTrackApiService();

    var result = await apiService.getDeliveryWindows(
      queryInfo: QueryInfo(status: []),
    );
    return result
        .map(
          (dw) => DeliveryWindowViewModel(
            deliveryWindow: dw,
            statusUpdateCallback: _onStatusChangedCallback,
          ),
        )
        .toList();
  }

  @override
  Future<void> refreshItem() async {
    await super.refreshItem();
    await _updateCurrentWindow();
  }

  _onStatusChangedCallback(_) => _updateCurrentWindow();

  Future<void> _updateCurrentWindow() async {
    OnTrackApiService apiService = OnTrackApiService();

    var current = await apiService.getActiveDeliveryWindow();

    if (current != null) {
      _currentWindow = DeliveryWindowViewModel(
        deliveryWindow: current,
        statusUpdateCallback: _onStatusChangedCallback,
      );
    } else {
      _currentWindow = null;
    }
    notifyListeners();
  }
}

class LocationConsumer {
  final _trackingService = LocationTrackingService();
  final _apiService = OnTrackApiService();
  StreamSubscription<UserPosition>? _locationSubscription;
  UserPosition? lastPosition;

  void startTrackingUserLocation() {
    _trackingService.checkPermissionForLocation().then((result) {
      if (result) {
        _locationSubscription = _trackingService.startTracking().listen(
          _onLocationChanged,
          onError: _onError,
          onDone: _onDone,
          cancelOnError: true,
        );
      }
    });
  }

  void stopTrackingUserLocation() {
    _locationSubscription?.cancel();
    _trackingService.stopTracking();
    _onDone();
  }

  Future<void> _onLocationChanged(UserPosition position) async {
    try {
      await _apiService.updateLocation(position);
      lastPosition = position;
    } catch (e) {
      //
    }
  }

  void _onError(error) {
    print("erro");
  }

  Future<void> _onDone() async {
    if (lastPosition != null) {
      lastPosition = UserPosition(
        latitude: lastPosition!.latitude,
        longitude: lastPosition!.longitude,
        status: UserPositionStatus.inactive,
      );
      _onLocationChanged(lastPosition!);
    }
  }
}
