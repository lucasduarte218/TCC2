import 'package:ontrack_courier/model/address.dart';

extension AddressExtension on Address? {
  String format() {
    if (this == null) {
      return "";
    }
    final address = this!;
    List<String> lines = [];
    String firstLine = [address.street, address.number, address.complement]
        .where((x) => x != null && x.isNotEmpty)
        .join(", ");
    if (firstLine.isNotEmpty) lines.add(firstLine);
    if (address.district != null && address.district!.isNotEmpty) {
      lines.add(address.district!);
    }
    String lastLine = [address.postalCode, address.city, address.state]
        .where((x) => x != null && x.isNotEmpty)
        .join(" ");
    if (lastLine.isNotEmpty) lines.add(lastLine);
    return lines.join(" ");
  }
}
