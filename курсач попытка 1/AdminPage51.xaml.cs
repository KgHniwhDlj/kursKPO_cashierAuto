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
    public partial class AdminPage51 : Page
    {
        AppContext db;
        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>(); // Публичное свойство
        private List<User> allUsers; // Полный список пользователей

        public AdminPage51()
        {
            InitializeComponent();
            DataContext = this;
            db = new AppContext(); // Устанавливаем контекст данных для привязки
            LoadUsers(); // Загружаем учет пользователей при инициализации
        }

        private void LoadUsers()
        {
            using (var context = new AppContext())
            {
                allUsers = context.Users.ToList(); // Загружаем всех пользователей в список
                UpdateUsersDataGrid(allUsers); // Обновляем DataGrid
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();
            if (allUsers != null)
            {
                var filteredUsers = allUsers.Where(user =>
                    user.id.ToString().Contains(searchText) ||
                    user.имя.ToLower().Contains(searchText) ||
                    user.почта.ToLower().Contains(searchText) ||
                    user.логин.ToLower().Contains(searchText) ||
                    user.должность.ToLower().Contains(searchText)).ToList();
                UpdateUsersDataGrid(filteredUsers);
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
            if (SortComboBox.SelectedItem != null && allUsers != null)
            {
                string sortProperty = (SortComboBox.SelectedItem as ComboBoxItem).Content.ToString();
                bool descending = DescendingCheckBox.IsChecked == true;
                var sortedUsers = descending
                    ? allUsers.OrderByDescending(user => GetPropertyValue(user, sortProperty)).ToList()
                    : allUsers.OrderBy(user => GetPropertyValue(user, sortProperty)).ToList();
                UpdateUsersDataGrid(sortedUsers);
            }
        }

        private object GetPropertyValue(User user, string propertyName)
        {
            switch (propertyName)
            {
                case "ID":
                    return user.id;
                case "Имя":
                    return user.имя;
                case "Почта":
                    return user.почта;
                case "Логин":
                    return user.логин;
                case "Должность":
                    return user.должность;
                default:
                    return null;
            }
        }

        private void UpdateUsersDataGrid(IEnumerable<User> users)
        {
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        private void EditUserButton_Click(object sender, RoutedEventArgs e)
        {
            UserEdit userEdit = new UserEdit();
            userEdit.Show();
        }
    }
}

