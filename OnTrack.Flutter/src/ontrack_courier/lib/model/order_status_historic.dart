import 'package:ontrack_courier/extensions/enum_ext.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/model/order.dart';
import 'package:ontrack_courier/model/user.dart';

class OrderStatusHistory {
  Order? order;
  OrderStatus status;
  DateTime date;
  User? user;

  OrderStatusHistory({
    this.order,
    required this.status,
    required this.date,
    this.user,
  });

  factory OrderStatusHistory.fromJson(Map<String, dynamic> json) {
    return OrderStatusHistory(
        //order: Order.fromJson(json['order']),
        status: EnumExtension.parse(json['status'], OrderStatus.values),
        date: DateTime.parse(json['date']),
        user: User(
          username: json["user"]["username"],
          name: json["user"]["name"],
          cpf: "",
        )
        //user: User.fromJson(json['user']),
        );
  }
}

class OrderStatusHistoryList {
  Order order;
  List<OrderStatusHistory> histories = [];

  OrderStatusHistoryList({
    required this.order,
    required this.histories,
  });

  factory OrderStatusHistoryList.fromJson(Map<String, dynamic> json) {
    var orderJson = json['order'] as Map<String, dynamic>;
    var historiesJson = json['histories'] as List<dynamic>;

    return OrderStatusHistoryList(
      order: Order(
        orderId: orderJson["orderId"],
        createdAt: DateTime.now(),
        description: orderJson['description'],
        status: EnumExtension.parse(orderJson["status"], OrderStatus.values),
      ),
      //order: Order.fromJson(orderJson),
      histories: historiesJson
          .map((historyJson) => OrderStatusHistory.fromJson(historyJson))
          .toList(),
    );
  }
}
