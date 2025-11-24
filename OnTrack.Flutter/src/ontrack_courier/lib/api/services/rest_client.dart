import 'package:dio/dio.dart';

class RestClient {
  final Dio _dio;

  RestClient({required String baseUrl, String? jwtToken})
      : _dio = Dio(
          BaseOptions(
            baseUrl: baseUrl,
            headers:
                jwtToken != null ? {'Authorization': 'Bearer $jwtToken'} : null,
            connectTimeout: const Duration(seconds: 15),
            receiveTimeout: const Duration(seconds: 45),
          ),
        );

  Future<Response> get(String endpoint) async {
    return await _dio.get(endpoint);
  }

  Future<Response> post(String endpoint, dynamic data) async {
    return await _dio.post(endpoint, data: data);
  }

  Future<Response> put(String endpoint, dynamic data) async {
    return await _dio.put(endpoint, data: data);
  }

  Future<Response> delete(String endpoint) async {
    return await _dio.delete(endpoint);
  }

  void setJwtToken(String token) {
    _dio.options.headers['Authorization'] = 'Bearer $token';
  }
}
