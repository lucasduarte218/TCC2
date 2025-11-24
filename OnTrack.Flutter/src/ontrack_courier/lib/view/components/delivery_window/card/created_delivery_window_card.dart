import 'package:flutter/material.dart';
import 'package:ontrack_courier/model/enums/delivery_window_status.dart';
import 'package:ontrack_courier/view/components/modals/delivery_window_details_bottom_modal.dart';
import 'package:ontrack_courier/view/components/modals/user_notifier_snackbar.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';

class CreatedDeliveryWindowCard extends StatelessWidget {
  final DeliveryWindowViewModel _window;

  const CreatedDeliveryWindowCard({
    super.key,
    required DeliveryWindowViewModel deliveryWindow,
  }) : _window = deliveryWindow;

  @override
  Widget build(BuildContext context) {
    return Card(
      child: InkWell(
        borderRadius: BorderRadius.circular(8.0),
        onTap: () => DeliveryWindowDetailsModal.showDeliveryWindowInfoModal(
          context,
          _window,
          footerItems: [
            FilledButton(
              onPressed: _window.shipments.isEmpty
                  ? null
                  : () {
                      Navigator.of(context).pop();
                      final notification = UserNotifierSnackBar<void>(
                        context: context,
                        asyncOperation: () async => _window.updateStatus(
                          DeliveryWindowStatus.inProgress,
                        ),
                        onGoingMessage: "Iniciando",
                        onErrorMessageGetter: (e) => e.toString(),
                        onSuccessGetter: (e) {
                          return 'Rota ${_window.deliveryWindowId} ${_window.description} iniciada com sucesso';
                        },
                      );
                      notification.initOperation();
                    },
              child: const Text('Iniciar rota'),
            ),
          ],
        ),
        child: ListTile(
          title: Text('#${_window.deliveryWindowId} ${_window.description}'),
          subtitle: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              const Text('Inicie a rota para começar a entregar'),
              const Divider(),
              Text('Rota com ${_window.shipments.length} pedidos'),
            ],
          ),
          trailing: const Icon(Icons.start),
        ),
      ),
    );
  }
}
