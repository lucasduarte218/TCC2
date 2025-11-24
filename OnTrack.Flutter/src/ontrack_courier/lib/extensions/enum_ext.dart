extension EnumExtension on Enum {
  String get name => toString().split('.').last;

  static T parse<T extends Enum>(String key, List<T> values) {
    return values.firstWhere(
      (v) => v.toString().split('.').last.toLowerCase() == key.toLowerCase(),
      orElse: () => throw ArgumentError('Value not found.'),
    );
  }
}
