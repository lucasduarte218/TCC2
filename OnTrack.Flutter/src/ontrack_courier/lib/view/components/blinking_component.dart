import 'package:flutter/cupertino.dart';

class BlinkingComponent extends StatefulWidget {
  final Widget child;
  final Duration? duration;
  final Curve? curve;
  final double? upperBound;
  final double? lowerBound;

  const BlinkingComponent(
      {super.key,
      required this.child,
      this.duration,
      this.curve,
      this.upperBound,
      this.lowerBound});

  @override
  _BlinkingComponentState createState() => _BlinkingComponentState();
}

class _BlinkingComponentState extends State<BlinkingComponent>
    with SingleTickerProviderStateMixin {
  AnimationController? _controller;
  Animation<double>? _animation;

  @override
  void initState() {
    super.initState();
    _controller = AnimationController(
      duration: widget.duration ?? const Duration(milliseconds: 1000),
      vsync: this,
      value: 1.0,
      lowerBound: widget.lowerBound ?? 0.0,
      upperBound: widget.upperBound ?? 1.0,
    )..repeat(reverse: true);
    _animation = CurvedAnimation(
      parent: _controller!,
      curve: widget.curve ?? Curves.linear,
    );
  }

  @override
  void dispose() {
    _controller?.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return FadeTransition(
      opacity: _animation!,
      child: widget.child,
    );
  }
}
