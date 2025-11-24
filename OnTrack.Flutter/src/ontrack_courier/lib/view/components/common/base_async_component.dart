import 'package:flutter/material.dart';
import 'package:ontrack_courier/extensions/set_state_extension.dart';

abstract class BaseAsyncComponent extends StatefulWidget {
  const BaseAsyncComponent({super.key});

  @override
  BaseAsyncComponentState createState() => getBaseAsyncComponentState();

  BaseAsyncComponentState getBaseAsyncComponentState();
}

abstract class BaseAsyncComponentState<T extends BaseAsyncComponent>
    extends State<T> {
  bool _isLoading = false;
  String? _errorMessage;

  Future<void> startAsyncOperation() async {
    setStateIfMounted(() {
      _isLoading = true;
      _errorMessage = null;
    });
    try {
      await performAsyncOperation();

      setStateIfMounted(() => _isLoading = false);
    } catch (e) {
      setStateIfMounted(() {
        _isLoading = false;
        _errorMessage = e.toString();
      });
    }
  }

  Future<void> performAsyncOperation();

  @override
  void initState() {
    super.initState();
    startAsyncOperation();
  }

  @override
  Widget build(BuildContext context) {
    if (_isLoading) {
      return getProgressState(context);
    }
    if (_errorMessage != null) {
      return getErrorState(context);
    }
    return buildComponent(context);
  }

  Widget buildComponent(BuildContext context);

  Widget getErrorState(BuildContext context) {
    return Column(
      mainAxisAlignment: MainAxisAlignment.center,
      children: [
        Padding(
            padding:
                const EdgeInsets.symmetric(vertical: 2.0, horizontal: 12.0),
            child: Text(
              _errorMessage!,
              textAlign: TextAlign.center,
            )),
        Padding(
          padding: const EdgeInsets.symmetric(vertical: 2.0, horizontal: 12.0),
          child: Container(
            constraints: const BoxConstraints(
              maxWidth: 360,
            ),
            width: double.infinity,
            child: FilledButton(
              onPressed: startAsyncOperation,
              child: const Text('Tentar novamente'),
            ),
          ),
        ),
      ],
    );
  }

  Widget getProgressState(BuildContext context) {
    return const Center(child: CircularProgressIndicator());
  }
}
