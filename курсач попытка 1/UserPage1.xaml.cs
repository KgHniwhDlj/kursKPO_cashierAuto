using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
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
{ }
    /// <summary>
    /// Логика взаимодействия для UserPage1.xaml
    /// </summary>
    /*public partial class UserPage1 : Page
    {
        public UserPage1()
        {
            InitializeComponent();

            LoadClients();
            LoadSalesmen();
            LoadBooks();
            Sales = new ObservableCollection<SaleEntry>();
            SalesDataGrid.ItemsSource = Sales;
        }

        public ObservableCollection<SaleEntry> Sales { get; set; }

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

        private void LoadBooks()
        {
            using (var context = new AppContext())
            {
                var books = context.Skladiks.ToList();
                BooksComboBox.ItemsSource = books;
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
                    /* if (client != null)
                     {
                         if (ApplyPersonalDiscount.IsChecked == true)
                         {
                             Discount.Text = $"Скидка: {client.PersonalDiscount}%";
                         }
                         else
                         {
                             Discount.Text = "Скидка: 0%";
                         }
                     }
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
         }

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
            if (ClientComboBox.SelectedValue is int clientId && int.TryParse(SumBeforeDisc.Text, out int sumBefore))
            {
                int totalDiscount = 0;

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

                if (int.TryParse(ManualDiscount.Text, out int manualDiscount))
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

                int discountAmount = sumBefore * totalDiscount / 100;
                int sumAfter = sumBefore - discountAmount;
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

            if (ClientComboBox.SelectedItem is Client client && SalesmenComboBox.SelectedItem is User salesman && int.TryParse(SumBeforeDisc.Text, out int sumBefore) && int.TryParse(SumAfterDisc.Text, out int sumAfter))
            {
                int discount = 0;
                if (int.TryParse(Discount.Text.Replace("Скидка: ", "").Replace("%", ""), out int parsedDiscount))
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
            int totalSumAfter = Sales.Sum(s => s.SumAfter);
            if (ClientComboBox.SelectedItem is Client client && ApplyPersonalDiscount.IsChecked == true)
            {
                int maxDiscount = totalSumAfter * 30 / 100;
                int discountByPoints = Math.Min(client.Points, maxDiscount);
                totalSumAfter -= discountByPoints;
            }
            TotalSumAfterDiscounts.Text = totalSumAfter.ToString();
        }


        private void ProcessSaleButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null || SalesmenComboBox.SelectedItem == null || Sales.Count == 0)
            {
                MessageBox.Show("Пожалуйста, убедитесь, что выбраны покупатель, продавец и добавлены товары для продажи.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (ClientComboBox.SelectedItem is Client client && SalesmenComboBox.SelectedItem is User salesman && int.TryParse(TotalSumAfterDiscounts.Text, out int totalSumAfter))
            {
                using (var context = new AppContext())
                {
                    int totalSumBefore = Sales.Sum(s => s.SumBefore);
                    string allBooks = string.Join(", ", Sales.Select(s => s.Books));

                    int pointsUsed = 0;
                    if (ApplyPersonalDiscount.IsChecked == true)
                    {
                        int maxDiscount = totalSumAfter * 30 / 100;
                        pointsUsed = Math.Min(client.Points, maxDiscount);
                        totalSumAfter -= pointsUsed;
                        client.Points -= pointsUsed;
                    }
                    else
                    {
                        client.Points += totalSumBefore / 100;
                    }

                    var sale = new Sale
                    {
                        idSalesman = salesman.id,
                        idClient = client.idClient,
                        Sum = totalSumBefore,
                        Discount = pointsUsed,
                        ResSum = totalSumAfter,
                        SaleDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") // Сохраняем текущую дату в виде текста
                    };

                    context.Sales.Add(sale);

                    // Обновление списка книг клиента
                    if (!string.IsNullOrWhiteSpace(allBooks))
                    {
                        var bookList = client.Books.Split(new[] { ", " }, StringSplitOptions.None).ToList();
                        bookList.AddRange(allBooks.Split(new[] { ", " }, StringSplitOptions.None));
                        client.Books = string.Join(", ", bookList);
                    }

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

                    // Очищаем таблицу и разрешаем перевыбор покупателя после обработки данных
                    Sales.Clear();
                    ClientComboBox.IsEnabled = true;
                    SalesmenComboBox.SelectedIndex = -1;
                    TotalSumAfterDiscounts.Clear();
                    MessageBox.Show("Все продажи обработаны и сохранены в базе данных.");
                }
            }
        }





        private int CalculateNewDiscount(int sumSpent)
        {
            if (sumSpent > 10000)
            {
                return 10;
            }
            else if (sumSpent > 5000)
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
                int basePrice = selectedBook.стоимость;
                int discount = selectedBook.действующие_скидки_на_продукт;

                // Учитываем скидку в поле Discount
                int currentDiscount = 0;
                if (int.TryParse(Discount.Text.Replace("Скидка: ", "").Replace("%", ""), out int parsedDiscount))
                {
                    currentDiscount = parsedDiscount;
                }
                int totalDiscount = discount; // Устанавливаем скидку только из базы данных склада

                SumAfterDisc.Text = (basePrice - (basePrice * discount / 100)).ToString();
                Discount.Text = $"Скидка: {totalDiscount}%";
            }
        }







    }
    public class SaleEntry
    {
        public string ClientName { get; set; }
        public string SalesmanName { get; set; }
        public int SumBefore { get; set; }
        public int SumAfter { get; set; }
        public string Books { get; set; }
        public int Discount { get; set; } // Добавляем поле Discount
    }

}*/