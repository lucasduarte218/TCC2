import 'package:flutter/widgets.dart';

abstract class BaseViewModel<T> with ChangeNotifier {
  bool _isLoading = false;
  String? _error;
  T? _item;

  bool get isLoading => _isLoading;

  String? get error => _error;

  T? get item => _item;

  void setLoading(bool loading) {
    _isLoading = loading;
    notifyListeners();
  }

  void setError(String? error) {
    _error = error;
    notifyListeners();
  }

  void setItem(T? item) {
    _item = item;
    notifyListeners();
  }

  Future<void> refreshItem() async {
    setLoading(true);
    setError(null);
    try {
      setItem(await getItem());
    } catch (e) {
      setError(e.toString());
    } finally {
      setLoading(false);
    }
  }

  Future<T> getItem();
}
