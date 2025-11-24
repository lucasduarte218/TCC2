import 'package:flutter/material.dart';
import 'package:ontrack_courier/api/ontrack_api_service.dart';
import 'package:ontrack_courier/view/delivery_window/current_delivery_window.dart';
import 'package:ontrack_courier/view/delivery_window/delivery_windows_list.dart';
import 'package:ontrack_courier/view/profile/profile.dart';

class Home extends StatefulWidget {
  static const routeName = '/Home';

  const Home({super.key});

  @override
  State<Home> createState() => _HomeState();
}

class _HomeState extends State<Home> {
  final OnTrackApiService _service = OnTrackApiService();

  late List<Widget> _pages = [];

  @override
  void initState() {
    super.initState();
    _pages = [
      const CurrentDeliveryWindowPage(),
      const DeliveryWindowList(),
      ProfileComponent(user: _service.user!),
    ];
  }

  final List<String> pageTitles = ["Rota atual", "Rotas", "Perfil"];

  int _currentPageIndex = 0;

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        shadowColor: Theme.of(context).shadowColor,
        title: Text(pageTitles[_currentPageIndex]),
        /*actions: [
          IconButton(
            icon: const Icon(
              Icons.more_horiz,
            ),
            tooltip: 'Opções',
            onPressed: () {
              ScaffoldMessenger.of(context).showSnackBar(
                  const SnackBar(content: Text('Nada para ver aqui ainda')));
            },
          )
        ],*/
      ),
      body: SafeArea(
        bottom: true,
        maintainBottomViewPadding: true,
        child: IndexedStack(index: _currentPageIndex, children: _pages),
      ),
      bottomNavigationBar: Container(
        decoration: BoxDecoration(
          boxShadow: <BoxShadow>[
            BoxShadow(
              color: Theme.of(context).shadowColor,
              blurRadius: 3,
              spreadRadius: 0.1,
            ),
          ],
        ),
        child: NavigationBar(
          shadowColor: Theme.of(context).shadowColor,
          onDestinationSelected: (int index) {
            setState(() {
              _currentPageIndex = index;
            });
          },
          labelBehavior: NavigationDestinationLabelBehavior.onlyShowSelected,
          selectedIndex: _currentPageIndex,
          destinations: const [
            NavigationDestination(
              selectedIcon: Icon(Icons.two_wheeler),
              icon: Icon(Icons.two_wheeler),
              label: 'Rota atual',
            ),
            NavigationDestination(
              selectedIcon: Icon(Icons.route),
              icon: Icon(Icons.route),
              label: 'Rotas',
            ),
            NavigationDestination(
              selectedIcon: Icon(Icons.person),
              icon: Icon(Icons.person),
              label: 'Perfil',
            ),
          ],
        ),
      ),
    );
  }
}
