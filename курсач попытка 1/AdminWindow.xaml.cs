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

namespace курсач_попытка_1
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            
        }

        private void Page1_Click(object sender, RoutedEventArgs e)
        {
            AdminFrame.Content = new AdminPage1();

        }

        private void Page2_Click(object sender, RoutedEventArgs e)
        {
            AdminFrame.Content = new AdminPage21();
        }

        private void Page3_Click(object sender, RoutedEventArgs e)
        {
            AdminFrame.Content = new AdminPage2();
        }

        private void Page6_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void Page7_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Page4_Click(object sender, RoutedEventArgs e)
        {
            AdminFrame.Content = new AdminPage4();
        }

        private void Page5_Click(object sender, RoutedEventArgs e)
        {
            AdminFrame.Content = new AdminPage51();
        }

        private void Page8_Click(object sender, RoutedEventArgs e)
        {
            AdminFrame.Content = new AdminPageSkladik();
        }
    }
}
