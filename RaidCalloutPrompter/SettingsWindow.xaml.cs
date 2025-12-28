using System.Windows;
using RaidCalloutPrompter.ViewModels;
using WpfMedia = System.Windows.Media;

namespace RaidCalloutPrompter.Views
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ChangeColor_Click(object sender, RoutedEventArgs e)
        {
            using (var colorDialog = new System.Windows.Forms.ColorDialog())
            {
                colorDialog.AllowFullOpen = true;
                colorDialog.AnyColor = true;

                if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    if (this.DataContext is MainViewModel vm)
                    {
                        var winFormColor = colorDialog.Color;

                        var wpfColor = WpfMedia.Color.FromArgb(
                            winFormColor.A,
                            winFormColor.R,
                            winFormColor.G,
                            winFormColor.B);

                        vm.SetTextColor(wpfColor);
                    }
                }
            }
        }
    }
}