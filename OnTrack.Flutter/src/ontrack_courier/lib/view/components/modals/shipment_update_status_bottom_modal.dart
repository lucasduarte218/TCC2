import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/shipment_status_ext.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/view/components/modals/user_notifier_snackbar.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';

class ShipmentUpdateStatusBottomModal {
  static void showUpdateShipmentStatusOptionsModal(
    BuildContext context,
    ShipmentViewModel shipment,
    List<ShipmentStatus> statuses,
  ) {
    final TextEditingController commentsController = TextEditingController();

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
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              const Icon(Icons.horizontal_rule),
              Padding(
                padding: const EdgeInsets.fromLTRB(16.0, 4.0, 16.0, 8.0),
                child: Text(
                  "Atualizar status do pedido #${shipment.orderId} ${shipment.description}",
                  textAlign: TextAlign.center,
                  style: const TextStyle(
                    fontSize: 18,
                    fontWeight: FontWeight.bold,
                  ),
                ),
              ),
              TextField(
                controller: commentsController,
                maxLines: 3,
                decoration: const InputDecoration(
                  labelText: 'Comentário (opcional)',
                  border: OutlineInputBorder(),
                  contentPadding: EdgeInsets.symmetric(
                    horizontal: 12.0,
                    vertical: 10.0,
                  ),
                ),
              ),
              const SizedBox(height: 12.0),
              Flexible(
                child: SingleChildScrollView(
                  child: ListView.builder(
                    shrinkWrap: true,
                    physics: const NeverScrollableScrollPhysics(),
                    itemCount: statuses.length + 1,
                    itemBuilder: (context, index) {
                      if (index == statuses.length) {
                        return Column(
                          crossAxisAlignment: CrossAxisAlignment.stretch,
                          children: [
                            const Divider(),
                            TextButton(
                              onPressed: () => Navigator.of(context).pop(),
                              child: Text("Cancelar"),
                            ),
                          ],
                        );
                      }
                      return ElevatedButton(
                        onPressed: () async {
                          final comments = commentsController.text;
                          INotifier notification = UserNotifierSnackBar<void>(
                            context: context,
                            asyncOperation: () => shipment.updateStatus(
                              statuses[index],
                              comments: comments,
                            ),
                            onErrorMessageGetter: (e) => e.toString(),
                            onGoingMessage:
                                'Atualizando status para ${statuses[index].format()}...',
                            onSuccessGetter: (_) =>
                                'Status atualizado para ${statuses[index].format()}',
                          );

                          notification.initOperation();
                          Navigator.of(context).pop();
                        },
                        style: ElevatedButton.styleFrom(
                          backgroundColor: statuses[index].getColor(context),
                          foregroundColor: Theme.of(
                            context,
                          ).colorScheme.background,
                        ),
                        child: Text(statuses[index].format()),
                      );
                    },
                  ),
                ),
              ),
            ],
          ),
        );
      },
    );
  }
}
