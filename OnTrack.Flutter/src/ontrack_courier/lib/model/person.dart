import 'package:ontrack_courier/model/enums/person_type.dart';

class Person {
  int personId;
  String name;
  String? cpf;
  String? phone;
  String? email;
  PersonType type;

  Person(
      {required this.personId,
      required this.name,
      this.cpf,
      this.phone,
      this.email,
      required this.type});
}
