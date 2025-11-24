class Company {
  String? name;
  String? cnpj;
  String? phone;
  String? email;
  String? socialMedia;

  // factory Company.fromMap(Map<String, dynamic>? map) {
  //   if (map == null) {
  //     return Company();
  //   }
  //   return Company(
  //     name: map != null ? map['name'] : '',
  //     cnpj: map != null ? map['cnpj'] : '',
  //     phone: map != null ? map['phone'] : '',
  //     email: map != null ? map['email'] : '',
  //     socialMedia: map != null ? map['socialMedia'] : '',
  //   );
  // }

  static Company? CreateCompanyFromMap(Map<String, dynamic>? map) {
    if (map == null) {
      return null;
    }
    return Company(
      name: map['name'] ?? '',
      cnpj: map['cnpj'] ?? '',
      phone: map['phone'] ?? '',
      email: map['email'] ?? '',
      socialMedia: map['socialMedia'] ?? '',
    );
  }

  Company({
    this.name,
    this.cnpj,
    this.phone,
    this.email,
    this.socialMedia,
  });
}
