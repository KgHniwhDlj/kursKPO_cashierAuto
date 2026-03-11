using System;
using System.Collections.Generic;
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

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace курсач_попытка_1
{
    public partial class AdminPageSkladik : Page
    {
        AppContext db;
        public ObservableCollection<Skladik> Skladiks { get; set; } = new ObservableCollection<Skladik>(); // Публичное свойство
        private List<Skladik> allSkladiks; // Полный список продуктов

        public AdminPageSkladik()
        {
            InitializeComponent();
            DataContext = this;
            db = new AppContext(); // Устанавливаем контекст данных для привязки
            LoadSkladiks(); // Загружаем учет продуктов при инициализации
        }

        private void LoadSkladiks()
        {
            using (var context = new AppContext())
            {
                allSkladiks = context.Skladiks.ToList(); // Загружаем все продукты в список
                UpdateSkladiksDataGrid(allSkladiks); // Обновляем DataGrid
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();
            if (allSkladiks != null)
            {
                var filteredSkladiks = allSkladiks.Where(skladik =>
                    skladik.id.ToString().Contains(searchText) ||
                    skladik.название.ToLower().Contains(searchText) ||
                    skladik.тип_продукта.ToLower().Contains(searchText) ||
                    skladik.жанр.ToLower().Contains(searchText) ||
                    skladik.количество.ToString().Contains(searchText) ||
                    skladik.стоимость.ToString().Contains(searchText) ||
                    skladik.действующие_скидки_на_продукт.ToString().Contains(searchText)).ToList();
                UpdateSkladiksDataGrid(filteredSkladiks);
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
            if (SortComboBox.SelectedItem != null && allSkladiks != null)
            {
                string sortProperty = (SortComboBox.SelectedItem as ComboBoxItem).Content.ToString();
                bool descending = DescendingCheckBox.IsChecked == true;
                var sortedSkladiks = descending
                    ? allSkladiks.OrderByDescending(skladik => GetPropertyValue(skladik, sortProperty)).ToList()
                    : allSkladiks.OrderBy(skladik => GetPropertyValue(skladik, sortProperty)).ToList();
                UpdateSkladiksDataGrid(sortedSkladiks);
            }
        }

        private object GetPropertyValue(Skladik skladik, string propertyName)
        {
            switch (propertyName)
            {
                case "ID":
                    return skladik.id;
                case "Название":
                    return skladik.название;
                case "Тип продукта":
                    return skladik.тип_продукта;
                case "Жанр":
                    return skladik.жанр;
                case "Количество":
                    return skladik.количество;
                case "Стоимость":
                    return skladik.стоимость;
                case "Скидки":
                    return skladik.действующие_скидки_на_продукт;
                default:
                    return null;
            }
        }

        private void UpdateSkladiksDataGrid(IEnumerable<Skladik> skladiks)
        {
            Skladiks.Clear();
            foreach (var skladik in skladiks)
            {
                Skladiks.Add(skladik);
            }
        }


        

        private void EditProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (User.CurrentUser.должность != "Продавец")
            {
                ProductEdit productEdit = new ProductEdit();
                productEdit.Show();
            }
            else
            {
                MessageBox.Show("Редактирование доступно только администратору.");
            }
        }

       
    }
}

