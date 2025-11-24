import 'dart:async';

import 'package:flutter/material.dart';

enum InitialSide { front, back }

class FlippableContainer extends StatefulWidget {
  final double size;
  final Widget frontChild;
  final Widget backChild;
  final VoidCallback? onFlipped;
  final Color? splashColor;
  final Color? frontBackgroundColor;
  final Color? backBackgroundColor;
  final InitialSide initialSide;
  final double radius;

  const FlippableContainer(
      {Key? key,
      required this.size,
      required this.frontChild,
      required this.backChild,
      this.onFlipped,
      this.splashColor,
      this.frontBackgroundColor,
      this.backBackgroundColor,
      this.initialSide = InitialSide.front,
      this.radius = 0.0})
      : super(key: key);

  @override
  _FlippableContainerState createState() => _FlippableContainerState();
}

class _FlippableContainerState extends State<FlippableContainer>
    with SingleTickerProviderStateMixin {
  late AnimationController _controller;
  late Animation<double> _animation;
  Timer? _timer;
  bool isFront = true;

  @override
  void initState() {
    super.initState();
    isFront = widget.initialSide == InitialSide.front;
    _controller = AnimationController(
      duration: const Duration(milliseconds: 250),
      vsync: this,
    );
    _animation = Tween<double>(
      begin: 0,
      end: 1,
    ).animate(_controller)
      ..addListener(() {
        setState(() {});
      })
      ..addStatusListener((status) {
        if (status == AnimationStatus.completed ||
            status == AnimationStatus.dismissed) {
          widget.onFlipped?.call();
        }
      });
    _startFlipAnimation();

    _timer = Timer.periodic(const Duration(seconds: 7), (Timer t) {
      _startFlipAnimation();
    });
  }

  @override
  void dispose() {
    _controller.dispose();
    _timer?.cancel();
    super.dispose();
  }

  void _startFlipAnimation() {
    if (_controller.isCompleted) {
      _controller.reverse();
    } else {
      _controller.forward();
    }
    isFront = !isFront;
  }

  @override
  Widget build(BuildContext context) {
    return InkWell(
      onTap: _startFlipAnimation,
      borderRadius: BorderRadius.all(Radius.circular(widget.radius)),
      splashColor: widget.splashColor ?? Colors.transparent,
      child: AnimatedBuilder(
        animation: _animation,
        builder: (context, child) {
          // Verifica se a animação está na primeira ou segunda metade
          final bool isUnderHalfway = _animation.value < 0.5;
          final Matrix4 transform = Matrix4.identity()
            ..setEntry(3, 2, 0.001) // Adiciona perspectiva ao eixo Z
            ..rotateY(
                _animation.value * 3.1415926535897932); // Rotação no eixo Y
          if (!isUnderHalfway) {
            transform
                .rotateY(3.1415926535897932); // Corrige a inversão do verso
          }
          return Transform(
            alignment: Alignment.center,
            transform: transform,
            child: Container(
              decoration: BoxDecoration(
                borderRadius: BorderRadius.circular(widget.radius),
                color: isUnderHalfway
                    ? widget.frontBackgroundColor
                    : widget.backBackgroundColor,
              ),
              width: widget.size,
              height: widget.size,
              child: isUnderHalfway ? widget.frontChild : widget.backChild,
            ),
          );
        },
      ),
    );
  }
}
