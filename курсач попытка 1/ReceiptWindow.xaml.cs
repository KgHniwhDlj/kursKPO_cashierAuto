using System.Windows;
using Word = Microsoft.Office.Interop.Word;

namespace курсач_попытка_1
{
    public partial class ReceiptWindow : Window
    {
        public string ReceiptText { get; set; }

        public ReceiptWindow(string receiptText)
        {
            InitializeComponent();
            ReceiptText = receiptText;
            ReceiptTextBlock.Text = ReceiptText;
        }

        private void ExportToWordButton_Click(object sender, RoutedEventArgs e)
        {
            var wordApp = new Word.Application();
            var document = wordApp.Documents.Add();
            Word.Paragraph paragraph = document.Paragraphs.Add();
            paragraph.Range.Text = ReceiptText;
            document.SaveAs2(@"C:\Users\Public\Documents\Receipt.docx");
            document.Close();
            wordApp.Quit();
            MessageBox.Show("Чек успешно экспортирован в Word.");
        }
    }
}

