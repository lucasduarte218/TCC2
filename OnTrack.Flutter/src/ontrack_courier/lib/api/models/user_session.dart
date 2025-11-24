import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:ontrack_courier/api/models/authentication_user_token.dart';

class UserSessionManager {
  static final UserSessionManager _instance = UserSessionManager._internal();
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  factory UserSessionManager() {
    return _instance;
  }

  UserSessionManager._internal();

  Future<void> storeUserTokens(AuthenticationUserToken user) async {
    await _storage.write(key: 'accessToken', value: user.accessToken);
    await _storage.write(key: 'refreshToken', value: user.refreshToken);
    await _storage.write(key: 'username', value: user.username);
  }

  Future<AuthenticationUserToken> getUserTokens() async {
    String? accessToken = await _storage.read(key: 'accessToken');
    String? refreshToken = await _storage.read(key: 'refreshToken');
    String? username = await _storage.read(key: 'username');

    if (accessToken == null || refreshToken == null || username == null) {
      throw Exception('No user tokens found');
    }

    return AuthenticationUserToken(
      accessToken: accessToken,
      refreshToken: refreshToken,
      username: username,
    );
  }

  Future<void> clearUserSession() async {
    try {
      await _storage.delete(key: 'accessToken');
      await _storage.delete(key: 'refreshToken');
      await _storage.delete(key: 'username');
    } catch (e) {
      print('Erro ao limpar a sessão do usuário: $e');
    }
  }

  Future<bool> isLoggedIn() async {
    try {
      var _ = await getUserTokens();
      return true;
    } catch (_) {
      return false;
    }
  }
}
