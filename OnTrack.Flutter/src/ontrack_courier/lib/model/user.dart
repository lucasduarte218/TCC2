import 'package:ontrack_courier/model/address.dart';

class User {
  String username;
  String name;
  String? email;
  String? cpf;
  String? phone;
  Address? address;

  User(
      {required this.username,
      required this.name,
      this.email,
      this.cpf,
      this.phone,
      this.address});

  factory User.fromJson(Map<String, dynamic> json) {
    return User(
      name: json['name'],
      cpf: json['cpf'],
      email: json['email'],
      username: json['username'],
      address:
          json['address'] != null ? Address.fromJson(json['address']) : null,
    );
  }
}
