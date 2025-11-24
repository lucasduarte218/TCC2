import 'package:dio/dio.dart';
import 'package:ontrack_courier/api/models/authentication_user_token.dart';
import 'package:ontrack_courier/api/models/ontrack_exception.dart';
import 'package:ontrack_courier/api/models/query_info.dart';
import 'package:ontrack_courier/api/models/session_initialization_result.dart';
import 'package:ontrack_courier/api/models/user_session.dart';
import 'package:ontrack_courier/api/services/api_response.dart';
import 'package:ontrack_courier/api/services/rest_client.dart';
import 'package:ontrack_courier/extensions/enum_ext.dart';
import 'package:ontrack_courier/model/delivery_windows.dart';
import 'package:ontrack_courier/model/enums/delivery_window_status.dart';
import 'package:ontrack_courier/model/enums/order_status.dart';
import 'package:ontrack_courier/model/enums/shipment_type.dart';
import 'package:ontrack_courier/model/order.dart';
import 'package:ontrack_courier/model/order_status_historic.dart';
import 'package:ontrack_courier/model/user.dart';
import 'package:ontrack_courier/model/user_position.dart';

class OnTrackApiService {
  late final RestClient _restClient;
  AuthenticationUserToken? _token;
  User? _user;

  static final OnTrackApiService _instance = OnTrackApiService._internal();

  OnTrackApiService._internal() {
    String baseUrl = 'https://sandboxvaivuado.azurewebsites.net';
    //String baseUrl = "https://10.0.2.2:7193";
    _restClient = RestClient(baseUrl: baseUrl);
  }

  factory OnTrackApiService() => _instance;

  User? get user => _user;

  Future<void> auth(String username, String password) async {
    try {
      ApiResponse<AuthenticationUserToken?> authResponse = await _request(
        () => _restClient.post('/api/v1/auth/login', {
          'username': username,
          'password': password,
        }),
        (data) => AuthenticationUserToken.fromJson(data),
        callRefreshTokenOnUnauthorized: false,
      );

      authResponse.ensureSuccess();

      _token = authResponse.data;
      UserSessionManager sessionManager = UserSessionManager();
      sessionManager.storeUserTokens(_token!);
      _restClient.setJwtToken(_token!.accessToken);

      ApiResponse<User?> userDetailsResponse = await _request(
        () => _restClient.get('/api/v1/users/$username'),
        (data) => User.fromJson(data),
      );

      userDetailsResponse.ensureSuccess();
      _user = userDetailsResponse.data;
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<SessionInitializationResult> tryInitializeSession() async {
    UserSessionManager sessionManager = UserSessionManager();
    try {
      try {
        _token = await sessionManager.getUserTokens();
      } catch (e) {
        return SessionInitializationResult.invalidCredentials;
      }
      _restClient.setJwtToken(_token!.accessToken);

      var response = await _request(
        () => _restClient.get('/api/v1/users/${_token!.username}'),
        (data) => User.fromJson(data),
      );

      if (response.success) {
        _user = response.data;
        return SessionInitializationResult.success;
      } else {
        return SessionInitializationResult.invalidCredentials;
      }
    } on DioException catch (e) {
      return _getSessionInitResultFromDioException(e.type);
    } catch (e) {
      return SessionInitializationResult.unknownError;
    }
  }

  Future<List<Order>> getOrders() async {
    try {
      var response = await _request(
        () => _restClient.get('/api/v1/orders'),
        (data) => (data as List<dynamic>).map((o) => Order.fromJson(o)),
      );

      response.ensureSuccess();

      return response.data!.toList();
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<DeliveryWindow> getDeliveryWindow(int deliveryWindowId) async {
    try {
      var response = await _request(
        () => _restClient.get('/api/v1/deliveryWindows/$deliveryWindowId'),
        (data) => DeliveryWindow.fromJson(data),
      );

      response.ensureSuccess();
      return response.data!;
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<OrderStatusHistoryList> getOrderHistory(int orderId) async {
    try {
      var response = await _request(
        () => _restClient.get('/api/v1/orders/$orderId/statusHistory'),
        (data) => OrderStatusHistoryList.fromJson(data),
      );

      response.ensureSuccess();

      return response.data!;
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<DeliveryWindow?> getActiveDeliveryWindow() async {
    try {
      var response = await _request(
        () => _restClient.get('/api/v1/deliveryWindows/active'),
        (data) => DeliveryWindow.fromJson(data),
      );
      if (response.success) {
        return response.data;
      } else {
        return null;
      }
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<List<DeliveryWindow>> getDeliveryWindows({
    QueryInfo? queryInfo,
  }) async {
    try {
      String endPoint = '/api/v1/deliveryWindows';
      String query = _buildQuery(queryInfo);

      var response = await _request(
        () => _restClient.get('$endPoint?$query'),
        (data) =>
            (data as List<dynamic>).map((dw) => DeliveryWindow.fromJson(dw)),
      );

      response.ensureSuccess();
      return response.data!.toList();
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<void> startDeliveryWindow(int deliveryWindowId) async {
    try {
      var response = await _request(
        () => _restClient.post(
          '/api/v1/deliveryWindows/$deliveryWindowId/start',
          null,
        ),
        (data) => DeliveryWindow.fromJson(data),
      );

      response.ensureSuccess();
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<void> startShipment(int orderId, ShipmentType shipmentType) async {
    try {
      String endPoint = '/api/v1/shipments/$orderId/start';
      var data = {'shipmentType': shipmentType.toString().split('.').last};
      var response = await _request(
        () => _restClient.post(endPoint, data),
        (_) => null,
      );
      response.ensureSuccess();
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<DeliveryWindowStatus> completeShipment(
    int orderId,
    ShipmentType shipmentType,
    String? comments,
  ) async {
    try {
      String endPoint = '/api/v1/shipments/$orderId/complete';
      var data = {
        'shipmentType': shipmentType.toString().split('.').last,
        'comments': comments,
      };
      var response = await _request(
        () => _restClient.post(endPoint, data),
        (data) =>
            EnumExtension.parse(data["status"], DeliveryWindowStatus.values),
      );
      response.ensureSuccess();

      return response.data!;
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<Order> updateOrderStatus(int orderId, OrderStatus newStatus) async {
    try {
      var data = {'status': newStatus.toString().split('.').last};
      var response = await _updateOrder(orderId, data);
      response.ensureSuccess();
      return response.data!;
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<UserPosition> updateLocation(UserPosition position) async {
    try {
      var data = {
        'latitude': position.latitude,
        'longitude': position.longitude,
      };
      var response = await _request(
        () => _restClient.post('/api/v1/userPosition', data),
        (data) => UserPosition.fromJson(data),
      );
      response.ensureSuccess();
      return response.data!;
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<void> refreshToken() async {
    UserSessionManager sessionManager = UserSessionManager();
    _token = await sessionManager.getUserTokens();
    try {
      var response = await _restClient.post('/api/v1/auth/refresh-token', {
        'refreshToken': _token!.refreshToken,
      });
      var apiResponse = ApiResponse<AuthenticationUserToken?>.fromJson(
        response.data,
        (data) => AuthenticationUserToken.fromJson(data),
        response.statusCode!,
      );
      _token = apiResponse.data;
      await sessionManager.storeUserTokens(_token!);
    } catch (_) {
    } finally {
      _restClient.setJwtToken(_token!.accessToken);
    }
  }

  Future<void> logout() async {
    try {
      UserSessionManager sessionManager = UserSessionManager();
      _token = await sessionManager.getUserTokens();
      _restClient.setJwtToken(_token!.refreshToken);
      await sessionManager.clearUserSession();
      await _restClient.post('/api/v1/auth/revoke-token', {});
      _token = null;
    } catch (e) {
      _handleExceptionWithFriendlyMessage(e);
      rethrow;
    }
  }

  Future<ApiResponse<Order>> _updateOrder(int orderId, dynamic data) async {
    return await _request(
      () => _restClient.put('/api/v1/orders/$orderId', data),
      (data) => Order.fromJson(data),
    );
  }

  Future<ApiResponse<T>> _request<T>(
    Future<Response> Function() requestFunction,
    T Function(dynamic) fromJsonT, {
    bool callRefreshTokenOnUnauthorized = true,
  }) async {
    try {
      //await Future.delayed(const Duration(seconds: 60));
      final response = await requestFunction();
      final jsonResponse = response.data;
      return ApiResponse.fromJson(
        jsonResponse,
        fromJsonT,
        response.statusCode!,
      );
    } on DioException catch (e) {
      if (e.response?.statusCode == 401 && callRefreshTokenOnUnauthorized) {
        // token expirou, tentar atualizar e bola pra frente
        await refreshToken();
        return await _request(
          requestFunction,
          fromJsonT,
          callRefreshTokenOnUnauthorized: false,
        );
      } else {
        try {
          final jsonResponse = e.response!.data;
          return ApiResponse.fromJson(
            jsonResponse,
            fromJsonT,
            e.response!.statusCode!,
          );
        } catch (_) {
          throw e;
        }
      }
    }
  }

  void _handleExceptionWithFriendlyMessage(dynamic e) {
    if (e is DioException) {
      switch (e.type) {
        case DioExceptionType.connectionTimeout:
          throw 'A conexão com o servidor expirou. Por favor, verifique sua conexão de internet.';
        case DioExceptionType.sendTimeout:
          throw 'O tempo para enviar a requisição expirou. Por favor, tente novamente.';
        case DioExceptionType.receiveTimeout:
          throw 'O tempo para receber a resposta do servidor expirou. Por favor, tente novamente.';
        case DioExceptionType.badCertificate:
          throw 'Houve um problema com o certificado de segurança. Por favor, contate o suporte.';
        case DioExceptionType.badResponse:
          throw 'Resposta inesperada do servidor. Por favor, verifique os dados enviados.';
        case DioExceptionType.cancel:
          throw 'A requisição foi cancelada. Por favor, tente novamente.';
        case DioExceptionType.connectionError:
          throw 'Erro de conexão. Por favor, verifique sua rede ou tente novamente mais tarde.';
        case DioExceptionType.unknown:
          throw 'Ocorreu um erro desconhecido. Por favor, tente novamente.';
      }
    }
    if (e is OnTrackException) {
      throw e.message;
    } else {
      throw 'Ocorreu um erro inesperado. Por favor, tente novamente';
    }
  }

  SessionInitializationResult _getSessionInitResultFromDioException(
    DioExceptionType exceptionType,
  ) {
    switch (exceptionType) {
      case DioExceptionType.connectionTimeout:
      case DioExceptionType.sendTimeout:
      case DioExceptionType.receiveTimeout:
        return SessionInitializationResult.timeout;
      case DioExceptionType.connectionError:
      case DioExceptionType.cancel:
      case DioExceptionType.badCertificate:
        return SessionInitializationResult.networkError;
      default:
        return SessionInitializationResult.unknownError;
    }
  }

  String _buildQuery(QueryInfo? queryInfo) {
    if (queryInfo == null) {
      return "";
    }
    var parts = [];
    if (queryInfo.status != null && queryInfo.status!.isNotEmpty) {
      parts.add('status=${queryInfo.status!.join(';')}');
    }

    return parts.join('&');
  }
}
