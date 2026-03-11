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

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace курсач_попытка_1
{
    public partial class ProductEdit : Window
    {
        public ProductEdit()
        {
            InitializeComponent();
        }

        private void ProductIdInputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            int productId;
            if (int.TryParse(ProductIdInputTextBox.Text, out productId))
            {
                using (var context = new AppContext())
                {
                    var product = context.Skladiks.FirstOrDefault(p => p.id == productId);
                    if (product != null)
                    {
                        ProductIdTextBox.Text = product.id.ToString();
                        ProductNameTextBox.Text = product.название;
                        ProductTypeTextBox.Text = product.тип_продукта;
                        ProductGenreTextBox.Text = product.жанр;
                        ProductQuantityTextBox.Text = product.количество.ToString();
                        ProductPriceTextBox.Text = product.стоимость.ToString();
                        ProductDiscountTextBox.Text = product.действующие_скидки_на_продукт.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Продукт с указанным ID не найден.");
                    }
                }
            }
        }

        private bool ValidateProductData()
        {
            int productId, quantity;
            double price, discount;
            if (!int.TryParse(ProductIdTextBox.Text, out productId))
            {
                MessageBox.Show("Некорректный ID продукта.");
                return false;
            }
            if (!int.TryParse(ProductQuantityTextBox.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Некорректное количество.");
                return false;
            }
            if (!double.TryParse(ProductPriceTextBox.Text, out price) || price < 0)
            {
                MessageBox.Show("Некорректная стоимость.");
                return false;
            }
            if (!double.TryParse(ProductDiscountTextBox.Text, out discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Некорректная скидка.");
                return false;
            }
            return true;
        }

        private void SaveAndCloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateProductData()) return;

            int productId = int.Parse(ProductIdTextBox.Text);
            using (var context = new AppContext())
            {
                var product = context.Skladiks.FirstOrDefault(p => p.id == productId);
                if (product != null)
                {
                    product.название = ProductNameTextBox.Text;
                    product.тип_продукта = ProductTypeTextBox.Text;
                    product.жанр = ProductGenreTextBox.Text;
                    product.количество = int.Parse(ProductQuantityTextBox.Text);
                    product.стоимость = double.Parse(ProductPriceTextBox.Text);
                    product.действующие_скидки_на_продукт = double.Parse(ProductDiscountTextBox.Text);

                    context.Entry(product).State = EntityState.Modified;
                    context.SaveChanges();

                    MessageBox.Show("Изменения сохранены успешно.");
                }
                else
                {
                    MessageBox.Show("Продукт с указанным ID не найден.");
                }
            }
            this.Close(); // Закрываем окно
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            int productId = int.Parse(DeleteProductIdTextBox.Text);
            using (var context = new AppContext())
            {
                var product = context.Skladiks.FirstOrDefault(p => p.id == productId);
                if (product != null)
                {
                    context.Skladiks.Remove(product);
                    context.SaveChanges();

                    MessageBox.Show("Продукт успешно удален.");
                }
                else
                {
                    MessageBox.Show("Продукт с указанным ID не найден.");
                }
            }
        }

        private void RegisterNewProductButton_Click(object sender, RoutedEventArgs e)
        {
            string productName = NewProductNameTextBox.Text.Trim();
            string productType = NewProductTypeTextBox.Text.Trim();
            string productGenre = NewProductGenreTextBox.Text.Trim();
            int productQuantity;
            double productPrice, productDiscount;

            if (string.IsNullOrEmpty(productName) || string.IsNullOrEmpty(productType) || string.IsNullOrEmpty(productGenre) ||
                !int.TryParse(NewProductQuantityTextBox.Text, out productQuantity) || productQuantity < 0 ||
                !double.TryParse(NewProductPriceTextBox.Text, out productPrice) || productPrice < 0 ||
                !double.TryParse(NewProductDiscountTextBox.Text, out productDiscount) || productDiscount < 0 || productDiscount > 100)
            {
                MessageBox.Show("Все поля должны быть корректно заполнены.");
                return;
            }

            using (var context = new AppContext())
            {
                var newProduct = new Skladik
                {
                    название = productName,
                    тип_продукта = productType,
                    жанр = productGenre,
                    количество = productQuantity,
                    стоимость = productPrice,
                    действующие_скидки_на_продукт = productDiscount
                };
                context.Skladiks.Add(newProduct);
                context.SaveChanges();
                MessageBox.Show("Новый продукт успешно зарегистрирован.");
            }
        }
    }
}
