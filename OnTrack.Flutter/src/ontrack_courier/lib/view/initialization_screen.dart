import 'package:flutter/material.dart';
import 'package:ontrack_courier/api/models/session_initialization_result.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/extensions/set_state_extension.dart';
import 'package:ontrack_courier/view/home.dart';
import 'package:ontrack_courier/view/login.dart';

class InitializationScreen extends StatefulWidget {
  const InitializationScreen({super.key});

  @override
  _InitializationScreenState createState() => _InitializationScreenState();
}

class _InitializationScreenState extends State<InitializationScreen> {
  final OnTrackApiService apiService = OnTrackApiService();
  bool _isLoading = true;
  String _errorMessage = "";

  @override
  void initState() {
    super.initState();
    _initializeSession();
  }

  Future<void> _initializeSession() async {
    if (!mounted) return;
    setStateIfMounted(() {
      _isLoading = true;
      _errorMessage = "";
    });

    try {
      String message = "";
      SessionInitializationResult result =
          await apiService.tryInitializeSession();
      if (!mounted) return;
      switch (result) {
        case SessionInitializationResult.success:
          Navigator.pushReplacementNamed(context, Home.routeName);
          break;
        case SessionInitializationResult.invalidCredentials:
          Navigator.pushReplacementNamed(context, Login.routeName);
          break;
        case SessionInitializationResult.networkError:
          message = "Verifique a sua conexão com a internet (networkError)";
          break;
        case SessionInitializationResult.timeout:
          message = "O servidor não respondeu a tempo (timeout)";
          break;
        case SessionInitializationResult.serverUnavailable:
          message =
              "O servidor não respondeu com sucesso (Error 500 serverUnavailable)";
          break;
        default:
          message =
              "Não foi possível inicializar a sessão. Tente novamente mais tarde ($result)";
          break;
      }

      setStateIfMounted(() {
        _errorMessage = message;
      });
    } catch (e) {
      setState(() {
        _errorMessage =
            'Não foi possível inicializar a sessão. Tente novamente mais tarde.';
      });
    } finally {
      setStateIfMounted(() {
        _isLoading = false;
      });
    }
  }

  Future<void> _logout() async {
    try {
      if (!mounted) return;
      setStateIfMounted(() {
        _isLoading = true;
        _errorMessage = "";
      });
      await apiService.logout();
    } catch (_) {}
    if (!mounted) return;
    Navigator.pushReplacementNamed(context, Home.routeName);
  }

  @override
  Widget build(BuildContext context) {
    final isDarkMode = Theme.of(context).brightness == Brightness.dark;
    return Scaffold(
      body: Padding(
        padding: const EdgeInsets.all(24.0),
        child: Center(
          child: _isLoading
              ? Column(
                  crossAxisAlignment: CrossAxisAlignment.center,
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    Padding(
                      padding: const EdgeInsets.all(50),
                      child: Image.asset(
                        isDarkMode
                            ? 'assets/logos/logo-white.png'
                            : 'assets/logos/logo-black.png',
                      ),
                    ),
                    const CircularProgressIndicator()
                  ],
                )
              : Column(
                  crossAxisAlignment: CrossAxisAlignment.center,
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    const Text(
                      "Um erro aconteceu ao tentar entrar no Vai Vuado",
                      textAlign: TextAlign.center,
                      style: TextStyle(fontSize: 20),
                    ),
                    Padding(
                      padding: const EdgeInsets.symmetric(vertical: 4.0),
                      child: Text(
                        _errorMessage,
                        textAlign: TextAlign.center,
                      ),
                    ),
                    SizedBox(
                      width: double.infinity,
                      child: FilledButton(
                        child: const Text('Tentar novamente'),
                        onPressed: _initializeSession,
                      ),
                    ),
                    SizedBox(
                      width: double.infinity,
                      child: ElevatedButton(
                        onPressed: _logout,
                        child: const Text("Sair da conta"),
                      ),
                    ),
                  ],
                ),
        ),
      ),
    );
  }
}
