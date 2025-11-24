import 'package:flutter/material.dart';

class ErrorHandle {
  static void errorHandling(BuildContext context, String message) {
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        duration: const Duration(seconds: 7),
        behavior: SnackBarBehavior.floating,
        content: Row(
          children: [
            const Padding(
              padding: EdgeInsets.fromLTRB(0, 0, 8, 0),
              child: Icon(Icons.error, color: Colors.redAccent),
            ),
            Expanded(
              child: Text(
                message,
                softWrap: false,
                maxLines: 4,
                overflow: TextOverflow.ellipsis,
              ),
            ),
          ],
        ),
      ),
    );
  }
}
