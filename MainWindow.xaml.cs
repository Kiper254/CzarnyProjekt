using System;
using System.Windows;

namespace TempConverter
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnNaF_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTemperatura.Text))
            {
                lblWynik.Content = "❌ Podaj temperaturę!";
                return;
            }

            if (double.TryParse(txtTemperatura.Text, out double celsius))
            {
                double fahrenheit = celsius * 9 / 5 + 32;
                lblWynik.Content = $"{celsius} °C = {fahrenheit:F2} °F";
            }
            else
            {
                lblWynik.Content = "Błędna wartość!";
            }
        }

        private void btnNaC_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTemperatura.Text))
            {
                lblWynik.Content = "❌ Podaj temperaturę!";
                return;
            }

            if (double.TryParse(txtTemperatura.Text, out double fahrenheit))
            {
                double celsius = (fahrenheit - 32) * 5 / 9;
                lblWynik.Content = $"{fahrenheit} °F = {celsius:F2} °C";
            }
            else
            {
                lblWynik.Content = "Błędna wartość!";
            }
        }
    }
}
