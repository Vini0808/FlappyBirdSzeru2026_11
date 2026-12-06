using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;

namespace FlappyBirdSzeru2026_11
{
    internal class Moving
    {
        // Above roughly pipe width + bird width per step, a pipe could jump over the bird
        // between two steps and the collision would be missed. 12 stays far below that.
        private const double MaxPipeSpeed = 12;
        private const double PipeGapSize = 150;

        private double pipeSpeed = 4;
        double gravity = 3;
        private Random rnd = new Random();

        public double PipeSpeed { get => pipeSpeed; set => pipeSpeed = Math.Min(value, MaxPipeSpeed); }
        public double Gravity { get => gravity; set => gravity = value; }

        internal void PipeMoving(Canvas canvas, Rectangle pipeTop, Rectangle pipeBottom)
        {
            double x = Canvas.GetLeft(pipeTop) - PipeSpeed;

            if (x + pipeTop.Width < 0)
            {
                x = canvas.ActualWidth;
                double gapY = rnd.Next(50, 250);
                pipeTop.Height = gapY;
                Canvas.SetTop(pipeBottom, gapY + PipeGapSize);
                pipeBottom.Height = Math.Max(0, canvas.ActualHeight - (gapY + PipeGapSize));
            }

            Canvas.SetLeft(pipeTop, x);
            Canvas.SetLeft(pipeBottom, x);
        }
        internal void BirdMovingY(Canvas canvas, Rectangle bird)
        {
            double y = Canvas.GetTop(bird) + gravity;

            if (Keyboard.IsKeyDown(Key.Space) || Keyboard.IsKeyDown(Key.Up) || Keyboard.IsKeyDown(Key.W) || Keyboard.IsKeyDown(Key.Enter))
            {
                y -= 10;
            } else if (Keyboard.IsKeyDown(Key.Down) || Keyboard.IsKeyDown(Key.S))
            {
                y += 5;
            }

            // Clamp after the input, so the bird can never end up outside the canvas.
            y = Math.Clamp(y, 0, Math.Max(0, canvas.ActualHeight - bird.Height));
            Canvas.SetTop(bird, y);
        }

        internal void BirdMovingX(Canvas canvas, Rectangle bird)
        {
            double x = Canvas.GetLeft(bird);

            if (Keyboard.IsKeyDown(Key.Left) || Keyboard.IsKeyDown(Key.A))
            {
                x -= 5;
            }
            else if (Keyboard.IsKeyDown(Key.Right) || Keyboard.IsKeyDown(Key.D))
            {
                x += 5;
            }

            // Without this the bird could fly off the left edge, where pipes never reach it.
            x = Math.Clamp(x, 0, Math.Max(0, canvas.ActualWidth - bird.Width));
            Canvas.SetLeft(bird, x);
        }
    }
}
