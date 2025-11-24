import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/shipment_status_ext.dart';
import 'package:ontrack_courier/helpers/maps_launcher.dart';
import 'package:ontrack_courier/model/enums/shipment_status.dart';
import 'package:ontrack_courier/view/components/modals/user_notifier_snackbar.dart';
import 'package:ontrack_courier/view_model/shipment_view_model.dart';

class ShipmentCardFooter extends StatelessWidget {
  final ShipmentViewModel shipment;
  final bool showDivider;
  final EdgeInsets padding;

  const ShipmentCardFooter({
    super.key,
    required this.shipment,
    this.showDivider = false,
    this.padding = const EdgeInsets.fromLTRB(0, 0, 0, 0),
  });

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        if (showDivider) Divider(),
        Padding(padding: padding, child: _children(context)),
      ],
    );
  }

  _children(BuildContext context) {
    switch (shipment.status) {
      case ShipmentStatus.awaiting:
        return _awaiting(context);
      case ShipmentStatus.inTransit:
        return _inTransit(context);
      case ShipmentStatus.completed:
        return Container();
      case ShipmentStatus.cancelled:
        return const Text('Cancelado');
      default:
        return const Text('Status desconhecido');
    }
  }

  Widget _awaiting(BuildContext context) {
    return Row(
      children: [
        Expanded(
          child: TextButton.icon(
            label: Text('Iniciar envio'),
            icon: Icon(Icons.play_arrow),
            onPressed: () async {
              INotifier notification = UserNotifierSnackBar<void>(
                context: context,
                asyncOperation: () =>
                    shipment.updateStatus(ShipmentStatus.inTransit),
                onErrorMessageGetter: (e) => e.toString(),
                onGoingMessage:
                    'Iniciando envio para ${shipment.getDisplayName()}...',
                onSuccessGetter: (_) =>
                    'Entrega ${shipment.getDisplayName()} iniciada com sucesso',
              );

              notification.initOperation();
            },
          ),
        ),
      ],
    );
  }

  Widget _inTransit(BuildContext context) {
    return TextButton.icon(
      label: Text('Abrir rota no Mapa'),
      icon: Icon(Icons.subdirectory_arrow_right_outlined),
      onPressed: () => MapHelper.tryLaunchMap(
        context,
        shipment.address,
        shipment.getDisplayName(),
      ),
    );
  }
}
