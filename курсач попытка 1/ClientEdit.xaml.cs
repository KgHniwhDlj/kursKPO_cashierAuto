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
using System.Windows.Shapes;


using System.Data.Entity;

namespace курсач_попытка_1
{
    public partial class ClientEdit : Window
    {
        public ClientEdit()
        {
            InitializeComponent();

            if (User.CurrentUser.должность == "Продавец")
            {
                ClientTabControl.SelectionChanged += ClientTabControl_SelectionChanged; // Добавляем обработчик события для проверки роли
            }
        }

        private void ClientTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (User.CurrentUser.должность == "Продавец" && ClientTabControl.SelectedIndex != 0)
            {
                MessageBox.Show("Продавцу доступна только регистрация новых клиентов.");
                ClientTabControl.SelectedIndex = 0; // Возвращаем продавца на вкладку регистрации
            }
        }

        private void RegisterNewClientButton_Click(object sender, RoutedEventArgs e)
        {
            string clientName = NewClientNameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(clientName))
            {
                MessageBox.Show("Имя клиента не может быть пустым.");
                return;
            }

            using (var context = new AppContext())
            {
                var newClient = new Client
                {
                    ClientName = clientName,
                    Points = 0,
                    Books = " "
                };
                context.Clients.Add(newClient);
                context.SaveChanges();
                MessageBox.Show("Новый клиент успешно зарегистрирован.");
            }
        }

        private void ClientIdInputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            int clientId;
            if (int.TryParse(ClientIdInputTextBox.Text, out clientId))
            {
                using (var context = new AppContext())
                {
                    var client = context.Clients.FirstOrDefault(c => c.idClient == clientId);
                    if (client != null)
                    {
                        ClientIdTextBox.Text = client.idClient.ToString();
                        ClientNameTextBox.Text = client.ClientName;
                        PointsTextBox.Text = client.Points.ToString("F2"); // Форматируем с двумя знаками после запятой
                        BooksTextBox.Text = client.Books;
                    }
                    else
                    {
                        MessageBox.Show("Клиент с указанным ID не найден.");
                    }
                }
            }
        }


        private bool ValidateClientData()
        {
            int clientId; double points;
            if (!int.TryParse(ClientIdTextBox.Text, out clientId))
            {
                MessageBox.Show("Некорректный ID клиента.");
                return false;
            }
            if (!double.TryParse(PointsTextBox.Text, out points))
            {
                MessageBox.Show("Некорректные баллы.");
                return false;
            }
            return true;
        }

        private void SaveAndCloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateClientData()) return;

            int clientId = int.Parse(ClientIdTextBox.Text);
            using (var context = new AppContext())
            {
                var client = context.Clients.FirstOrDefault(c => c.idClient == clientId);
                if (client != null)
                {
                    client.ClientName = ClientNameTextBox.Text;
                    client.Points = double.Parse(PointsTextBox.Text);
                    client.Books = BooksTextBox.Text;

                    context.Entry(client).State = EntityState.Modified;
                    context.SaveChanges();

                    MessageBox.Show("Изменения сохранены успешно.");
                }
                else
                {
                    MessageBox.Show("Клиент с указанным ID не найден.");
                }
            }
            this.Close(); // Закрываем окно
        }

        private void DeleteClientButton_Click(object sender, RoutedEventArgs e)
        {
            int clientId = int.Parse(DeleteClientIdTextBox.Text);
            using (var context = new AppContext())
            {
                var client = context.Clients.FirstOrDefault(c => c.idClient == clientId);
                if (client != null)
                {
                    context.Clients.Remove(client);
                    context.SaveChanges();

                    MessageBox.Show("Клиент успешно удален.");
                }
                else
                {
                    MessageBox.Show("Клиент с указанным ID не найден.");
                }
            }
        }
    }
}

