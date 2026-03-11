using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Controls;
using System.Windows;
using System;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace курсач_попытка_1
{
    public partial class AdminPage1 : Page
    {
        public AdminPage1()
        {
            InitializeComponent();
            LoadClients();
            LoadSalesmen();
            LoadBooks();
            SetCurrentSalesman(); // Установка текущего продавца
            SetCurrentUserText();
            Sales = new ObservableCollection<SaleEntry>();
            SalesDataGrid.ItemsSource = Sales;
        }

        public ObservableCollection<SaleEntry> Sales { get; set; }
        private List<Skladik> allBooks; // Полный список книг

        private void LoadClients()
        {
            using (var context = new AppContext())
            {
                var clients = context.Clients.ToList();
                ClientComboBox.ItemsSource = clients;
                ClientComboBox.DisplayMemberPath = "ClientName";
                ClientComboBox.SelectedValuePath = "idClient";
            }
        }


        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();
            if (allBooks != null) // Проверяем, что список allBooks инициализирован
            {
                var filteredBooks = allBooks.Where(book => book.название.ToLower().Contains(searchText)).ToList();
                BooksComboBox.ItemsSource = filteredBooks;
            }
        }



        private void LoadSalesmen()
        {
            using (var context = new AppContext())
            {
                var salesmen = context.Users.ToList();
                SalesmenComboBox.ItemsSource = salesmen;
                SalesmenComboBox.DisplayMemberPath = "имя";
                SalesmenComboBox.SelectedValuePath = "id";
            }
        }

        private User GetCurrentUser()
        {
            return User.CurrentUser;
        }

        private void SetCurrentSalesman()
        {
            User currentUser = GetCurrentUser();
            if (currentUser != null)
            {
                if (currentUser.должность == "Продавец")
                {

                    SalesmenComboBox.IsEnabled = false; // Запрещаем изменение продавца
                                                        //SalesmenComboBox.SelectedItem = currentUser;


                    SalesmenComboBox.SelectedValue = currentUser.id; // Устанавливаем текущего пользователя по его уникальному идентификатору SalesmenComboBox.IsEnabled = false;
                }
                else if (currentUser.должность == "Администратор")
                {
                    SalesmenComboBox.IsEnabled = true; // Разрешаем изменение продавца
                }
            }
        }

        private void SetCurrentUserText()
        {
            User currentUser = GetCurrentUser();
            if (currentUser != null)
            {
                CurrentUserTextBlock.Text = currentUser.имя;
            }

        }

        private void LoadBooks()
        {
            using (var context = new AppContext())
            {
                allBooks = context.Skladiks.ToList(); // Загружаем все книги в список
                BooksComboBox.ItemsSource = allBooks;
                BooksComboBox.DisplayMemberPath = "название";
                BooksComboBox.SelectedValuePath = "id";
            }
        }



        private void ClientComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientComboBox.SelectedValue is int clientId)
            {
                using (var context = new AppContext())
                {
                    var client = context.Clients.Find(clientId);
                    Discount.Text = "Скидка: 0%";
                   
                }
                ClientComboBox.IsEnabled = false; // Запрещаем перевыбор покупателя
            }
        }

        private void SumBeforeDisc_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateSumAfterDiscount();
        }

        private void ManualDiscount_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateSumAfterDiscount();
        }

       /* private void ShowSelectedButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateSumAfterDiscount();
        }*/

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UpdateSumAfterDiscount();
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateSumAfterDiscount();
        }

        private void UpdateSumAfterDiscount()
        {
            if (ClientComboBox.SelectedValue is int clientId && double.TryParse(SumBeforeDisc.Text, out double sumBefore))
            {
                double totalDiscount = 0;

                foreach (var child in OptionsPanel.Children)
                {
                    if (child is CheckBox checkBox && checkBox.IsChecked == true)
                    {
                        if (checkBox.Content.ToString() == "Скидка для учреждений") totalDiscount += 5;
                        if (checkBox.Content.ToString() == "Акционный товар") totalDiscount += 10;
                        if (checkBox.Content.ToString() == "Скидка по случаю Дня Рождения") totalDiscount += 15;
                        if (checkBox.Content.ToString() == "Скидка школьнику/студенту/учителю/преподавателю") totalDiscount += 20;
                    }
                }

                if (double.TryParse(ManualDiscount.Text, out double manualDiscount))
                {
                    totalDiscount += manualDiscount;
                }

                // Учитываем скидку из базы данных склада
                if (BooksComboBox.SelectedItem is Skladik selectedBook)
                {
                    totalDiscount += selectedBook.действующие_скидки_на_продукт;
                }

                if (totalDiscount > 100)
                {
                    totalDiscount = 100; // Ограничиваем общую скидку до 100%
                }

                double discountAmount = sumBefore * totalDiscount / 100;
                double sumAfter = sumBefore - discountAmount;
                SumAfterDisc.Text = sumAfter.ToString();
                Discount.Text = $"Скидка: {totalDiscount}%";
            }
        }


        private void AddSaleButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null || SalesmenComboBox.SelectedItem == null || string.IsNullOrWhiteSpace(SumBeforeDisc.Text) || BooksComboBox.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните все поля: выберите покупателя, продавца, введите сумму и выберите книгу.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (ClientComboBox.SelectedItem is Client client && SalesmenComboBox.SelectedItem is User salesman && double.TryParse(SumBeforeDisc.Text, out double sumBefore) && double.TryParse(SumAfterDisc.Text, out double sumAfter))
            {
                double discount = 0;
                if (double.TryParse(Discount.Text.Replace("Скидка: ", "").Replace("%", ""), out double parsedDiscount))
                {
                    discount = parsedDiscount;
                }

                string selectedBookName = (BooksComboBox.SelectedItem as Skladik).название;

                Sales.Add(new SaleEntry
                {
                    ClientName = client.ClientName,
                    SalesmanName = salesman.имя,
                    SumBefore = sumBefore,
                    SumAfter = sumAfter,
                    Books = selectedBookName,
                    Discount = discount
                });

                // Очищаем поля ввода после добавления записи
                SumBeforeDisc.Clear();
                SumAfterDisc.Clear();
                BooksComboBox.SelectedIndex = -1;
                ManualDiscount.Clear();
                Discount.Text = "Скидка: 0%"; // Сбрасываем значение поля Discount
            }
        }



        private void CalculateTotalButton_Click(object sender, RoutedEventArgs e)
        {
            double totalSumAfter = Sales.Sum(s => s.SumAfter);
            if (ClientComboBox.SelectedItem is Client client && ApplyPersonalDiscount.IsChecked == true)
            {
                double maxDiscount = totalSumAfter * 0.30;
                double discountByPoints = Math.Min(client.Points, maxDiscount);
                totalSumAfter -= discountByPoints;
            }
        
        TotalSumAfterDiscounts.Text = totalSumAfter.ToString("F2"); // Форматируем с двумя знаками после запятой
        }


        private void ProcessSaleButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null || SalesmenComboBox.SelectedItem == null || Sales.Count == 0)
            {
                MessageBox.Show("Пожалуйста, убедитесь, что выбраны покупатель, продавец и добавлены товары для продажи.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (ClientComboBox.SelectedItem is Client client && SalesmenComboBox.SelectedItem is User salesman && double.TryParse(TotalSumAfterDiscounts.Text, out double totalSumAfter))
            {
                using (var context = new AppContext())
                {
                    double totalSumBefore = Sales.Sum(s => s.SumBefore);
                    string allBooks = string.Join(", ", Sales.Select(s => s.Books));

                    // double pointsUsed = 0;
                    /* if (ApplyPersonalDiscount.IsChecked == false)
                     {
                         client.Points += totalSumBefore / 100;
                     }*/
                     if (ApplyPersonalDiscount.IsChecked == true)
                    {
                        double maxDiscount = totalSumAfter * 0.30; 
                        double discountByPoints = Math.Min(client.Points, maxDiscount); 
                        totalSumAfter -= discountByPoints; 
                        client.Points -= discountByPoints; // Вычитаем использованные баллы из баллов клиента
                        } else 
                    { 
                        client.Points += totalSumBefore / 100; 
                    }


                        // Обновляем список книг клиента, добавляя книги, даже если они куплены повторно
                        var clientBooks = client.Books.Split(new[] { ", " }, StringSplitOptions.None).ToList();
                    var saleBooks = allBooks.Split(new[] { ", " }, StringSplitOptions.None);

                    foreach (var book in saleBooks)
                    {
                        clientBooks.Add(book);
                    }

                    client.Books = string.Join(", ", clientBooks);

                    var sale = new Sale
                    {
                        idSalesman = salesman.id,
                        idClient = client.idClient,
                        Sum = totalSumBefore,
                        ResSum = totalSumAfter,
                        SaleDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"),
                        Books = allBooks,
                        InteractionType = "Продажа"
                    };

                    context.Sales.Add(sale);

                    // Обновление данных на складе
                    foreach (var saleEntry in Sales)
                    {
                        var book = context.Skladiks.FirstOrDefault(b => b.название == saleEntry.Books);
                        if (book != null)
                        {
                            book.количество -= 1; // Уменьшаем количество книги на складе
                            context.Entry(book).State = EntityState.Modified;
                        }
                    }

                    context.Entry(client).State = EntityState.Modified; // Помечаем объект клиента как измененный
                    context.SaveChanges();

                    // Генерация текста чека
                    string receiptText = $"Чек\n\nДата: {sale.SaleDate}\nПокупатель: {client.ClientName}\nПродавец: {salesman.имя}\nТовары: {allBooks}\nОбщая стоимость: {totalSumBefore:F2} руб.\nИтоговая стоимость: {totalSumAfter:F2} руб.\n";

                    // Открываем окно с чеком
                    var receiptWindow = new ReceiptWindow(receiptText);
                    receiptWindow.ShowDialog();

                    // Очищаем таблицу и разрешаем перевыбор покупателя после обработки данных
                    Sales.Clear();
                    ClientComboBox.IsEnabled = true;
                    SalesmenComboBox.SelectedIndex = -1;
                    TotalSumAfterDiscounts.Clear();
                    MessageBox.Show("Все продажи обработаны и сохранены в базе данных.");
                }
            }
        }

        private double CalculateNewDiscount(double sumSpent) 
        { 
            if (sumSpent > 10000) 
            { 
                return 10; 
            } else if (sumSpent > 5000) 
            { 
                return 5;
            } 
            return 1; 
        }

        private void BooksComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BooksComboBox.SelectedItem is Skladik selectedBook)
            {
                SumBeforeDisc.Text = selectedBook.стоимость.ToString();

                // Применяем скидку из базы данных склада
                double basePrice = selectedBook.стоимость;
                double discount = selectedBook.действующие_скидки_на_продукт;

                // Учитываем скидку в поле Discount
                double currentDiscount = 0;
                if (double.TryParse(Discount.Text.Replace("Скидка: ", "").Replace("%", ""), out double parsedDiscount))
                {
                    currentDiscount = parsedDiscount;
                }
                double totalDiscount = discount; // Устанавливаем скидку только из базы данных склада

                SumAfterDisc.Text = (basePrice - (basePrice * discount / 100)).ToString();
                Discount.Text = $"Скидка: {totalDiscount}%";
            }
        }

    }
    public class SaleEntry
    {
        public string ClientName { get; set; }
        public string SalesmanName { get; set; }
        public double SumBefore { get; set; }
        public double SumAfter { get; set; }
        public string Books { get; set; }
        public double Discount { get; set; } // Добавляем поле Discount
    }

}