using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;



namespace курсач_попытка_1
{
    public partial class AdminPage4 : Page
    {
        AppContext db;
        public ObservableCollection<Client> Clients { get; set; } = new ObservableCollection<Client>(); // Сделать свойство публичным
        private List<Client> allClients; // Полный список клиентов

        public AdminPage4()
        {
            InitializeComponent();
            DataContext = this;
            db = new AppContext(); // Устанавливаем контекст данных для привязки
            LoadClients(); // Загружаем учет клиентов при инициализации
        }

        private void LoadClients()
        {
            using (var context = new AppContext())
            {
                allClients = context.Clients.ToList(); // Загружаем всех клиентов в список
                UpdateClientsDataGrid(allClients); // Обновляем DataGrid
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();
            if (allClients != null)
            {
                var filteredClients = allClients.Where(client =>
                    client.idClient.ToString().Contains(searchText) ||
                    client.ClientName.ToLower().Contains(searchText) ||
                    client.Points.ToString().Contains(searchText) ||
                    (client.Books != null && client.Books.ToLower().Contains(searchText))).ToList();
                UpdateClientsDataGrid(filteredClients);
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
            if (SortComboBox.SelectedItem != null && allClients != null)
            {
                string sortProperty = (SortComboBox.SelectedItem as ComboBoxItem).Content.ToString();
                bool descending = DescendingCheckBox.IsChecked == true;
                var sortedClients = descending
                    ? allClients.OrderByDescending(client => GetPropertyValue(client, sortProperty)).ToList()
                    : allClients.OrderBy(client => GetPropertyValue(client, sortProperty)).ToList();
                UpdateClientsDataGrid(sortedClients);
            }
        }

        private object GetPropertyValue(Client client, string propertyName)
        {
            switch (propertyName)
            {
                case "ID клиента":
                    return client.idClient;
                case "Имя клиента":
                    return client.ClientName;
                case "Баллы":
                    return client.Points;
                case "Книги":
                    return client.Books;
                default:
                    return null;
            }
        }

        private void UpdateClientsDataGrid(IEnumerable<Client> clients)
        {
            Clients.Clear();
            foreach (var client in clients)
            {
                Clients.Add(client);
            }
        }

        private void EditClientButton_Click(object sender, RoutedEventArgs e)
        {
            ClientEdit clientEdit = new ClientEdit();
            clientEdit.Show();
        }
    }
}

