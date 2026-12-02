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
        public MainWindow()
        {
            InitializeComponent();
            CompositionTarget.Rendering += GameLoop;
        }

        private void GameLoop(object sender, EventArgs e)
        {
            
            moving.PipeMoving(GameCanvas, PipeTop, PipeBottom);
            moving.BirdMovingY(GameCanvas, Bird);
            moving.BirdMovingX(GameCanvas, Bird);
            manager.IsColliding(Bird, PipeTop, PipeBottom);
            TextBox_TextChanged();
            manager.Raining(GameCanvas, Counter, moving);
            manager.Fog(GameCanvas, Counter , moving);
        }

        private void TextBox_TextChanged()
        {
            Counter.Text = manager.PointCounter.ToString();
        }
    }
}