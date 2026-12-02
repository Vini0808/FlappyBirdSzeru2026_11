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
        private double pipeSpeed = 4;
        double gravity = 3;
        private Random rnd = new Random();

        public double PipeSpeed { get => pipeSpeed; set => pipeSpeed = value; }
        public double Gravity { get => gravity; set => gravity = value; }

        internal void PipeMoving(Canvas canvas, Rectangle pipeTop, Rectangle pipeBottom)
        {
            double x = Canvas.GetLeft(pipeTop) - PipeSpeed;

            if (x + pipeTop.Width < 0)
            {
                x = canvas.ActualWidth;
                double gapY = rnd.Next(50, 250);
                pipeTop.Height = gapY;
                Canvas.SetTop(pipeBottom, gapY + 150);
                pipeBottom.Height = canvas.ActualHeight - (gapY + 100);
            }

            Canvas.SetLeft(pipeTop, x);
            Canvas.SetLeft(pipeBottom, x);
        }
        internal void BirdMovingY(Canvas canvas, Rectangle bird)
        {
            double y = Canvas.GetTop(bird) + gravity;
            if (y < 0)
            {
                y = 0;
            }
            else if (y + bird.Height > canvas.ActualHeight)
            {
                y = canvas.ActualHeight - bird.Height;
            }

            if (Keyboard.IsKeyDown(Key.Space) || Keyboard.IsKeyDown(Key.Up) || Keyboard.IsKeyDown(Key.W) || Keyboard.IsKeyDown(Key.Enter))
            {
                y -= 10;
            } else if (Keyboard.IsKeyDown(Key.Down) || Keyboard.IsKeyDown(Key.S))
            {
                y += 5;
            }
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
            Canvas.SetLeft(bird, x);
        }
    }
}
