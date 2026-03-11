using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace курсач_попытка_1
{
    public partial class AdminPage2 : Page
    {
        AppContext db;
        public ObservableCollection<Sale> Sales { get; set; } = new ObservableCollection<Sale>();
        private List<Sale> allSales; // Полный список продаж

        public AdminPage2()
        {
            InitializeComponent();
            DataContext = this;
            db = new AppContext(); // Устанавливаем контекст данных для привязки
            LoadSales(); // Загружаем учет продаж при инициализации

            /*if (User.CurrentUser.должность == "Продавец")
            {
                Button_Click.IsEnabled = false; // Отключаем редактирование для продавца
            }*/
        }

        private void LoadSales()
        {
            using (var context = new AppContext())
            {
                allSales = context.Sales.ToList(); // Загружаем все продажи в список
                UpdateSalesDataGrid(allSales); // Обновляем DataGrid
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();
            if (allSales != null)
            {
                var filteredSales = allSales.Where(sale =>
                    sale.idChek.ToString().Contains(searchText) ||
                    sale.idClient.ToString().Contains(searchText) ||
                    sale.idSalesman.ToString().Contains(searchText) ||
                    sale.Sum.ToString().Contains(searchText) ||
                    sale.ResSum.ToString().Contains(searchText) ||
                    (sale.SaleDate != null && sale.SaleDate.Contains(searchText)) ||
                    (sale.Books != null && sale.Books.ToLower().Contains(searchText)) ||
                    (sale.InteractionType != null && sale.InteractionType.ToLower().Contains(searchText))).ToList();
                UpdateSalesDataGrid(filteredSales);
            }
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplySorting();
        }

        private void DescendingCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            ApplySorting();
        }

        private void DescendingCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            ApplySorting();
        }

        private void ApplySorting()
        {
            if (SortComboBox.SelectedItem != null && allSales != null)
            {
                string sortProperty = (SortComboBox.SelectedItem as ComboBoxItem).Content.ToString();
                bool descending = DescendingCheckBox.IsChecked == true;
                var sortedSales = descending
                    ? allSales.OrderByDescending(sale => GetPropertyValue(sale, sortProperty)).ToList()
                    : allSales.OrderBy(sale => GetPropertyValue(sale, sortProperty)).ToList();
                UpdateSalesDataGrid(sortedSales);
            }
        }

        private object GetPropertyValue(Sale sale, string propertyName)
        {
            switch (propertyName)
            {
                case "ID сделки":
                    return sale.idChek;
                case "ID покупателя":
                    return sale.idClient;
                case "ID продавца":
                    return sale.idSalesman;
                case "Общая стоимость покупки":
                    return sale.Sum;
                case "Итоговая сумма":
                    return sale.ResSum;
                case "Дата продажи":
                    return sale.SaleDate;
                case "Книги":
                    return sale.Books;
                case "Тип взаимодействия":
                    return sale.InteractionType; // Новое свойство
                default:
                    return null;
            }
        }

        private void UpdateSalesDataGrid(IEnumerable<Sale> sales)
        {
            Sales.Clear();
            foreach (var sale in sales)
            {
                Sales.Add(sale);
            }
        }




        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (User.CurrentUser.должность != "Продавец")
            {
                ProdazhaEdit prodazhaEdit = new ProdazhaEdit();
                prodazhaEdit.Show();
            }
            else
            {
                MessageBox.Show("Редактирование доступно только администратору.");
            }
        }
        
    }
}




/*ProdazhaEdit prodazhaEdit = new ProdazhaEdit();
            prodazhaEdit.Show();*/