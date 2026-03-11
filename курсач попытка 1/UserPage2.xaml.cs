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
using System.Xml.Linq;

namespace курсач_попытка_1
{
    /// <summary>
    /// Логика взаимодействия для UserPage2.xaml
    /// </summary>
    public partial class UserPage2 : Page
    {
        AppContext db;
        public UserPage2()
        {
            InitializeComponent();

            db = new AppContext();

            List<Skladik> skladiks = db.Skladiks.ToList();
            String tsr = "";
            String tsr2 = "";
            String tsr3 = "";
            String tsr4 = "";
            String tsr5 = "";
            String tsr6 = "";
            String tsr7 = "";

            foreach (Skladik skladik in skladiks)
            {
                tsr += skladik.id + "\n";
                exejk.Text = tsr;
            }
            foreach (Skladik skladik in skladiks)
            {
                tsr2 += skladik.тип_продукта + "\n";
                exejk2.Text = tsr2;
            }
            foreach (Skladik skladik in skladiks)
            {
                tsr3 += skladik.стоимость + "\n";
                exejk3.Text = tsr3;
            }
            foreach (Skladik skladik in skladiks)
            {
                tsr4 += skladik.действующие_скидки_на_продукт + "\n";
                exejk4.Text = tsr4;
            }
            foreach (Skladik skladik in skladiks)
            {
                tsr5 += skladik.количество + "\n";
                exejk5.Text = tsr5;
            }
            foreach (Skladik skladik in skladiks)
            {
                tsr6 += skladik.жанр + "\n";
                exejk6.Text = tsr6;
            }
            foreach (Skladik skladik in skladiks)
            {
                tsr7 += skladik.название + "\n";
                exejk7.Text = tsr7;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string name = название.Text.Trim();
            string type = тип_продукта.Text.Trim();
            double cost = double.Parse(стоимость.Text.Trim());
            double sale = double.Parse(скидкас.Text.Trim());
            int amount = int.Parse(количество.Text.Trim());
            string genre = жанр.Text.Trim();

            Skladik skladik = new Skladik(name, type, cost, sale, amount, genre);
            db.Skladiks.Add(skladik);
            db.SaveChanges();
            MessageBox.Show("Добавлен: " + skladik.название);
        }
    }
}
