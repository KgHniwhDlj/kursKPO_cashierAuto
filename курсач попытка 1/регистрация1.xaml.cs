using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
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

namespace курсач_попытка_1
{
    /// <summary>
    /// Логика взаимодействия для регистрация1.xaml
    /// </summary>
    public partial class регистрация1 : Window
    {

        AppContext db;

        public регистрация1()
        {
            InitializeComponent();

            db = new AppContext();

            List<User> users = db.Users.ToList();
            String tsr = "";
            foreach (User user in users)
            {
                tsr += "login: " + user.логин + " | "+ user.должность;
                exejk.Text = tsr;
            }
        }

        private void ButtonRegestraition_Click(object sender, RoutedEventArgs e)
        {
            string login = логинТекст.Text.Trim();
            string password = парльТекст.Password.Trim(); 
            string name = имяТекст.Text.Trim();
            string mail = почтаТекст.Text.Trim();
            string dol = "Продавец";


            if (login.Length < 4)
            {
                логинТекст.ToolTip = "Поле введено некорректно";
                логинТекст.Background = Brushes.DarkRed;
            }
            if (password.Length < 4)
            {

                парльТекст.ToolTip = "Поле введено некорректно";
                парльТекст.Background = Brushes.DarkRed;

            }
            if (mail.Length < 5 || !mail.Contains("@") || !mail.Contains("."))
            {
                почтаТекст.ToolTip = "Поле введено некорректно";
                почтаТекст.Background = Brushes.DarkRed;
            }
            if (login.Length >= 4 && password.Length >= 4 && mail.Length >= 5 && mail.Contains("@") && mail.Contains("."))
            {
                User user = new User(login, password, name, mail, dol);
                db.Users.Add(user);
                db.SaveChanges();
                MessageBox.Show("Зареган: " + user.имя);
            }
        }
    }
}
