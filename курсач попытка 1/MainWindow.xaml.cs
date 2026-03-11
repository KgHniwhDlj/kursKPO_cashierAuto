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
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e) //регистрация
        {
            регистрация1 reg = new регистрация1();
            reg.Show();
            this.Hide();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string login = логинТекст.Text.Trim();
            string password = парльТекст.Password.Trim();

            if (login.Length < 4)
            {
                логинТекст.ToolTip = "Поле введено некорректно";
                логинТекст.Background = Brushes.DarkRed;
            }
            else if (password.Length < 4)
            {
                парльТекст.ToolTip = "Поле введено некорректно";
                парльТекст.Background = Brushes.DarkRed;
            }
            else
            {
                User authUser = null;
                using (AppContext context = new AppContext())
                {
                    authUser = context.Users.Where(b => b.логин == login && b.парль == password).FirstOrDefault();
                }

                if (authUser != null)
                {
                    User.CurrentUser = authUser; // Сохраняем текущего пользователя

                    if (authUser.должность == "Администратор")
                    {
                        AdminWindow adminWindow = new AdminWindow();
                        adminWindow.Show();
                        this.Close();
                    }
                    else if (authUser.должность == "Продавец")
                    {
                        UserWin userWindow = new UserWin();
                        userWindow.Show();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Вы ввели данные некорректно!");
                }
            }
        }
    }
}
