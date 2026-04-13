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

namespace lab_6
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(heightTextBox.Text, out double h) || h <= 0)
            {
                MessageBox.Show("Введіть коректне значення висоти (h > 0)!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(radiusTextBox.Text, out double r) || r <= 0)
            {
                MessageBox.Show("Введіть коректне значення радіуса (r > 0)!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            double S = 2 * Math.PI * r * h;
            double V = Math.PI * r * r * h;

            sResultTextBlock.Text = $"S = {S:F4}";
            vResultTextBlock.Text = $"V = {V:F4}";
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            heightTextBox.Text = string.Empty;
            radiusTextBox.Text = string.Empty;
            sResultTextBlock.Text = "S = ";
            vResultTextBlock.Text = "V = ";
        }
    }
}