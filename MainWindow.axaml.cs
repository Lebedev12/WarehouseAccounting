using Avalonia.Controls;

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
            if (string.IsNullOrWhiteSpace(productNameTextBox.Text) || string.IsNullOrWhiteSpace(productPriceTextBox.Text) || string.IsNullOrWhiteSpace(productQuantityTextBox.Text))
            {
                resultTextBlock.Text = "Заполните все поля.";
                return;
            }
            var productnametextbox = productNameTextBox.Text;
            if (!decimal.TryParse(productPriceTextBox.Text, out decimal productPrice) || !int.TryParse(productQuantityTextBox.Text, out int productQuantity))
            {
                resultTextBlock.Text = "Введите корректные данные для цены и количества.";
                return;
            }

            var totalcost = totalCostRadioButton.IsChecked;
            var criticalstock = criticalStockRadioButton.IsChecked;
            var discount = discountCheckBox.IsChecked;

            if (productPrice <= 0 || productQuantity < 0)
            {
                resultTextBlock.Text = $"Введите положительные значения для цены и количества.";
                return;
            }
            if (productPrice > 0 && productQuantity >= 0 && totalcost == true)
            {
                var sum = productPrice * productQuantity;
                resultTextBlock.Text = $"{sum} руб.";
            }
            if (productPrice > 0 && productQuantity >= 0 && totalcost == true && discount == true)
            {
                var sum = (productPrice * productQuantity) / 100 * 90;
                resultTextBlock.Text = $"{sum} руб.";
            }
            if (productPrice > 0 && productQuantity >= 0 && criticalstock == true)
            {
                if (productQuantity < 5)
                {
                    resultTextBlock.Text = "Критический уровень запасов!";
                }
                else
                {
                    resultTextBlock.Text = "Запасы в норме.";
                }
            }
        }
        private void ToolPanel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender == totalCostButton)
            {
                totalCostRadioButton.IsChecked = true;
                criticalStockRadioButton.IsChecked = false;

            }
            if (sender == criticalStockButton)
            {
                criticalStockRadioButton.IsChecked = true;
                totalCostRadioButton.IsChecked = false;
            }
            if (sender == discountButton)
            {
                if (discountCheckBox.IsChecked == true)
                {
                    discountCheckBox.IsChecked = false;
                }
                else
                {
                    discountCheckBox.IsChecked = true;
                }

            }
        }
        private void ToolPanelVisible_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            toolPanel.IsVisible = !toolPanel.IsVisible;
        }

    }
}


