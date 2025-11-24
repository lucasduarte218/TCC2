import 'package:flutter/material.dart';

class ColorPalleteViewer extends StatelessWidget {
  const ColorPalleteViewer({super.key});

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      padding: const EdgeInsets.symmetric(horizontal: 4.0, vertical: 8.0),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          const Card(
            child: ListTile(
              leading: Icon(Icons.info),
              title: Text('Card comum'),
            ),
          ),
          Card(
            color: Theme.of(context).colorScheme.primaryContainer,
            child: Column(
              children: [
                const ListTile(
                  leading: Icon(Icons.info),
                  title: Text('primary container'),
                  subtitle: Text('Primary text'),
                ),
                const Text('Texto sem formatação'),
                Text(
                  'onPrimary',
                  style:
                      TextStyle(color: Theme.of(context).colorScheme.onPrimary),
                ),
                Text(
                  'onPrimaryContainer',
                  style: TextStyle(
                      color: Theme.of(context).colorScheme.onPrimaryContainer),
                ),
              ],
            ),
          ),
          Card(
            color: Theme.of(context).colorScheme.secondaryContainer,
            child: Column(
              children: [
                const ListTile(
                  leading: Icon(Icons.info),
                  title: Text('Secondary container'),
                  subtitle: Text('Secondary text'),
                ),
                const Text('Texto sem formatação'),
                Text(
                  'onSecondary',
                  style: TextStyle(
                      color: Theme.of(context).colorScheme.onSecondary),
                ),
                Text(
                  'onSecondaryContainer',
                  style: TextStyle(
                      color:
                          Theme.of(context).colorScheme.onSecondaryContainer),
                ),
              ],
            ),
          ),
          Card(
            color: Theme.of(context).colorScheme.tertiaryContainer,
            child: Column(
              children: [
                const ListTile(
                  leading: Icon(Icons.info),
                  title: Text('tertiary container'),
                  subtitle: Text('Secondary text'),
                ),
                const Text('Texto sem formatação'),
                Text(
                  'onTertiary',
                  style: TextStyle(
                      color: Theme.of(context).colorScheme.onTertiary),
                ),
                Text(
                  'onTertiaryContainer',
                  style: TextStyle(
                      color: Theme.of(context).colorScheme.onTertiaryContainer),
                ),
              ],
            ),
          ),
          Container(
            color: Theme.of(context).colorScheme.primary,
            child: Padding(
              padding: const EdgeInsets.all(8.0),
              child: Text(
                'Container',
                style:
                    TextStyle(color: Theme.of(context).colorScheme.onPrimary),
              ),
            ),
          ),
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceAround,
            children: [
              const Center(
                child: SizedBox(
                  width: 25,
                  height: 25,
                  child: CircularProgressIndicator(),
                ),
              ),
              Container(
                width: 5,
              ),
              const Expanded(child: LinearProgressIndicator()),
            ],
          ),
          const Padding(
            padding: EdgeInsets.all(8.0),
            child: TextField(
              decoration: InputDecoration(
                border: OutlineInputBorder(),
                labelText: 'TextField',
                hintText: 'Digite algo...',
              ),
            ),
          ),
          Container(
            color: Theme.of(context).colorScheme.surface,
            child: Text(
              'Texto em um Container com cor de surface',
              style: TextStyle(
                color: Theme.of(context).colorScheme.onSurface,
              ),
            ),
          ),
          Row(
            children: [
              Expanded(
                child: FilledButton(
                  onPressed: () {},
                  child: const Text('FilledButton'),
                ),
              ),
              Container(
                width: 5,
              ),
              const Expanded(
                child: FilledButton(
                  onPressed: null,
                  child: Text('FilledButton disable'),
                ),
              ),
            ],
          ),
          Row(
            children: [
              Expanded(
                  child: ElevatedButton(
                onPressed: () {},
                child: const Text('ElevatedButton'),
              )),
              Container(
                width: 5,
              ),
              const Expanded(
                child: ElevatedButton(
                  onPressed: null,
                  child: Text('ElevatedButton disable'),
                ),
              ),
            ],
          ),
          Row(
            children: [
              Expanded(
                child: TextButton(
                  onPressed: () {},
                  child: const Text('TextButton'),
                ),
              ),
              Container(
                width: 5,
              ),
              const Expanded(
                child: TextButton(
                  onPressed: null,
                  child: Text('TextButton disable'),
                ),
              ),
            ],
          ),
          Row(
            children: [
              Expanded(
                child: IconButton(
                  onPressed: () {},
                  icon: const Icon(Icons.bluetooth_connected_sharp),
                ),
              ),
              Container(
                width: 5,
              ),
              const Expanded(
                child: IconButton(
                  onPressed: null,
                  icon: Icon(Icons.bluetooth_connected_sharp),
                ),
              ),
            ],
          ),
          Text(
            'Mensagem de erro',
            style: TextStyle(color: Theme.of(context).colorScheme.error),
          ),
          Container(
            color: Theme.of(context).colorScheme.errorContainer,
            child: Padding(
              padding: const EdgeInsets.symmetric(horizontal: 18, vertical: 12),
              child: Text(
                'ErrorContainer',
                style: TextStyle(
                    color: Theme.of(context).colorScheme.onErrorContainer),
              ),
            ),
          ),
        ],
      ),
    );
  }
}
