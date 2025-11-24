import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:ontrack_courier/view/home.dart';
import 'package:ontrack_courier/view/login.dart';
import 'package:ontrack_courier/view_model/delivery_manager.dart';
import 'package:provider/provider.dart';

import 'view/initialization_screen.dart';

class App extends StatelessWidget {
  final ThemeMode themeMode;

  const App({super.key, this.themeMode = ThemeMode.system});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      debugShowCheckedModeBanner: false,
      title: 'Vai Vuado',
      themeMode: themeMode,
      theme: ThemeData(
        useMaterial3: true,
        // light
        colorScheme: _getLightTheme(),
      ),
      darkTheme: ThemeData(
        useMaterial3: true,
        // dark
        colorScheme: _getDarkTheme(),
      ),
      builder: (context, child) {
        SystemChrome.setEnabledSystemUIMode(SystemUiMode.edgeToEdge);

        return child!;
      },
      initialRoute: 'initialize',
      routes: {
        '/': (_) => const InitializationScreen(),
        Login.routeName: (_) => const Login(),
        Home.routeName: (_) => MultiProvider(
          providers: [ChangeNotifierProvider(create: (_) => DeliveryManager())],
          child: const Home(),
        ),
      },
    );
  }

  ColorScheme _getLightTheme() {
    return const ColorScheme(
      brightness: Brightness.light,
      primary: Color(0xFFFF6B00),
      surfaceTint: Color(0xff8d4d2d),
      onPrimary: Color(0xffffffff),
      primaryContainer: Color(0xffffdbcc),
      onPrimaryContainer: Color(0xff703718),
      secondary: Color(0xff765749),
      onSecondary: Color(0xffffffff),
      secondaryContainer: Color(0xffffdbcc),
      onSecondaryContainer: Color(0xff5c4033),
      tertiary: Color(0xff655f31),
      onTertiary: Color(0xffffffff),
      tertiaryContainer: Color(0xffede4a9),
      onTertiaryContainer: Color(0xff4d481c),
      error: Color(0xffba1a1a),
      onError: Color(0xffffffff),
      errorContainer: Color(0xffffdad6),
      onErrorContainer: Color(0xff93000a),
      surface: Color(0xfffff8f6),
      onSurface: Color(0xff221a16),
      onSurfaceVariant: Color(0xff52443d),
      outline: Color(0xff85736c),
      outlineVariant: Color(0xffd7c2b9),
      shadow: Color(0xff000000),
      scrim: Color(0xff000000),
      inverseSurface: Color(0xff382e2a),
      inversePrimary: Color(0xffffb693),
      primaryFixed: Color(0xffffdbcc),
      onPrimaryFixed: Color(0xff351000),
      primaryFixedDim: Color(0xffffb693),
      onPrimaryFixedVariant: Color(0xff703718),
      secondaryFixed: Color(0xffffdbcc),
      onSecondaryFixed: Color(0xff2c160b),
      secondaryFixedDim: Color(0xffe6beac),
      onSecondaryFixedVariant: Color(0xff5c4033),
      tertiaryFixed: Color(0xffede4a9),
      onTertiaryFixed: Color(0xff201c00),
      tertiaryFixedDim: Color(0xffd0c88f),
      onTertiaryFixedVariant: Color(0xff4d481c),
      surfaceDim: Color(0xffe8d6d0),
      surfaceBright: Color(0xfffff8f6),
      surfaceContainerLowest: Color(0xffffffff),
      surfaceContainerLow: Color(0xfffff1eb),
      surfaceContainer: Color(0xfffceae3),
      surfaceContainerHigh: Color(0xfff6e5de),
      surfaceContainerHighest: Color(0xfff0dfd8),
    );
  }

  ColorScheme _getDarkTheme() {
    return const ColorScheme(
      brightness: Brightness.dark,
      primary: Color(0xFFFF6B00),
      surfaceTint: Color(0xffffb693),
      onPrimary: Colors.white,
      primaryContainer: Color(0xff703718),
      onPrimaryContainer: Color(0xffffdbcc),
      secondary: Color(0xffe6beac),
      onSecondary: Color(0xff432a1e),
      secondaryContainer: Color(0xff5c4033),
      onSecondaryContainer: Color(0xffffdbcc),
      tertiary: Color(0xffd0c88f),
      onTertiary: Color(0xff363107),
      tertiaryContainer: Color(0xff4d481c),
      onTertiaryContainer: Color(0xffede4a9),
      error: Color(0xffffb4ab),
      onError: Color(0xff690005),
      errorContainer: Color(0xff93000a),
      onErrorContainer: Color(0xffffdad6),
      surface: Color(0xFF131313),
      onSurface: Color(0xfff0dfd8),
      onSurfaceVariant: Color(0xffd7c2b9),
      outline: Color(0xffa08d85),
      outlineVariant: Color(0xff52443d),
      shadow: Color(0xff000000),
      scrim: Color(0xff000000),
      inverseSurface: Color(0xfff0dfd8),
      inversePrimary: Color(0xff8d4d2d),
      primaryFixed: Color(0xffffdbcc),
      onPrimaryFixed: Color(0xff351000),
      primaryFixedDim: Color(0xffffb693),
      onPrimaryFixedVariant: Color(0xff703718),
      secondaryFixed: Color(0xffffdbcc),
      onSecondaryFixed: Color(0xff2c160b),
      secondaryFixedDim: Color(0xffe6beac),
      onSecondaryFixedVariant: Color(0xff5c4033),
      tertiaryFixed: Color(0xffede4a9),
      onTertiaryFixed: Color(0xff201c00),
      tertiaryFixedDim: Color(0xffd0c88f),
      onTertiaryFixedVariant: Color(0xff4d481c),
      surfaceDim: Color(0xff1a120e),
      surfaceBright: Color(0xff423732),
      surfaceContainerLowest: Color(0xff140c09),
      surfaceContainerLow: Color(0xff0d0d0d),
      surfaceContainer: Color(0xff090909),
      surfaceContainerHigh: Color(0xff322824),
      surfaceContainerHighest: Color(0xff3d332e),
    );
  }
}
