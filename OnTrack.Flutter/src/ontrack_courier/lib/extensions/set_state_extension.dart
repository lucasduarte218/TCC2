import 'package:flutter/widgets.dart';

extension FlutterStateExt<T extends StatefulWidget> on State<T> {
  void setStateIfMounted(VoidCallback fn, {bool alwaysRunFunction = true}) {
    if (mounted) {
      // ignore: invalid_use_of_protected_member
      setState(fn);
    } else if (alwaysRunFunction) {
      fn();
    }
  }
}
