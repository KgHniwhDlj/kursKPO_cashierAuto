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
using Word = Microsoft.Office.Interop.Word;
using Microsoft.Win32;

//using Xceed.Words.NET;



//using Word = Microsoft.Office.Interop.Word;

using Excel = Microsoft.Office.Interop.Excel;

namespace курсач_попытка_1
{
    public partial class ProdazhaEdit : Window
    {
        private string selectedFilePath;

        public ProdazhaEdit()
        {
            InitializeComponent();
        }

        private void SaleIdInputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            int saleId;
            if (int.TryParse(SaleIdInputTextBox.Text, out saleId))
            {
                using (var context = new AppContext())
                {
                    var sale = context.Sales.FirstOrDefault(s => s.idChek == saleId);
                    if (sale != null)
                    {
                        SaleIdTextBox.Text = sale.idChek.ToString();
                        ClientIdTextBox.Text = sale.idClient.ToString();
                        SalesmanIdTextBox.Text = sale.idSalesman.ToString();
                        SumTextBox.Text = sale.Sum.ToString();
                        ResSumTextBox.Text = sale.ResSum.ToString();
                        SaleDateTextBox.Text = sale.SaleDate;
                        BooksTextBox.Text = sale.Books;
                        InteractionTypeComboBox.SelectedItem = sale.InteractionType;
                    }
                    else
                    {
                        MessageBox.Show("Сделка с указанным ID не найдена.");
                    }
                }
            }
        }

        private bool ValidateData()
        {
            int clientId, salesmanId;
            double sum, resSum;
            if (!int.TryParse(ClientIdTextBox.Text, out clientId))
            {
                MessageBox.Show("Некорректный ID покупателя.");
                return false;
            }
            if (!int.TryParse(SalesmanIdTextBox.Text, out salesmanId))
            {
                MessageBox.Show("Некорректный ID продавца.");
                return false;
            }
            if (!double.TryParse(SumTextBox.Text, out sum))
            {
                MessageBox.Show("Некорректная общая стоимость покупки.");
                return false;
            }
            if (!double.TryParse(ResSumTextBox.Text, out resSum))
            {
                MessageBox.Show("Некорректная итоговая сумма.");
                return false;
            }
            if (resSum > sum)
            {
                MessageBox.Show("Итоговая сумма не должна быть больше общей стоимости.");
                return false;
            }
            if (InteractionTypeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип взаимодействия.");
                return false;
            }
            using (var context = new AppContext())
            {
                if (!context.Clients.Any(c => c.idClient == clientId))
                {
                    MessageBox.Show("Покупатель с указанным ID не найден.");
                    return false;
                }
                if (!context.Users.Any(u => u.id == salesmanId))
                {
                    MessageBox.Show("Продавец с указанным ID не найден.");
                    return false;
                }
                var books = BooksTextBox.Text.Split(new[] { ", " }, StringSplitOptions.None);
                foreach (var book in books)
                {
                    if (!context.Skladiks.Any(b => b.название == book))
                    {
                        MessageBox.Show($"Книга '{book}' не найдена в базе данных склада.");
                        return false;
                    }
                }
            }
            return true;
        }

        private void SaveAndCloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateData()) return;

            int saleId = int.Parse(SaleIdTextBox.Text);
            using (var context = new AppContext())
            {
                var sale = context.Sales.FirstOrDefault(s => s.idChek == saleId);
                if (sale != null)
                {
                    sale.idClient = int.Parse(ClientIdTextBox.Text);
                    sale.idSalesman = int.Parse(SalesmanIdTextBox.Text);
                    sale.Sum = double.Parse(SumTextBox.Text);
                    sale.ResSum = double.Parse(ResSumTextBox.Text);
                    sale.SaleDate = SaleDateTextBox.Text;
                    sale.Books = BooksTextBox.Text;
                    sale.InteractionType = ((ComboBoxItem)InteractionTypeComboBox.SelectedItem).Content.ToString(); // Исправлено

                    context.Entry(sale).State = EntityState.Modified;
                    context.SaveChanges();

                    MessageBox.Show("Изменения сохранены успешно.");
                }
                else
                {
                    MessageBox.Show("Сделка с указанным ID не найдена.");
                }
            }
            this.Close();
        }

        private void DeleteSaleButton_Click(object sender, RoutedEventArgs e)
        {
            int saleId = int.Parse(DeleteSaleIdTextBox.Text);
            using (var context = new AppContext())
            {
                var sale = context.Sales.FirstOrDefault(s => s.idChek == saleId);
                if (sale != null)
                {
                    context.Sales.Remove(sale);
                    context.SaveChanges();

                    MessageBox.Show("Продажа успешно удалена.");
                }
                else
                {
                    MessageBox.Show("Сделка с указанным ID не найдена.");
                }
            }
        }

        private void InteractionTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Обработка изменения выбранного типа взаимодействия
        }

        private void SelectFilePathButton_Click(object sender, RoutedEventArgs e)
        {
            // Открытие диалогового окна для выбора пути сохранения файла
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                AddExtension = true
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                selectedFilePath = saveFileDialog.FileName;
                ExportFilePathTextBox.Text = selectedFilePath;
            }
        }

        private void ExportToExcelButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Сначала выберите путь для сохранения файла.");
                return;
            }

            var excelApp = new Excel.Application();
            var workbook = excelApp.Workbooks.Add();
            var worksheet = (Excel.Worksheet)workbook.Worksheets[1];

            worksheet.Cells[1, 1] = "ID сделки";
            worksheet.Cells[1, 2] = "ID покупателя";
            worksheet.Cells[1, 3] = "ID продавца";
            worksheet.Cells[1, 4] = "Общая стоимость покупки";
            worksheet.Cells[1, 5] = "Итоговая сумма";
            worksheet.Cells[1, 6] = "Дата продажи";
            worksheet.Cells[1, 7] = "Книги";
            worksheet.Cells[1, 8] = "Тип взаимодействия";

            using (var context = new AppContext())
            {
                var sales = context.Sales.ToList();
                for (int i = 0; i < sales.Count; i++)
                {
                    var sale = sales[i];
                    worksheet.Cells[i + 2, 1] = sale.idChek;
                    worksheet.Cells[i + 2, 2] = sale.idClient;
                    worksheet.Cells[i + 2, 3] = sale.idSalesman;
                    worksheet.Cells[i + 2, 4] = sale.Sum;
                    worksheet.Cells[i + 2, 5] = sale.ResSum;
                    worksheet.Cells[i + 2, 6] = sale.SaleDate;
                    worksheet.Cells[i + 2, 7] = sale.Books;
                    worksheet.Cells[i + 2, 8] = sale.InteractionType;
                }
            }

            workbook.SaveAs(selectedFilePath);
            workbook.Close(false, Type.Missing, Type.Missing);
            excelApp.Quit();

            MessageBox.Show("Данные успешно экспортированы в Excel.");
        }
    }
}

