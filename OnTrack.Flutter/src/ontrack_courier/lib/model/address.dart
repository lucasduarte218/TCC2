class Address {
  String? postalCode;
  String? state;
  String? city;
  String? district;
  String? street;
  String? number;
  String? complement;
  String? reference;
  double? latitude;
  double? longitude;

  Address(
      {this.postalCode,
      this.state,
      this.city,
      this.district,
      this.street,
      this.number,
      this.complement,
      this.reference,
      this.latitude,
      this.longitude});

  factory Address.fromJson(Map<String, dynamic> json) {
    return Address(
      postalCode: json['postalCode'] ?? '',
      state: json['state'] ?? '',
      city: json['city'] ?? '',
      district: json['district'] ?? '',
      street: json['street'] ?? '',
      number: json['number'] ?? '',
      complement: json['complement'] ?? '',
      reference: json['reference'] ?? '',
      latitude: json['latitude'] != null
          ? double.parse(json['latitude'].toString())
          : null,
      longitude: json['longitude'] != null
          ? double.parse(json['longitude'].toString())
          : null,
    );
  }
}
