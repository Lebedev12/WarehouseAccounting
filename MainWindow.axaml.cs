
using Avalonia.Controls;
using System.IO;

namespace WarehouseAccounting
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            LoadSettings();
            ApplySettings();
        }

        // Результат расчёта
        public string Result { get; set; } = "";

        // Состояние выбранных операций
        private bool totalCostSelected;
        private bool criticalStockSelected;
        private bool discountSelected;


        public bool TotalCostSelected
        {
            get => totalCostSelected;
            set
            {
                if (totalCostSelected == value)
                    return;

                totalCostSelected = value;

                // Синхронизация меню и панели инструментов
                totalCostRadioButton.IsChecked = value;
                totalCostToolButton.IsChecked = value;

                if (value)
                {
                    CriticalStockSelected = false;
                    Calculate();
                }
            }
        }

        public bool CriticalStockSelected
        {
            get => criticalStockSelected;
            set
            {
                if (criticalStockSelected == value)
                    return;

                criticalStockSelected = value;

                // Синхронизация меню и панели инструментов
                criticalStockRadioButton.IsChecked = value;
                criticalStockToolButton.IsChecked = value;

                if (value)
                {
                    TotalCostSelected = false;
                    Calculate();
                }
            }
        }

        public bool DiscountSelected
        {
            get => discountSelected;
            set
            {
                if (discountSelected == value)
                    return;

                discountSelected = value;

                // Синхронизация меню и панели инструментов
                discountCheckBox.IsChecked = value;
                discountToolButton.IsChecked = value;

                if (totalCostSelected)
                {
                    Calculate();
                }
            }
        }


        // Выполнение расчёта
        private void Calculate()
        {
            string productName = productNameTextBox.Text ?? "";
            string priceText = productPriceTextBox.Text ?? "";
            string quantityText = productQuantityTextBox.Text ?? "";

            if (string.IsNullOrWhiteSpace(productName) ||
                string.IsNullOrWhiteSpace(priceText) ||
                string.IsNullOrWhiteSpace(quantityText))
            {
                resultTextBlock.Text = "Заполните все поля.";
                return;
            }

            if (!decimal.TryParse(priceText, out decimal productPrice) ||
                !int.TryParse(quantityText, out int productQuantity))
            {
                resultTextBlock.Text =
                    "Введите корректные данные для цены и количества.";
                return;
            }

            if (productPrice <= 0 || productQuantity < 0)
            {
                resultTextBlock.Text =
                    "Введите положительные значения для цены и количества.";
                return;
            }

            // Расчёт общей стоимости
            if (totalCostSelected)
            {
                decimal sum = productPrice * productQuantity;

                if (discountSelected)
                {
                    sum = sum * 0.9m;
                }

                resultTextBlock.Text = $"{sum} руб.";
                return;
            }

            // Проверка критического остатка
            if (criticalStockSelected)
            {
                if (productQuantity < 5)
                {
                    resultTextBlock.Text =
                        "Критический уровень запасов!";
                }
                else
                {
                    resultTextBlock.Text =
                        "Запасы в норме.";
                }
            }
        }

        private void ToolPanelVisible_Click(
            object? sender,
            Avalonia.Interactivity.RoutedEventArgs e)
        {
            toolPanel.IsVisible = !toolPanel.IsVisible;
        }

        // Настройки окна
        private string currentColor = "PowderBlue";
        private int currentWidth = 600;

        private async void Settings_Button_Click(
            object? sender,
            Avalonia.Interactivity.RoutedEventArgs e)
        {
            var dialogWindow = new DialogWindow(currentColor, currentWidth);

            await dialogWindow.ShowDialog(this);

            if (dialogWindow.IsApplied)
            {
                currentColor = dialogWindow.ColorValue;
                currentWidth = dialogWindow.WidthValue;

                ApplySettings();
                SaveSettings();
            }
        }

        private void ApplySettings()
        {
            Width = currentWidth;

            if (currentColor == "PowderBlue")
            {
                BackgroundColor.Background =
                    Avalonia.Media.Brushes.PowderBlue;

                MenuBackgroundColor.Background =
                    Avalonia.Media.Brushes.SkyBlue;
            }
            else if (currentColor == "White")
            {
                BackgroundColor.Background =
                    Avalonia.Media.Brushes.White;

                MenuBackgroundColor.Background =
                    Avalonia.Media.Brushes.LightGray;
            }
            else if (currentColor == "Beige")
            {
                BackgroundColor.Background =
                    Avalonia.Media.Brushes.Beige;

                MenuBackgroundColor.Background =
                    Avalonia.Media.Brushes.SandyBrown;
            }
        }

        private void SaveSettings()
        {
            using var writer = new StreamWriter("settings.txt", false);

            writer.WriteLine(currentColor);
            writer.WriteLine(currentWidth);
        }

        private void LoadSettings()
        {
            if (File.Exists("settings.txt"))
            {
                string[] lines = File.ReadAllLines("settings.txt");

                if (lines.Length >= 2)
                {
                    if (lines[0] == "PowderBlue" ||
                        lines[0] == "White" ||
                        lines[0] == "Beige")
                    {
                        currentColor = lines[0];
                    }

                    if (int.TryParse(lines[1], out int width))
                    {
                        if (width == 600 || width == 700 || width == 800)
                        {
                            currentWidth = width;
                        }
                    }
                }
            }
        }
    }
}
