import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/order_status_ext.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/view/components/modals/user_notifier_snackbar.dart';
import 'package:ontrack_courier/view_model/order_view_model.dart';

class OrderUpdateStatusBottomModal {
  static void showUpdateOrderStatusOptionsModal(
      BuildContext context, OrderViewModel order, List<OrderStatus> statuses) {
    showModalBottomSheet<void>(
      context: context,
      useSafeArea: true,
      constraints: const BoxConstraints(maxHeight: double.infinity),
      scrollControlDisabledMaxHeightRatio: 0.6,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(15.0)),
      ),
      builder: (BuildContext context) {
        return Padding(
          padding: const EdgeInsets.fromLTRB(12.0, 4.0, 12.0, 12.0),
          child: SizedBox(
            width: double.infinity,
            child: Column(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                const Icon(Icons.horizontal_rule),
                Padding(
                  padding: const EdgeInsets.fromLTRB(16.0, 4.0, 16.0, 8.0),
                  child: Text(
                    "Atualizar status do pedido #${order.orderId} ${order.description}",
                    textAlign: TextAlign.center,
                    style: const TextStyle(
                      fontSize: 18,
                      fontWeight: FontWeight.bold,
                    ),
                  ),
                ),
                Flexible(
                  child: SingleChildScrollView(
                    child: Column(
                      children: [
                        ListView.builder(
                          shrinkWrap: true,
                          physics: const NeverScrollableScrollPhysics(),
                          itemCount: statuses.length,
                          itemBuilder: (context, index) {
                            return ElevatedButton(
                              onPressed: () async {
                                INotifier notification = UserNotifierSnackBar<
                                        void>(
                                    context: context,
                                    asyncOperation: () =>
                                        order.updateStatus(statuses[index]),
                                    onErrorMessageGetter: (e) => e.toString(),
                                    onGoingMessage:
                                        'Atualizando status do pedido ${order.getDisplayName()} para ${statuses[index].format()}',
                                    onSuccessGetter: (_) =>
                                        'Status do pedido ${order.getDisplayName()} atualizado para ${statuses[index].format()}');

                                notification.initOperation();

                                Navigator.of(context).pop();
                              },
                              style: ElevatedButton.styleFrom(
                                backgroundColor:
                                    statuses[index].getColor(context),
                                foregroundColor:
                                    Theme.of(context).colorScheme.background,
                              ),
                              child: Text(
                                statuses[index].format(),
                              ),
                            );
                          },
                        )
                      ],
                    ),
                  ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }
}
