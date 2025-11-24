// import 'package:background_location/background_location.dart';
// import 'package:flutter/material.dart';

// class _MyAppState extends State<MyApp> {
//   String latitude = 'waiting...';
//   String longitude = 'waiting...';
//   String altitude = 'waiting...';
//   String accuracy = 'waiting...';
//   String bearing = 'waiting...';
//   String speed = 'waiting...';
//   String time = 'waiting...';
//   LocationModel locationModel =
//       LocationModel(longitude: 0, latidude: 0, cpf: '074.812.293-17');

//   @override
//   void initState() {
//     super.initState();
//   }
// MaterialApp(
//       home: Scaffold(
//         appBar: AppBar(
//           title: const Text('Background Location Service'),
//         ),
//         body: Center(
//           child: ListView(
//             children: <Widget>[
//               locationData('Latitude: ' + latitude),
//               locationData('Longitude: ' + longitude),
//               locationData('Altitude: ' + altitude),
//               locationData('Accuracy: ' + accuracy),
//               locationData('Bearing: ' + bearing),
//               locationData('Speed: ' + speed),
//               locationData('Time: ' + time),
//               ElevatedButton(
//                   onPressed: () async {
//                     await BackgroundLocation.setAndroidNotification(
//                       title: 'Background service is running',
//                       message: 'Background location in progress',
//                       icon: '@mipmap/ic_launcher',
//                     );
//                     //await BackgroundLocation.setAndroidConfiguration(1000);
//                     await BackgroundLocation.startLocationService(
//                         distanceFilter: 100);
//                     BackgroundLocation.getLocationUpdates((location) {
//                       locationModel.latidude = location.latitude;
//                       locationModel.longitude = location.longitude;
//                       Map<String, dynamic> body =
//                           locationModel.FromJson(locationModel);
//                       String url = 'https://10.0.2.2:7181/api/Location/';
//                       String token =
//                           'bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpZCI6IjEiLCJ1c2VyIjoibHVhbmRlcnNvbm4iLCJ0eXBlIjoiMCIsInN0YXR1cyI6IjEiLCJuYmYiOjE3MDA4ODQwMDEsImV4cCI6MTcwMDg4NzYwMSwiaWF0IjoxNzAwODg0MDAxfQ.ZbzqIOR2O8wiaY5yXj1fRrygjCBfL9oVamvw8yowDNs';
//                       String argument = '1';

//                       Rest apiRest = Rest(baseUrl: url,token:token);
//                       apiRest.Put(body, argument,);

//                       setState(() {
//                         latitude = location.latitude.toString();
//                         longitude = location.longitude.toString();
//                         accuracy = location.accuracy.toString();
//                         altitude = location.altitude.toString();
//                         bearing = location.bearing.toString();
//                         speed = location.speed.toString();
//                         time = DateTime.fromMillisecondsSinceEpoch(
//                                 location.time!.toInt())
//                             .toString();
//                       });
//                       print('''\n
//                         Latitude:  $latitude
//                         Longitude: $longitude
//                         Altitude: $altitude
//                         Accuracy: $accuracy
//                         Bearing:  $bearing
//                         Speed: $speed
//                         Time: $time
//                       ''');
//                     });
//                   },
//                   child: Text('Start Location Service')),
//               ElevatedButton(
//                   onPressed: () {
//                     BackgroundLocation.stopLocationService();
//                   },
//                   child: Text('Stop Location Service')),
//               ElevatedButton(
//                   onPressed: () {
//                     getCurrentLocation();
//                   },
//                   child: Text('Get Current Location')),
//             ],
//           ),
//         ),
//       ),
//     );
//   Widget locationData(String data) {
//     return Text(
//       data,
//       style: TextStyle(
//         fontWeight: FontWeight.bold,
//         fontSize: 18,
//       ),
//       textAlign: TextAlign.center,
//     );
//   }

//   void getCurrentLocation() {
//     BackgroundLocation().getCurrentLocation().then((location) {
//       print('This is current Location ' + location.toMap().toString());
//     });
//   }

//   @override
//   void dispose() {
//     BackgroundLocation.stopLocationService();
//     super.dispose();
//   }}
