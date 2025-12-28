using System.Windows;
using System.Windows.Input;

namespace RaidCalloutPrompter.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var settingsWin = new SettingsWindow();
            settingsWin.DataContext = this.DataContext;
            settingsWin.Owner = this;
            settingsWin.ShowDialog();
        }
    }
}