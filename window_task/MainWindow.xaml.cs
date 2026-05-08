using System;
using System.Windows;
using System.Windows.Threading;

namespace window_task
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private double _elapsedSeconds = 0;
        private const double TotalDuration = 10.0; // 10 seconds

        public MainWindow()
        {
            InitializeComponent();
            SetupTimer();
        }

        private void SetupTimer()
        {
            _timer = new DispatcherTimer();
            // for timer to be  smoth
            _timer.Interval = TimeSpan.FromMilliseconds(50);
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _elapsedSeconds += 0.05; // we increase by the  interval 

            // calculate the progress 0-100
            double progress = (_elapsedSeconds / TotalDuration) * 100;
            MyProgressBar.Value = progress;

            // we stop when we reach the end 
            if (_elapsedSeconds >= TotalDuration)
            {
                _timer.Stop();
            }
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            _timer.Start();
        }

        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop(); // in DispatcherTimer Stop() pauses 
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            _elapsedSeconds = 0;
            MyProgressBar.Value = 0;

            /// clear the image
            MyImage.Source = null;
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}