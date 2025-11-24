class AuthenticationUserToken {
  final String refreshToken;
  final String accessToken;
  final String username;

  AuthenticationUserToken({
    required this.refreshToken,
    required this.accessToken,
    required this.username,
  });

  factory AuthenticationUserToken.fromJson(Map<String, dynamic> json) {
    return AuthenticationUserToken(
      refreshToken: json['refreshToken'],
      accessToken: json['accessToken'],
      username: json['username'],
    );
  }
}
