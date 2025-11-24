import 'package:flutter/material.dart';
import 'package:grouped_list/grouped_list.dart';
import 'package:provider/provider.dart';
import 'package:ontrack_courier/extensions/delivery_window_status_ext.dart';
import 'package:ontrack_courier/model/enums/delivery_window_status.dart';
import 'package:ontrack_courier/view/components/delivery_window/Card/delivery_window_card.dart';
import 'package:ontrack_courier/view_model/delivery_manager.dart';
import 'package:ontrack_courier/view_model/delivery_window_view_model.dart';

class DeliveryWindowList extends StatelessWidget {
  const DeliveryWindowList({super.key});

  @override
  Widget build(BuildContext context) {
    return Consumer<DeliveryManager>(
      builder: (context, provider, child) => RefreshIndicator(
        onRefresh: provider.refreshItem,
        child: _items(context, provider),
      ),
    );
  }

  Widget _items(BuildContext context, DeliveryManager provider) {
    if (provider.isLoading) {
      return const Center(child: CircularProgressIndicator());
    } else if (provider.error != null) {
      return _errorState(context, provider);
    } else if (provider.item == null || provider.item!.isEmpty) {
      return _emptyState();
    } else {
      return GroupedListView<DeliveryWindowViewModel, DeliveryWindowStatus>(
        elements: provider.item!,
        padding: const EdgeInsets.symmetric(horizontal: 6.0),
        physics: const AlwaysScrollableScrollPhysics(),
        groupBy: (viewModel) => viewModel.status,
        groupSeparatorBuilder: (value) =>
            Center(child: Text('Rotas ${value.format().toLowerCase()}s')),
        itemComparator: (element1, element2) {
          if (element1.status == DeliveryWindowStatus.inProgress) {
            return -1;
          } else if (element2.status == DeliveryWindowStatus.inProgress) {
            return 1;
          }
          const statusValues = DeliveryWindowStatus.values;
          return statusValues
              .indexOf(element1.status)
              .compareTo(statusValues.indexOf(element2.status));
        },
        itemBuilder: (context, window) => ChangeNotifierProvider.value(
          value: window,
          child: Consumer<DeliveryWindowViewModel>(
            builder: (context, viewModel, child) =>
                DeliveryWindowCard(viewModel: viewModel),
          ),
        ),
      );
    }
  }

  Widget _errorState(BuildContext context, DeliveryManager provider) {
    return Stack(
      children: [
        ListView(
          physics: const AlwaysScrollableScrollPhysics(),
        ),
        Center(
          child: Padding(
            padding: const EdgeInsets.all(16.0),
            child: Column(
              mainAxisAlignment: MainAxisAlignment.center,
              children: [
                Text('Algo deu errado (${provider.error})',
                    textAlign: TextAlign.center,
                    style: Theme.of(context).textTheme.headlineMedium),
                Text(
                  provider.error!,
                  textAlign: TextAlign.center,
                  style: TextStyle(
                    color: Theme.of(context).colorScheme.error,
                  ),
                ),
                Center(
                  child: Padding(
                    padding: const EdgeInsets.symmetric(vertical: 2.0),
                    child: Container(
                      width: double.infinity,
                      constraints: const BoxConstraints(maxWidth: 360),
                      child: ElevatedButton(
                        onPressed: () => provider.refreshItem(),
                        child: const Text('Tentar novamente'),
                      ),
                    ),
                  ),
                ),
              ],
            ),
          ),
        ),
      ],
    );
  }

  Widget _emptyState() {
    return Stack(
      children: [
        const Center(
          child: Text('Nenhuma rota disponível.'),
        ),
        ListView(
          physics: const AlwaysScrollableScrollPhysics(),
        ),
      ],
    );
  }
}
