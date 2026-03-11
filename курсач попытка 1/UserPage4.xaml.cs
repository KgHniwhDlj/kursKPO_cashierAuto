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

namespace курсач_попытка_1
{
    /// <summary>
    /// Логика взаимодействия для UserPage4.xaml
    /// </summary>
    public partial class UserPage4 : Page
    {

        AppContext db;
        public UserPage4()
        {
            InitializeComponent();

            /*db = new AppContext();

            List<Client> clients = db.Clients.ToList();
            String tsr = "";
            String tsr2 = "";
            String tsr3 = "";
            String tsr4 = "";
            String tsr5 = "";
            String tsr6 = "";

            foreach (Client client in clients)
            {
                tsr += client.id_клиента + "\n";
                exejk.Text = tsr;
            }
            foreach (Client client in clients)
            {
                tsr2 += client.названия_купленных_книг + "\n";
                exejk2.Text = tsr2;
            }
            foreach (Client client in clients)
            {
                tsr3 += client.жанры_купленных_книг + "\n";
                exejk3.Text = tsr3;
            }
            foreach (Client client in clients)
            {
                tsr4 += client.количество_купленных_книг + "\n";
                exejk4.Text = tsr4;
            }
            foreach (Client client in clients)
            {
                tsr5 += client.персональная_скидка + "\n";
                exejk5.Text = tsr5;
            }
            foreach (Client client in clients)
            {
                tsr6 += client.ClientName + "\n";
                exejk6.Text = tsr6;
            }*/
        }

        /*private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string name = имяТекст.Text.Trim();
            //string mail = почтаТекст.Text.Trim();
            //string dol = "Продавец";


            int скидка = 0;
            int amount = 0;
            string genre = "";
            string newBooks = "";


            Client client = new Client(name, newBooks, genre, amount, скидка);
            db.Clients.Add(client);
            db.SaveChanges();
            MessageBox.Show("Зареган: " + client.ClientName);
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            int id = int.Parse(ввестиID.Text);
            string name1 = имяТекст1.Text.Trim();
            int скидка = int.Parse(ввестиСкидку.Text);
            int amount = int.Parse(количествоКниг.Text);
            string genre = жанрыТекст.Text.Trim();
            string newBooks = названияКнигТекст.Text.Trim();

            // Обновляем существующего клиента
            Client clientToUpdate = db.Clients.FirstOrDefault(b => b.id_клиента == id);

            if (clientToUpdate != null)
            {
                // Обновляем данные
                clientToUpdate.персональная_скидка = скидка;
                clientToUpdate.количество_купленных_книг = amount;
                clientToUpdate.жанры_купленных_книг = genre;

                // Добавляем новые названия книг
                if (!string.IsNullOrEmpty(clientToUpdate.названия_купленных_книг))
                {
                    clientToUpdate.названия_купленных_книг += "n" + newBooks;
                }
                else
                {
                    clientToUpdate.названия_купленных_книг = newBooks;
                }

                // Сохраняем изменения
                db.SaveChanges();
                MessageBox.Show("Данные клиента обновлены.");
            }
            else
            {
                MessageBox.Show("Клиент с таким ID не найден.");
            }
        }*/


    }
}
