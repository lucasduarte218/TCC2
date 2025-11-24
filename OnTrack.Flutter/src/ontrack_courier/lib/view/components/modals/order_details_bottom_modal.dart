import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:ontrack_courier/extensions/address_ext.dart';
import 'package:ontrack_courier/extensions/date_time_ext.dart';
import 'package:ontrack_courier/extensions/order_status_ext.dart';
import 'package:ontrack_courier/extensions/payment_status_ext.dart';
import 'package:ontrack_courier/extensions/payment_type_ext.dart';
import 'package:ontrack_courier/model/enums/payment_order_status.dart';
import 'package:ontrack_courier/view/components/icon_text_row.dart';
import 'package:ontrack_courier/view/components/order/order_status_timeline.dart';
import 'package:ontrack_courier/view_model/order_view_model.dart';

class OrderDetailsBottomModal {
  static void showOrderInfoModal(BuildContext context, OrderViewModel order,
      {Iterable<Widget>? footerItems}) {
    showModalBottomSheet<void>(
      context: context,
      scrollControlDisabledMaxHeightRatio: 0.9,
      builder: (context) {
        return SafeArea(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              _bottomModalHeader(context, order),
              Flexible(
                child: SingleChildScrollView(
                  padding: const EdgeInsets.symmetric(
                      horizontal: 16.0, vertical: 6.0),
                  child: _bottomModalBody(context, order),
                ),
              ),
              if (footerItems != null && footerItems.isNotEmpty)
                const Divider(),
              if (footerItems != null)
                for (Widget widget in footerItems)
                  Padding(
                    padding: const EdgeInsets.fromLTRB(16.0, 0.0, 16.0, 2.0),
                    child: SizedBox(width: double.infinity, child: widget),
                  ),
            ],
          ),
        );
      },
    );
  }

  static void showHistoricInfoModal(BuildContext context, int orderId) {
    showModalBottomSheet<void>(
        context: context,
        scrollControlDisabledMaxHeightRatio: 0.9,
        builder: (context) {
          return SafeArea(
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                const Center(
                  child: Padding(
                    padding: EdgeInsets.fromLTRB(16.0, 4.0, 16.0, 0.0),
                    child: Column(
                      children: [
                        Icon(Icons.horizontal_rule),
                        Text(
                          'Histórico',
                          style: TextStyle(
                            fontSize: 24,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                      ],
                    ),
                  ),
                ),
                Flexible(
                  child: SingleChildScrollView(
                    child: OrderStatusTimeline(orderId: orderId),
                  ),
                ),
              ],
            ),
          );
        });
  }

  static Widget _bottomModalHeader(
          BuildContext context, OrderViewModel order) =>
      Container(
        padding: const EdgeInsets.fromLTRB(16, 4.0, 16, 0.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            const Center(child: Icon(Icons.horizontal_rule)),
            Text(
              order.description,
              style: const TextStyle(
                fontSize: 24,
                fontWeight: FontWeight.bold,
              ),
            ),
            const Padding(padding: EdgeInsets.all(2.0)),
            Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      'Pedido ${order.orderId}',
                      style: TextStyle(
                        overflow: TextOverflow.ellipsis,
                        color: Theme.of(context)
                            .colorScheme
                            .onSurface
                            .withOpacity(0.7),
                      ),
                    ),
                    Text(
                      order.status.format(),
                      style: TextStyle(
                        overflow: TextOverflow.ellipsis,
                        color: order.status.getColor(context),
                      ),
                    ),
                  ],
                ),
                Column(
                  crossAxisAlignment: CrossAxisAlignment.end,
                  children: [
                    Text(
                        'Criado em ${order.createdAt.format('dd/MM/yyyy HH:mm')}',
                        style: TextStyle(
                          color: Theme.of(context)
                              .colorScheme
                              .onSurface
                              .withOpacity(0.7),
                        )),
                    if (order.deliveredAt != null)
                      Text(
                        'Entregue em ${order.deliveredAt.format('dd/MM/yyyy HH:mm')}',
                        style: TextStyle(
                          color: Theme.of(context)
                              .colorScheme
                              .onSurface
                              .withOpacity(0.7),
                        ),
                      ),
                  ],
                )
              ],
            ),
            const Divider(),
          ],
        ),
      );

  static Widget _bottomModalBody(BuildContext context, OrderViewModel order) {
    return ListBody(
      children: [
        IconTextRow(
            iconData: Icons.person,
            label: "Destinatário",
            text: order.customerName!),
        // if (order.deliveryWindow != null)
        //   IconTextRow(
        //       iconData: Icons.route,
        //       label: "Rota",
        //       text: order.deliveryWindow!.description),
        // if (order.company != null)
        //   IconTextRow(
        //     iconData: Icons.business,
        //     label: "Empresa",
        //     text: order.company!.name!,
        //   ),
        if (order.origin.format().isNotEmpty)
          IconTextRow(
            iconData: Icons.start,
            label: "Origem",
            text: order.origin.format(),
            maxLines: 3,
          ),
        if (order.destination.format().isNotEmpty)
          IconTextRow(
            iconData: Icons.place,
            label: "Destino",
            text: order.destination.format(),
            maxLines: 3,
          ),
        if (order.deliveryPosition != null)
          IconTextRow(
            iconData: Icons.numbers,
            label: "Posição da entrega na rota",
            text: '${order.deliveryPosition!}ª',
            maxLines: 3,
          ),
        if (order.payment != null) ...<Widget>[
          const Text(
            "Pagamento",
            style: TextStyle(
              fontSize: 18,
              fontWeight: FontWeight.bold,
            ),
          ),
          IconTextRow(
            iconData: Icons.monetization_on,
            label: 'Valor',
            text:
                'R\$ ${NumberFormat('#,##0.00', 'pt_BR').format(order.payment!.amount)}',
          ),
          IconTextRow(
            iconData: order.payment!.status == PaymentOrderStatus.paid
                ? Icons.attach_money_outlined
                : Icons.money_off,
            label: 'Status',
            text: order.payment!.status.format(),
          ),
          IconTextRow(
            iconData: Icons.payments,
            label: 'Tipo',
            text: order.payment!.type.format(),
          ),
        ],
        if (order.comments != null && order.comments!.isNotEmpty)
          Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              const Divider(),
              const Text(
                'Comentários',
                style: TextStyle(
                  fontSize: 16,
                  fontWeight: FontWeight.bold,
                ),
              ),
              Text(
                order.comments!,
              ),
            ],
          ),
      ],
    );
  }
}
