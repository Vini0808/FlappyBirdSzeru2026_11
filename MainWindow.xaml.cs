using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Drawing;
using System.Windows.Threading;

namespace FlappyBirdSzeru2026_11
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        FlappBirdManager manager = new FlappBirdManager(0);
        Moving moving = new Moving();

        //claude
        // CompositionTarget.Rendering fires once per monitor refresh (60 Hz, 144 Hz, ...),
        // so the game is updated at a fixed 60 steps per second instead, independent of the screen.
        const double StepSeconds = 1.0 / 60;
        const int MaxStepsPerFrame = 5;
        readonly System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
        double lastTime;
        double accumulator;

        public MainWindow()
        {
            InitializeComponent();
            CompositionTarget.Rendering += GameLoop;
        }

        //claude
        private void GameLoop(object? sender, EventArgs e)
        {
            double now = stopwatch.Elapsed.TotalSeconds;
            accumulator += now - lastTime;
            lastTime = now;

            int steps = 0;
            while (accumulator >= StepSeconds && steps < MaxStepsPerFrame && !manager.IsGameOver)
            {
                Update();
                accumulator -= StepSeconds;
                steps++;
            }

            // After a long pause (e.g. a MessageBox) don't try to catch up all the missed time.
            if (steps == MaxStepsPerFrame)
            {
                accumulator = 0;
            }
        }

        private void Update()
        {
            moving.PipeMoving(GameCanvas, PipeTop, PipeBottom);
            moving.BirdMovingY(GameCanvas, Bird);
            moving.BirdMovingX(GameCanvas, Bird);
            manager.IsColliding(Bird, PipeTop, PipeBottom);
            if (manager.IsGameOver)
            {
                EndGame();
                return;
            }
            TextBox_TextChanged();
            manager.Raining(GameCanvas, Counter, moving);
            manager.Fog(GameCanvas, Counter , moving);
        }

        private void EndGame()
        {
            // Stop the loop first, so the game doesn't keep updating behind the message.
            CompositionTarget.Rendering -= GameLoop;
            MessageBox.Show(this, "Game Over!");
            Application.Current.Shutdown();
        }

        private void TextBox_TextChanged()
        {
            Counter.Text = manager.PointCounter.ToString();
        }
    }
}