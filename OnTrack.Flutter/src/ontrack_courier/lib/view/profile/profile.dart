import 'package:flutter/material.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/model/user.dart';
import 'package:ontrack_courier/view/login.dart';

class ProfileComponent extends StatelessWidget {
  final User user;

  const ProfileComponent({super.key, required this.user});

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      padding: const EdgeInsets.symmetric(horizontal: 4.0, vertical: 8.0),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Center(
            child: CircleAvatar(
              radius: 40.0,
              child: Text(
                _getInitials(user.name),
                style: Theme.of(context).textTheme.headlineMedium,
              ),
            ),
          ),
          const SizedBox(height: 8.0),
          Text(
            user.name,
            textAlign: TextAlign.center,
            style: const TextStyle(fontSize: 20.0, fontWeight: FontWeight.bold),
          ),
          const SizedBox(height: 4.0),
          Text(user.email ?? "", textAlign: TextAlign.center),
          const SizedBox(height: 8.0),
          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 16.0),
            child: Text(user.username, textAlign: TextAlign.center),
          ),
          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 16.0),
            child: Text(_formatCpf(user.cpf), textAlign: TextAlign.center),
          ),
          /*const Divider(),
          Text(
            'Localização',
            textAlign: TextAlign.center,
            style: Theme.of(context).textTheme.titleLarge,
          ),
          const LocationComponent(),*/
          const Divider(),
          TextButton(
            onPressed: () async {
              try {
                Navigator.pushReplacementNamed(context, Login.routeName);
                await OnTrackApiService().logout();
              } catch (e) {
                // avoid errors
              }
            },
            child: const Text('Deslogar'),
          ),
        ],
      ),
    );
  }

  String _getInitials(String fullName) {
    List<String> names = fullName.trim().split(' ');
    names.removeWhere((name) => name.isEmpty);
    if (names.length >= 2) {
      return '${names.first[0].toUpperCase()}${names.last[0].toUpperCase()}';
    } else if (names.length == 1) {
      return names.first[0].toUpperCase();
    } else {
      return '';
    }
  }

  String _formatCpf(String? value) {
    if (value == null || value.isEmpty) {
      return '';
    }
    String numericValue = value.replaceAll(RegExp(r'\D'), '');
    if (numericValue.length != 11) {
      return 'CPF inválido';
    }
    String formattedCpf = numericValue.replaceFirstMapped(
      RegExp(r'(\d{3})(\d{3})(\d{3})(\d{2})'),
      (Match m) => '${m[1]}.${m[2]}.${m[3]}-${m[4]}',
    );

    return formattedCpf;
  }
}
