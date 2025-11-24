import 'package:ontrack_courier/api/models/ontrack_exception.dart';

class ApiResponse<T> {
  final bool success;
  final String message;
  final T? data;
  late int httpStatusCode;

  ApiResponse(
      {required this.success,
      required this.message,
      this.data,
      required this.httpStatusCode});

  factory ApiResponse.fromJson(Map<String, dynamic> json,
      T Function(dynamic) fromJsonT, int httpStatusCode) {
    return ApiResponse<T>(
        success: json['success'],
        message: json['message'],
        data: json['data'] == null ? null : fromJsonT(json['data']),
        httpStatusCode: httpStatusCode);
  }

  void ensureSuccess() {
    if (!this.success) {
      throw OnTrackException(this.message);
    }
  }
}
