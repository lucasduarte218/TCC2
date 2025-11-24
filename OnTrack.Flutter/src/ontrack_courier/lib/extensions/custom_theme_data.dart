import 'package:flutter/material.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';

extension CustomThemeData on ThemeData {
  Color getOrderStatusColor(OrderStatus status, {bool? isDarkMode}) {
    isDarkMode ??= brightness == Brightness.dark;
    if (isDarkMode) {
      switch (status) {
        case OrderStatus.canceled:
          return const Color(0xFFadadad);
        case OrderStatus.created:
          return const Color(0xFF4a89ba);
        case OrderStatus.delivered:
          return const Color(0xFF4da64d);
        case OrderStatus.deliveryFail:
          return const Color(0xFFdc626d);
        case OrderStatus.inTransit:
          return const Color(0xFFffba66);
      }
    } else {
      switch (status) {
        case OrderStatus.canceled:
          return const Color(0xFF616161);
        case OrderStatus.created:
          return const Color(0xFF004e8c);
        case OrderStatus.delivered:
          return const Color(0xFF0b6a0b);
        case OrderStatus.deliveryFail:
          return const Color(0xFFc50f1f);
        case OrderStatus.inTransit:
          return const Color(0xFFff8c00);
      }
    }
  }

  Color getOrderStatusBackgroundColor(OrderStatus status) {
    bool isDarkMode = brightness == Brightness.dark;
    if (isDarkMode) {
      switch (status) {
        case OrderStatus.canceled:
          return const Color(0xFF0C0C0C);
        case OrderStatus.created:
          return const Color(0xff013259);
        case OrderStatus.delivered:
          return const Color(0xff0f3d0f);
        case OrderStatus.deliveryFail:
          return const Color(0xff4b0e14);
        case OrderStatus.inTransit:
          return const Color(0xffa25900);
      }
    } else {
      switch (status) {
        case OrderStatus.canceled:
          return const Color(0xFFadadad);
        case OrderStatus.created:
          return const Color(0xFF4a89ba);
        case OrderStatus.delivered:
          return const Color(0xff67a967);
        case OrderStatus.deliveryFail:
          return const Color(0xffe78790);
        case OrderStatus.inTransit:
          return const Color(0xFFffba66);
      }
    }
  }

  Color getShipmentStatusColor(ShipmentStatus status, {bool? isDarkMode}) {
    isDarkMode ??= brightness == Brightness.dark;
    if (isDarkMode) {
      switch (status) {
        case ShipmentStatus.awaiting:
          return const Color(0xFF3A80C1);
        case ShipmentStatus.inTransit:
          return const Color(0xFFFFA74F);
        case ShipmentStatus.completed:
          return const Color(0xFF45C28E);
        case ShipmentStatus.cancelled:
          return const Color(0xFF9E9E9E);
        case ShipmentStatus.failed:
          return const Color(0xFFE57373);
      }
    } else {
      switch (status) {
        case ShipmentStatus.awaiting:
          return const Color(0xFF1C5D99);
        case ShipmentStatus.inTransit:
          return const Color(0xFFFF9800);
        case ShipmentStatus.completed:
          return const Color(0xFF2E7D32);
        case ShipmentStatus.cancelled:
          return const Color(0xFF757575);
        case ShipmentStatus.failed:
          return const Color(0xFFD32F2F);
      }
    }
  }

  Color getShipmentStatusBackgroundColor(ShipmentStatus status) {
    bool isDarkMode = brightness == Brightness.dark;
    if (isDarkMode) {
      switch (status) {
        case ShipmentStatus.awaiting:
          return const Color(0xA01D3F5E);
        case ShipmentStatus.inTransit:
          return const Color(0xA08A5C00);
        case ShipmentStatus.completed:
          return const Color(0xA01E5F4E);
        case ShipmentStatus.cancelled:
          return const Color(0xA02E2E2E);
        case ShipmentStatus.failed:
          return const Color(0xA05B1F1F);
      }
    } else {
      switch (status) {
        case ShipmentStatus.awaiting:
          return const Color(0xFFD6EAF8);
        case ShipmentStatus.inTransit:
          return const Color(0xFFFFE0B2);
        case ShipmentStatus.completed:
          return const Color(0xFFC8E6C9);
        case ShipmentStatus.cancelled:
          return const Color(0xFFE0E0E0);
        case ShipmentStatus.failed:
          return const Color(0xFFFFCDD2);
      }
    }
  }
}
