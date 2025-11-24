extension LinqLikeExtensions<T> on Iterable<T> {
  Iterable<TResult> selectMany<TResult>(
      Iterable<TResult> Function(T) selector) {
    return expand(selector);
  }

  T? firstOrDefault(bool Function(T) test, {T? defaultValue}) {
    for (var element in this) {
      if (test(element)) return element;
    }
    return defaultValue;
  }
}

extension FindAndReplace<T> on List<T> {
  bool findAndReplace(T newItem, bool Function(T) test) {
    for (int i = 0; i < length; i++) {
      if (test(this[i])) {
        this[i] = newItem;
        return true;
      }
    }
    return false;
  }
}
