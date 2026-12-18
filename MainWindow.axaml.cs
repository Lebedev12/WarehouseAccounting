using Avalonia.Controls;
using System.ComponentModel;


namespace WarehouseAccounting
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private string result = "";

        public string Result
        {
            get => result;
            set
            {
                result = value;
                OnPropertyChanged(nameof(Result));
            }
        }

        private string productName = "";
        private string productPrice = "";
        private string productQuantity = "";

        private bool totalCostSelected;
        private bool criticalStockSelected;
        private bool discountSelected;

        public string ProductName
        {
            get => productName;
            set
            {
                productName = value;
                OnPropertyChanged(nameof(ProductName));
                Calculate();
            }
        }

        public string ProductPrice
        {
            get => productPrice;
            set
            {
                productPrice = value;
                OnPropertyChanged(nameof(ProductPrice));
                Calculate();
            }
        }

        public string ProductQuantity
        {
            get => productQuantity;
            set
            {
                productQuantity = value;
                OnPropertyChanged(nameof(ProductQuantity));
                Calculate();
            }
        }

        public bool TotalCostSelected
        {
            get => totalCostSelected;
            set
            {
                totalCostSelected = value;
                OnPropertyChanged(nameof(TotalCostSelected));

                if (value)
                {
                    CriticalStockSelected = false;
                }

                Calculate();
            }
        }

        public bool CriticalStockSelected
        {
            get => criticalStockSelected;
            set
            {
                criticalStockSelected = value;
                OnPropertyChanged(nameof(CriticalStockSelected));

                if (value)
                {
                    TotalCostSelected = false;
                }

                Calculate();
            }
        }

        public bool DiscountSelected
        {
            get => discountSelected;
            set
            {
                discountSelected = value;
                OnPropertyChanged(nameof(DiscountSelected));
                Calculate();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(propertyName));
        }

        private void Calculate()
        {
            if (string.IsNullOrWhiteSpace(ProductName) ||
                string.IsNullOrWhiteSpace(ProductPrice) ||
                string.IsNullOrWhiteSpace(ProductQuantity))
            {
                Result = "Заполните все поля.";
                return;
            }

            if (!decimal.TryParse(ProductPrice, out decimal productPrice) ||
                !int.TryParse(ProductQuantity, out int productQuantity))
            {
                Result = "Введите корректные данные для цены и количества.";
                return;
            }

            var totalcost = TotalCostSelected;
            var criticalstock = CriticalStockSelected;
            var discount = DiscountSelected;

            if (totalcost == false && criticalstock == false)
            {
                Result = "Выберите тип операции.";
                return;
            }

            if (productPrice <= 0 || productQuantity < 0)
            {
                Result = "Введите положительные значения для цены и количества.";
                return;
            }

            if (productPrice > 0 && productQuantity >= 0 && totalcost == true)
            {
                var sum = productPrice * productQuantity;
                Result = $"{sum} руб.";
            }

            if (productPrice > 0 && productQuantity >= 0 && totalcost == true && discount == true)
            {
                var sum = (productPrice * productQuantity) / 100 * 90;
                Result = $"{sum} руб.";
            }

            if (productPrice > 0 && productQuantity >= 0 && criticalstock == true)
            {
                if (productQuantity < 5)
                {
                    Result = "Критический уровень запасов!";
                }
                else
                {
                    Result = "Запасы в норме.";
                }
            }
        }

        private void ToolPanelVisible_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            toolPanel.IsVisible = !toolPanel.IsVisible;
        }

    }
}


