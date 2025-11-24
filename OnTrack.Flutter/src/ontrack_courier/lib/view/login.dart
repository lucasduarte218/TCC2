import 'package:flutter/material.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/error_handle.dart';
import 'package:ontrack_courier/extensions/set_state_extension.dart';
import 'package:ontrack_courier/view/home.dart';
import 'package:package_info_plus/package_info_plus.dart';
import 'package:url_launcher/url_launcher.dart';

class Login extends StatefulWidget {
  static const routeName = '/Login';

  const Login({super.key});

  @override
  State<Login> createState() => _LoginState();
}

class _LoginState extends State<Login> {
  bool isLoading = false;
  String username = "";
  String password = "";

  final _formKey = GlobalKey<FormState>();

  @override
  Widget build(BuildContext context) {
    final isDarkMode = Theme.of(context).brightness == Brightness.dark;

    return Scaffold(
      body: SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(32.0),
          child: Center(
            child: Form(
              key: _formKey,
              child: ConstrainedBox(
                constraints: BoxConstraints(
                  minHeight: MediaQuery.of(context).size.height - 64,
                  maxWidth: 600,
                ),
                child: IntrinsicHeight(
                  child: Column(
                    mainAxisSize: MainAxisSize.min,
                    mainAxisAlignment: MainAxisAlignment.center,
                    crossAxisAlignment: CrossAxisAlignment.stretch,
                    children: [
                      Padding(
                        padding: const EdgeInsets.all(8.0),
                        child: Image.asset(
                          isDarkMode
                              ? 'assets/logos/logo-white.png'
                              : 'assets/logos/logo-black.png',
                          width: 250,
                          height: 100,
                        ),
                      ),
                      Padding(
                        padding: const EdgeInsets.all(8.0),
                        child: TextFormField(
                          keyboardType: TextInputType.text,
                          validator: (value) {
                            if (value == null || value.trim().isEmpty) {
                              return 'Seu usuário não pode ser vazio';
                            }
                            return null;
                          },
                          decoration: const InputDecoration(
                            icon: Icon(Icons.person),
                            hintText: 'Digite seu usuário',
                            labelText: 'Usuário',
                          ),
                          onChanged: (input) => username = input,
                        ),
                      ),
                      Padding(
                        padding: const EdgeInsets.all(8.0),
                        child: TextFormField(
                          keyboardType: TextInputType.text,
                          obscureText: true,
                          validator: (value) {
                            if (value == null || value.isEmpty) {
                              return 'Sua senha não pode ser vazia';
                            }
                            return null;
                          },
                          decoration: const InputDecoration(
                            icon: Icon(Icons.key),
                            hintText: '●●●●●●●●●●●',
                            labelText: 'Senha',
                          ),
                          onChanged: (input) => password = input,
                        ),
                      ),
                      Padding(
                        padding: const EdgeInsets.only(top: 12),
                        child: SizedBox(
                          height: 40,
                          child: FilledButton(
                            onPressed: isLoading
                                ? null
                                : () async => await login(context),
                            child: const Padding(
                              padding: EdgeInsets.all(8.0),
                              child: Text(
                                'Entrar',
                                style: TextStyle(fontSize: 16),
                              ),
                            ),
                          ),
                        ),
                      ),
                      if (isLoading)
                        const Padding(
                          padding: EdgeInsets.symmetric(vertical: 12.0),
                          child: LinearProgressIndicator(),
                        ),
                      Padding(
                        padding: const EdgeInsets.symmetric(vertical: 12.0),
                        child: SizedBox(
                          child: Align(
                            alignment: Alignment.bottomCenter,
                            child: TextButton(
                              style: TextButton.styleFrom(
                                textStyle: const TextStyle(
                                  fontSize: 14,
                                  decoration: TextDecoration.underline,
                                ),
                              ),
                              onPressed: () {
                                _launchUrl();
                              },
                              child: const Text('Esqueci minha senha'),
                            ),
                          ),
                        ),
                      ),
                      Center(
                        child: Padding(
                          padding: const EdgeInsets.only(top: 12.0),
                          // how use FutureBuilder to get the app version?
                          child: FutureBuilder<String>(
                            future: _getAppVersion(),
                            builder: (context, snapshot) {
                              if (snapshot.connectionState ==
                                      ConnectionState.waiting ||
                                  snapshot.hasError) {
                                return Container();
                              } else {
                                return Text(
                                  'Versão ${snapshot.data}',
                                  style: TextStyle(
                                    fontSize: 12,
                                    color: Theme.of(context).disabledColor,
                                  ),
                                );
                              }
                            },
                          ),
                        ),
                      ),
                    ],
                  ),
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }

  Future<void> login(BuildContext context) async {
    if (_formKey.currentState!.validate()) {
      setStateIfMounted(() => isLoading = true);
      FocusManager.instance.primaryFocus?.unfocus();
      try {
        OnTrackApiService apiService = OnTrackApiService();
        await apiService.auth(username, password);

        if (!context.mounted) return;
        Navigator.of(context).pushReplacementNamed(Home.routeName);
      } catch (e) {
        ErrorHandle.errorHandling(context, e.toString());
      }
      setStateIfMounted(() => isLoading = false);
    }
  }

  // load app version
  Future<String> _getAppVersion() async {
    PackageInfo packageInfo = await PackageInfo.fromPlatform();
    return packageInfo.version;
  }

  Future<void> _launchUrl() async {
    final Uri uri = Uri.parse(
      'https://sandbox.vaivuado.com.br/request-password-reset',
    );

    await launchUrl(uri);
  }
}
