import 'package:flutter/material.dart';

abstract class INotifier {
  void initOperation();
}

class UserNotifierSnackBar<T> implements INotifier {
  late ScaffoldMessengerState _scaffoldMessenger;
  Future<T> Function() asyncOperation;
  String onGoingMessage;
  String Function(dynamic) onErrorMessageGetter;
  String Function(T) onSuccessGetter;

  UserNotifierSnackBar(
      {required BuildContext context,
      required this.asyncOperation,
      required this.onGoingMessage,
      required this.onErrorMessageGetter,
      required this.onSuccessGetter}) {
    _scaffoldMessenger = ScaffoldMessenger.of(context);
  }

  @override
  void initOperation() {
    _showSnackBack(_getProgress(), const Duration(minutes: 1));
    asyncOperation()
        .then((o) => _showSnackBack(
            _getSuccess(onSuccessGetter(o)), const Duration(seconds: 7)))
        .catchError((error) {
      _showSnackBack(
          _getError(onErrorMessageGetter(error)), const Duration(seconds: 7));
    });
  }

  void _showSnackBack(Widget content, Duration duration) {
    _scaffoldMessenger.hideCurrentSnackBar(reason: SnackBarClosedReason.hide);
    _scaffoldMessenger.showSnackBar(
      SnackBar(
        content: content,
        duration: duration,
      ),
    );
  }

  Widget _getProgress() {
    return Row(
      children: [
        const Padding(
          padding: EdgeInsets.only(right: 10.0),
          child: CircularProgressIndicator(),
        ),
        Expanded(
          child: Text(onGoingMessage),
        )
      ],
    );
  }

  Widget _getError(String message) {
    return Row(
      children: [
        const Padding(
          padding: EdgeInsets.only(right: 10.0),
          child: Icon(
            Icons.warning,
            color: Colors.redAccent,
          ),
        ),
        Expanded(
          child: Text(message),
        )
      ],
    );
  }

  Widget _getSuccess(String message) {
    return Row(
      children: [
        const Padding(
          padding: EdgeInsets.only(right: 10.0),
          child: Icon(
            Icons.done,
            color: Colors.green,
          ),
        ),
        Expanded(
          child: Text(message),
        )
      ],
    );
  }
}
