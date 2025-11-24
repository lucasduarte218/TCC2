package com.llvalley.ontrack_courier

import io.flutter.app.FlutterApplication

/**
 * Classe de aplicação personalizada que estende FlutterApplication
 * Sem depender do SplitCompatApplication do Play Core
 * Compatível com Android 14 (API 34)
 */
class Application : FlutterApplication() {
    override fun onCreate() {
        super.onCreate()
        // Inicializações adicionais podem ser feitas aqui
    }
}
