using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace курсач_попытка_1
{
    public partial class UserEdit : Window
    {
        public UserEdit()
        {
            InitializeComponent();
        }

        private void UserIdInputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            int userId;
            if (int.TryParse(UserIdInputTextBox.Text, out userId))
            {
                using (var context = new AppContext())
                {
                    var user = context.Users.FirstOrDefault(u => u.id == userId);
                    if (user != null)
                    {
                        UserIdTextBox.Text = user.id.ToString();
                        UserNameTextBox.Text = user.имя;
                        UserEmailTextBox.Text = user.почта;
                        UserLoginTextBox.Text = user.логин;
                        UserRoleTextBox.Text = user.должность;
                    }
                    else
                    {
                        MessageBox.Show("Пользователь с указанным ID не найден.");
                    }
                }
            }
        }

        private bool ValidateUserData()
        {
            int userId;
            if (!int.TryParse(UserIdTextBox.Text, out userId))
            {
                MessageBox.Show("Некорректный ID пользователя.");
                return false;
            }
            return true;
        }

        private void SaveAndCloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateUserData()) return;

            int userId = int.Parse(UserIdTextBox.Text);
            using (var context = new AppContext())
            {
                var user = context.Users.FirstOrDefault(u => u.id == userId);
                if (user != null)
                {
                    user.имя = UserNameTextBox.Text;
                    user.почта = UserEmailTextBox.Text;
                    user.логин = UserLoginTextBox.Text;
                    user.должность = UserRoleTextBox.Text;

                    context.Entry(user).State = EntityState.Modified;
                    context.SaveChanges();

                    MessageBox.Show("Изменения сохранены успешно.");
                }
                else
                {
                    MessageBox.Show("Пользователь с указанным ID не найден.");
                }
            }
            this.Close(); // Закрываем окно
        }

        private void DeleteUserButton_Click(object sender, RoutedEventArgs e)
        {
            int userId = int.Parse(DeleteUserIdTextBox.Text);
            using (var context = new AppContext())
            {
                var user = context.Users.FirstOrDefault(u => u.id == userId);
                if (user != null)
                {
                    context.Users.Remove(user);
                    context.SaveChanges();

                    MessageBox.Show("Пользователь успешно удален.");
                }
                else
                {
                    MessageBox.Show("Пользователь с указанным ID не найден.");
                }
            }
        }

        private void RegisterNewUserButton_Click(object sender, RoutedEventArgs e)
        {
            string userName = NewUserNameTextBox.Text.Trim();
            string userEmail = NewUserEmailTextBox.Text.Trim();
            string userLogin = NewUserLoginTextBox.Text.Trim();
            string userRole = NewUserRoleTextBox.Text.Trim();

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(userLogin) || string.IsNullOrEmpty(userRole))
            {
                MessageBox.Show("Все поля должны быть заполнены.");
                return;
            }

            using (var context = new AppContext())
            {
                var newUser = new User
                {
                    имя = userName,
                    почта = userEmail,
                    логин = userLogin,
                    должность = userRole,
                    парль = " " // Пароль можно задать позже
                };
                context.Users.Add(newUser);
                context.SaveChanges();
                MessageBox.Show("Новый пользователь успешно зарегистрирован.");
            }
        }
    }
}
