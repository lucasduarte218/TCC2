# Regras básicas de ProGuard para o aplicativo

# Regras de Keep para Play Feature Delivery e outros componentes
-keep class com.google.android.play.core.** { *; }
-keep class com.google.android.gms.** { *; }

# Mantenha as anotações Flutter
-keep class io.flutter.app.** { *; }
-keep class io.flutter.plugin.** { *; }
-keep class io.flutter.util.** { *; }
-keep class io.flutter.view.** { *; }
-keep class io.flutter.** { *; }
-keep class io.flutter.plugins.** { *; }
-keep class io.flutter.embedding.** { *; }
-keep class io.flutter.embedding.engine.** { *; }

# Mantenha as classes R que são referenciadas em XML
-keepclassmembers class **.R$* {
    public static <fields>;
}

# Mantenha as anotações Gson que são usadas para serialização/desserialização
-keepattributes *Annotation*
-keepattributes Signature
-keepattributes Exceptions

# Regras específicas para aplicativo de entregador
-keep class com.llvalley.ontrack_courier.** { *; }

# Ignorando avisos para classes que podem estar ausentes
-dontwarn com.google.android.play.core.splitcompat.**
-dontwarn com.google.android.play.core.splitinstall.**
-dontwarn com.google.android.play.core.tasks.**
