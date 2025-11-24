import 'dart:io' show Platform;

import 'package:flutter/widgets.dart';
import 'package:maps_launcher/maps_launcher.dart';
import 'package:ontrack_courier/error_handle.dart';
import 'package:ontrack_courier/model/address.dart';
import 'package:url_launcher/url_launcher.dart';

class MapHelper {
  MapHelper._();

  static void tryLaunchMap(
    BuildContext context,
    Address? address,
    String displayName,
  ) {
    if (address?.latitude != null && address?.longitude != null) {
      double latitude = address!.latitude!;
      double longitude = address.longitude!;
      MapHelper.launchMapWithCoordinatesAndName(
        latitude,
        longitude,
        displayName,
      );
    } else {
      ErrorHandle.errorHandling(
        context,
        "Não há endereço cadastrado neste envio",
      );
    }
  }

  static void launchMapWithCoordinatesAndName(
    double latitude,
    double longitude,
    String displayName,
  ) {
    String query = "$latitude,$longitude ($displayName)";
    MapsLauncher.launchQuery(query);
  }

  static void launchMapWithAddress(String address) {
    MapsLauncher.launchQuery(address);
  }

  static Future<bool> buildLaunchUri(List<MapPoint> mapPoints) async {
    if (mapPoints.isEmpty ||
        mapPoints.any(
          (point) =>
              !_isValidCoordinate(point.latitude) ||
              !_isValidCoordinate(point.longitude),
        )) {
      return false;
    }
    Uri uri;
    if (mapPoints.length == 1) {
      uri = _launchSinglePoint(mapPoints.first);
    } else {
      uri = _launchRoute(mapPoints);
    }
    return launchUrl(uri);
  }

  static Uri _launchSinglePoint(MapPoint mapPoint) {
    String value;
    if (Platform.isAndroid || Platform.isIOS) {
      value =
          'geo:${mapPoint.latitude},${mapPoint.longitude}?q=${Uri.encodeComponent(mapPoint.displayName)}';
    } else {
      value =
          'https://www.google.com/maps/search/?api=1&query=${mapPoint.latitude},${mapPoint.longitude}';
    }
    return Uri.parse(value);
  }

  static Uri _launchRoute(List<MapPoint> mapPoints) {
    String value;
    if (Platform.isAndroid) {
      String waypoints = mapPoints
          .sublist(1, mapPoints.length - 1)
          .map((p) => '${p.latitude},${p.longitude}')
          .join('|');
      value =
          'google.navigation:q=${mapPoints.first.latitude},${mapPoints.first.longitude}${waypoints.isNotEmpty ? '&waypoints=$waypoints' : ''}&destination=${mapPoints.last.latitude},${mapPoints.last.longitude}';
    } else if (Platform.isIOS) {
      value =
          'comgooglemaps://?saddr=${mapPoints.first.latitude},${mapPoints.first.longitude}'
          '&daddr=${mapPoints.last.latitude},${mapPoints.last.longitude}&directionsmode=driving';
    } else {
      value =
          'https://www.google.com/maps/dir/?api=1'
          '&origin=${mapPoints.first.latitude},${mapPoints.first.longitude}'
          '&destination=${mapPoints.last.latitude},${mapPoints.last.longitude}'
          '&waypoints=${mapPoints.sublist(1, mapPoints.length - 1).map((p) => '${p.latitude},${p.longitude}').join('|')}';
    }
    return Uri.parse(value);
  }

  static bool _isValidCoordinate(double coordinate) {
    return coordinate >= -90.0 && coordinate <= 90.0;
  }
}

class MapPoint {
  final double latitude;
  final double longitude;
  final String displayName;

  MapPoint({
    required this.latitude,
    required this.longitude,
    required this.displayName,
  });
}
