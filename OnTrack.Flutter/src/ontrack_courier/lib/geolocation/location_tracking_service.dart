import 'dart:async';
//import 'package:background_location/background_location.dart';
import 'package:ontrack_courier/model/user_position.dart';
import 'package:permission_handler/permission_handler.dart';

class LocationTrackingService {
  static final LocationTrackingService _instance =
      LocationTrackingService._internal();
  StreamController<UserPosition>? _locationController;

  factory LocationTrackingService() {
    return _instance;
  }

  LocationTrackingService._internal();

  Future<bool> checkPermissionForLocation() async {
    PermissionStatus permission = await Permission.locationWhenInUse.status;
    return permission.isGranted || permission.isLimited;
  }

  Future<bool> checkPermissionForLocationAlways() async {
    PermissionStatus permission = await Permission.locationAlways.status;
    return permission.isGranted || permission.isLimited;
  }

  Future<bool> requestPermission() async {
    var result = await Permission.locationWhenInUse.request();
    return result.isGranted || result.isLimited;
  }

  Future<bool> requestPermissionInBackground() async {
    var result = await Permission.locationAlways.request();
    return result.isGranted || result.isLimited;
  }

  Stream<UserPosition> startTracking() {
    stopTracking();
    _locationController = StreamController<UserPosition>.broadcast();
    /* BackgroundLocation.startLocationService(distanceFilter: 50);
    BackgroundLocation.getLocationUpdates((location) {
      try {
        _onLocationChanged(location);
      } catch (e) {
        
      }
    }); */

    return _locationController!.stream;
  }

  void stopTracking() {
    //BackgroundLocation.stopLocationService();
    _locationController?.close();
  }

  /*  void _onLocationChanged(Location location) {
    if (location.latitude != null && location.longitude != null) {
      _locationController!.add(UserPosition(
          latitude: location.latitude!, longitude: location.longitude!));
    }
  } */
}
