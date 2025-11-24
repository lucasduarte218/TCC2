import 'package:shared_preferences/shared_preferences.dart';

class PreferenceHelper {
  static SharedPreferences? _preferences;

  static Future init() async {
    _preferences = await SharedPreferences.getInstance();
  }

  static Future<bool> saveString(String key, String value) async {
    return _preferences?.setString(key, value) ?? Future.value(false);
  }

  static String? getString(String key) {
    return _preferences?.getString(key);
  }

  static Future<bool> saveBoolean(String key, bool value) async {
    return _preferences?.setBool(key, value) ?? Future.value(false);
  }

  static bool? getBoolean(String key) {
    return _preferences?.getBool(key);
  }
}
