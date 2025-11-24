import 'package:intl/date_symbol_data_local.dart';
import 'package:intl/intl.dart';

extension DateTimeExtension on DateTime? {
  String format(
      [String pattern = 'dd/MM/yyyy', String? locale, int? utcOffset = -3]) {
    if (this == null) return "";

    if (locale != null && locale.isNotEmpty) {
      initializeDateFormatting(locale);
    }

    DateTime dateTimeUtc = this!.toUtc();
    DateTime dateTimeInDesiredUtc = utcOffset != null
        ? dateTimeUtc.add(Duration(hours: utcOffset))
        : dateTimeUtc;

    final DateFormat formatter = DateFormat(pattern, locale);
    final String formatted = formatter.format(dateTimeInDesiredUtc);
    return formatted;
  }
}
