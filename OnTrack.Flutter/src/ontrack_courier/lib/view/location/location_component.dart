import 'package:flutter/material.dart';
import 'package:permission_handler/permission_handler.dart';
import 'package:ontrack_courier/extensions/set_state_extension.dart';
import 'package:ontrack_courier/geolocation/location_tracking_service.dart';

class LocationComponent extends StatefulWidget {
  const LocationComponent({super.key});

  @override
  _LocationComponentState createState() => _LocationComponentState();
}

class _LocationComponentState extends State<LocationComponent> {
  final _trackingService = LocationTrackingService();
  bool? _canAccessInApp;
  bool? _canAccessInBackground;

  @override
  void initState() {
    super.initState();
    _verifyAccess();
  }

  @override
  Widget build(BuildContext context) {
    return Card(
      child: Column(
        children: [
          ListTile(
            title: const Text(
              'Para uma experiência personalizada, precisamos da sua localização. Por favor, habilite o acesso à localização nas configurações do seu dispositivo',
              textAlign: TextAlign.center,
            ),
            subtitle: Column(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                const Divider(),
                Row(
                  crossAxisAlignment: CrossAxisAlignment.baseline,
                  textBaseline: TextBaseline.ideographic,
                  children: [
                    const Expanded(
                      child: Padding(
                        padding: EdgeInsets.only(right: 10),
                        child: Text('Durante o uso do app:'),
                      ),
                    ),
                    _isEnableCheck(_canAccessInApp),
                  ],
                ),
                const SizedBox(
                  height: 12,
                ),
                Row(
                  crossAxisAlignment: CrossAxisAlignment.baseline,
                  textBaseline: TextBaseline.ideographic,
                  children: [
                    const Expanded(
                      child: Padding(
                        padding: EdgeInsets.only(right: 10),
                        child: Text('No plano de fundo:'),
                      ),
                    ),
                    _isEnableCheck(_canAccessInBackground),
                  ],
                )
              ],
            ),
          ),
          if (_canAccessInApp == false) const Divider(),
          if (_canAccessInApp == false)
            TextButton.icon(
              onPressed: () async {
                await _trackingService.requestPermission();
                await _verifyAccess();
              },
              icon: const Icon(Icons.track_changes),
              label: const Text('Permitir durante o uso'),
            ),
          if (_canAccessInApp == true && _canAccessInBackground == false)
            const Divider(),
          if (_canAccessInApp == true && _canAccessInBackground == false)
            TextButton.icon(
              onPressed: () async {
                await _trackingService.requestPermissionInBackground();
                await _verifyAccess();
              },
              icon: const Icon(Icons.track_changes),
              label: const Text('Permitir no plano de fundo (recomendado)'),
            ),
          if (_canAccessInApp == false || _canAccessInBackground == false)
            TextButton(
              onPressed: () {
                openAppSettings();
                //AppSettings.openAppSettings(
                //type: AppSettingsType.location,
                //);
              },
              child: const Text('Abrir configurações de localização'),
            )
        ],
      ),
    );
  }

  _isEnableCheck(bool? value) {
    if (value == null) {
      return const SizedBox(
        width: 20,
        height: 20,
        child: CircularProgressIndicator(),
      );
    }

    return Expanded(
      child: Text(
        textAlign: TextAlign.right,
        value ? 'Permitido' : 'Não permitido',
        style: TextStyle(
          color: value ? Colors.green : Colors.redAccent,
        ),
      ),
    );
  }

  Future<void> _verifyAccess() async {
    setStateIfMounted(() {
      _canAccessInApp = null;
      _canAccessInBackground = null;
    });

    var foreground = await _trackingService.checkPermissionForLocation();
    var background = await _trackingService.checkPermissionForLocationAlways();

    setStateIfMounted(() {
      _canAccessInApp = foreground;
      _canAccessInBackground = background;
    });
  }
}
