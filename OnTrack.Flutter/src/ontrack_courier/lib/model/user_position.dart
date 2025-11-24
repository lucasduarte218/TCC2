import 'dart:math';

import 'package:ontrack_courier/extensions/enum_ext.dart';
import 'package:ontrack_courier/model/enums/user_position_status.dart';

class UserPosition {
  double latitude;
  double longitude;
  UserPositionStatus? status;

  UserPosition({required this.latitude, required this.longitude, this.status});

  factory UserPosition.fromJson(Map<String, dynamic> json) {
    return UserPosition(
      latitude: double.parse(json["latitude"].toString()),
      longitude: double.parse(json["longitude"].toString()),
      status: json["status"] != null
          ? EnumExtension.parse(json["status"], UserPositionStatus.values)
          : null,
    );
  }

  @override
  String toString() {
    return 'Position(latitude: $latitude, longitude: $longitude)';
  }

  double calculateDistanceInMeters(UserPosition other) {
    var earthRadius = 6371000; // Raio da Terra em metros
    var dLat = _toRadians(other.latitude - latitude);
    var dLon = _toRadians(other.longitude - longitude);
    var a = sin(dLat / 2) * sin(dLat / 2) +
        cos(_toRadians(latitude)) *
            cos(_toRadians(other.latitude)) *
            sin(dLon / 2) *
            sin(dLon / 2);
    var c = 2 * atan2(sqrt(a), sqrt(1 - a));
    var distance = earthRadius * c;
    return distance;
  }

  double _toRadians(double degree) {
    return degree * (pi / 180);
  }
}
