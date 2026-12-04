using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;

namespace FlappyBirdSzeru2026_11
{
    internal class FlappBirdManager
    {
        int pointCounter = 0;

        public FlappBirdManager(int pointCounter)
        {
            this.pointCounter = pointCounter;
        }

        public int PointCounter { get => pointCounter;}

        

        internal void IsColliding(Rectangle bird, Rectangle pipeTop, Rectangle pipeBottom)
        {
            Rect birdRect = new Rect(Canvas.GetLeft(bird), Canvas.GetTop(bird), bird.Width - 7, bird.Height - 10);
            Rect pipeTopRect = new Rect(Canvas.GetLeft(pipeTop), Canvas.GetTop(pipeTop), pipeTop.Width - 5, pipeTop.Height - 5);
            Rect pipeBottomRect = new Rect(Canvas.GetLeft(pipeBottom), Canvas.GetTop(pipeBottom), pipeBottom.Width - 5, pipeBottom.Height - 5);

            if (birdRect.IntersectsWith(pipeTopRect) || birdRect.IntersectsWith(pipeBottomRect))
            {
                MessageBox.Show("Game Over!");
                Application.Current.Shutdown();
            }
            else
            {
                pointCounter++;
            }
        }

        internal void Raining(Canvas canvas, TextBox textbox, Moving moving)
        {
            if (pointCounter >= 600)
            {
                canvas.Background = System.Windows.Media.Brushes.DarkBlue;
                textbox.Background = System.Windows.Media.Brushes.DarkBlue;
                textbox.Foreground = System.Windows.Media.Brushes.White;
                moving.PipeSpeed *=  1.0005;
            }
        }

        internal void Fog(Canvas canvas, TextBox textbox ,Moving moving)
        {
            if(pointCounter >= 1200)
            {
                canvas.Background = System.Windows.Media.Brushes.Wheat;
                textbox.Background = System.Windows.Media.Brushes.Wheat;
                textbox.Foreground = System.Windows.Media.Brushes.Black;
                moving.Gravity = 4.5;
                moving.PipeSpeed *= 1.0003;
            }
        }
    }
}
