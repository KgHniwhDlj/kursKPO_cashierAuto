using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;



namespace курсач_попытка_1
{
    public partial class AdminPage21 : Page
    {
        AppContext db;
        public ObservableCollection<Sale> Sales { get; set; } = new ObservableCollection<Sale>();
        private List<Sale> allSales; // Полный список продаж
        private List<Client> allClients; // Полный список клиентов

        public AdminPage21()
        {
            InitializeComponent();
            DataContext = this;
            db = new AppContext(); // Устанавливаем контекст данных для привязки
            LoadClients(); // Загружаем клиентов при инициализации
            LoadSales(); // Загружаем продажи при инициализации
        }

        private void LoadClients()
        {
            using (var context = new AppContext())
            {
                allClients = context.Clients.ToList();
                ClientComboBox.ItemsSource = allClients;
                ClientComboBox.DisplayMemberPath = "ClientName";
                ClientComboBox.SelectedValuePath = "idClient";
            }
        }

        private void LoadSales()
        {
            using (var context = new AppContext())
            {
                allSales = context.Sales.ToList(); // Загружаем все продажи в список
                UpdateSalesDataGrid(allSales); // Обновляем DataGrid
            }
        }

        private void ClientComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientComboBox.SelectedItem is Client selectedClient)
            {
                var filteredSales = allSales.Where(sale => sale.idClient == selectedClient.idClient).ToList();
                UpdateSalesDataGrid(filteredSales);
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

        private void ProcessReturnButton_Click(object sender, RoutedEventArgs e)
        {
            int saleId;
            if (!int.TryParse(ReturnSaleIdTextBox.Text, out saleId))
            {
                MessageBox.Show("Некорректный ID продажи.");
                return;
            }

            using (var context = new AppContext())
            {
                var sale = context.Sales.FirstOrDefault(s => s.idChek == saleId);
                if (sale != null && sale.InteractionType != "Продажа (возвращена)")
                {
                    // Удаляем книги из базы данных клиента
                    var client = context.Clients.FirstOrDefault(c => c.idClient == sale.idClient);
                    if (client != null)
                    {
                        var saleBooks = sale.Books.Split(new[] { ", " }, StringSplitOptions.None);
                        var clientBooks = client.Books.Split(new[] { ", " }, StringSplitOptions.None).ToList();

                        foreach (var book in saleBooks)
                        {
                            clientBooks.Remove(book);
                        }

                        client.Books = string.Join(", ", clientBooks);
                        context.Entry(client).State = EntityState.Modified;
                    }

                    // Добавляем запись о возврате
                    var returnSale = new Sale
                    {
                        idSalesman = sale.idSalesman,
                        idClient = sale.idClient,
                        Sum = sale.Sum,
                        ResSum = sale.ResSum,
                        SaleDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"),
                        Books = sale.Books,
                        InteractionType = "Возврат"
                    };
                    context.Sales.Add(returnSale);

                    // Обновляем оригинальную запись о продаже
                    sale.InteractionType = "Продажа (возвращена)";
                    context.Entry(sale).State = EntityState.Modified;
                    context.SaveChanges();

                    MessageBox.Show("Возврат успешно оформлен.");
                    LoadSales(); // Перезагружаем данные о продажах
                }
                else
                {
                    MessageBox.Show("Сделка с указанным ID не найдена или уже отмечена как возвращена.");
                }
            }
        }
    }
}


