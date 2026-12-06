using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FlappyBirdSzeru2026_11
{
    internal class FlappBirdManager
    {
        int pointCounter = 0;
        readonly Moving moving;

        public FlappBirdManager(int pointCounter, Moving moving)
        {
            this.pointCounter = pointCounter;
            this.moving = moving;
        }

        public int PointCounter { get => pointCounter;}

        public bool IsGameOver { get; private set; }

        bool isRaining;
        bool isFoggy;

        internal void IsColliding(Rectangle bird, Rectangle pipeTop, Rectangle pipeBottom)
        {
            Rect birdRect = GetHitbox(bird, 7, 10);
            Rect pipeTopRect = GetHitbox(pipeTop, 5, 5);
            Rect pipeBottomRect = GetHitbox(pipeBottom, 5, 5);

            if (birdRect.IntersectsWith(pipeTopRect) || birdRect.IntersectsWith(pipeBottomRect))
            {
                // MainWindow stops the game loop and shows the message.
                IsGameOver = true;
            }
            else
            {
                pointCounter++;
            }
        }

        // Shrinks the rectangle evenly on every side, so the hitbox stays centered on the image.
        private static Rect GetHitbox(Rectangle shape, double shrinkX, double shrinkY)
        {
            return new Rect(
                Canvas.GetLeft(shape) + shrinkX / 2,
                Canvas.GetTop(shape) + shrinkY / 2,
                Math.Max(0, shape.Width - shrinkX),
                Math.Max(0, shape.Height - shrinkY));
        }

        internal void Raining(Canvas canvas, TextBox textbox)
        {
            if (pointCounter >= 600)
            {
                if (!isRaining)
                {
                    isRaining = true;
                    canvas.Background = LoadBackground("BackgroundRain.png");
                }
                moving.PipeSpeed *=  1.0005;
            }
        }

        internal void Fog(Canvas canvas, TextBox textbox)
        {
            if(pointCounter >= 1200)
            {
                if (!isFoggy)
                {
                    isFoggy = true;
                    canvas.Background = LoadBackground("BackgroundFog.png");
                    moving.Gravity = 4.5;
                }
                moving.PipeSpeed *= 1.0003;
            }
        }

        private static ImageBrush LoadBackground(string fileName)
        {
            var image = new BitmapImage(new Uri($"pack://application:,,,/Images/{fileName}", UriKind.Absolute));
            return new ImageBrush(image) { Stretch = Stretch.UniformToFill };
        }
    }
}
