plugins {
    id("com.android.application")
    id("kotlin-android")
    // The Flutter Gradle Plugin must be applied after the Android and Kotlin Gradle plugins.
    id("dev.flutter.flutter-gradle-plugin")
}

// Carregando propriedades da keystore
val keystoreProperties = org.jetbrains.kotlin.konan.properties.loadProperties("${project.rootDir}/key.properties")

android {
    namespace = "com.llvalley.ontrack_courier"
    compileSdk = flutter.compileSdkVersion
    // Usando a versão específica do NDK já instalada no sistema (28.1.13356709)
    // em vez da versão padrão fornecida pelo Flutter (flutter.ndkVersion)
    // para garantir compatibilidade com pacotes que exigem NDK versão 27+
    ndkVersion = "28.1.13356709"

    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_11
        targetCompatibility = JavaVersion.VERSION_11
    }

    kotlinOptions {
        jvmTarget = JavaVersion.VERSION_11.toString()
    }

    // Configuração da assinatura do app
    signingConfigs {
        create("release") {
            keyAlias = keystoreProperties.getProperty("keyAlias")
            keyPassword = keystoreProperties.getProperty("keyPassword")
            storeFile = file(keystoreProperties.getProperty("storeFile"))
            storePassword = keystoreProperties.getProperty("storePassword")
        }
    }

    defaultConfig {
        // TODO: Specify your own unique Application ID (https://developer.android.com/studio/build/application-id.html).
        applicationId = "com.llvalley.ontrack_courier"
        // You can update the following values to match your application needs.
        // For more information, see: https://flutter.dev/to/review-gradle-config.
        minSdk = flutter.minSdkVersion
        targetSdk = flutter.targetSdkVersion
        versionCode = flutter.versionCode
        versionName = flutter.versionName
        
        // Necessário para Android 14 (API 34) - correção para BroadcastReceivers
        manifestPlaceholders["isSplitDeliveryEnabled"] = "false"
    }

    buildTypes {
        release {
            // Usando a configuração de assinatura de release
            signingConfig = signingConfigs.getByName("release")
            isMinifyEnabled = true
            proguardFiles(getDefaultProguardFile("proguard-android.txt"), "proguard-rules.pro")
        }
    }
}

dependencies {
    // Utilizando as novas bibliotecas de Play Services em vez das obsoletas Play Core
    // Play Feature Delivery
    implementation("com.google.android.gms:play-services-basement:18.3.0")
    // Play Core Splits
    implementation("com.google.android.play:app-update:2.1.0")
    implementation("com.google.android.play:app-update-ktx:2.1.0")
    implementation("com.google.android.play:feature-delivery:2.1.0") 
    implementation("com.google.android.play:feature-delivery-ktx:2.1.0")
}

flutter {
    source = "../.."
}
