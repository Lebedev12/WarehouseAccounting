using Avalonia.Controls;
using System;

namespace WarehouseAccounting
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var productnametextbox = productNameTextBox.Text;
            var productpricetextbox = Convert.ToDouble(productPriceTextBox.Text);
            var productquantitytextbox = Convert.ToInt32(productQuantityTextBox.Text);
            var totalcostradiobutton = totalCostRadioButton.IsChecked;
            var criticalstockradiobutton = criticalStockRadioButton.IsChecked;
            var discountcheckbox = discountCheckBox.IsChecked;

            if (string.IsNullOrWhiteSpace(productnametextbox) || string.IsNullOrWhiteSpace(productPriceTextBox.Text) || string.IsNullOrWhiteSpace(productQuantityTextBox.Text))
            {
                resultTextBlock.Text = "Заполните все поля.";
                return;
            }
            if (productpricetextbox > 0 && productquantitytextbox >= 0)
            {
                // Perform calculation logic here
            }
        }
    }
}