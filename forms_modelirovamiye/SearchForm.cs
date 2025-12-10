using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace forms_modelirovamiye
{
    public partial class SearchForm : Form
    {
        private DataHelper dbHelper = new DataHelper();
        
        public SearchForm()
        {
            InitializeComponent();
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string title = NameBookTextBox.Text;
            string author = AuthorTextBox.Text;
            string genre = GenreComboBox.Text;
            string year = yearTextBox.Text;
            string library = LibraryTextBox.Text;

            DataTable results = dbHelper.SearchBooks(title, author, genre, year, library);
            dataGridViewResults.DataSource = results;
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            // Проверяем, есть ли данные для экспорта
            if (dataGridViewResults.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Создаем диалог сохранения файла
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*";
            saveDialog.Title = "Сохранить как Excel файл";
            saveDialog.FileName = $"Книги_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            saveDialog.DefaultExt = "xlsx";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Создаем Excel пакет
                    using (ExcelPackage excelPackage = new ExcelPackage())
                    {
                        // Создаем лист
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Книги");

                        // Заполняем заголовки
                        for (int i = 0; i < dataGridViewResults.Columns.Count; i++)
                        {
                            worksheet.Cells[1, i + 1].Value = dataGridViewResults.Columns[i].HeaderText;
                            // Делаем заголовки жирными
                            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                        }

                        // Заполняем данные
                        for (int i = 0; i < dataGridViewResults.Rows.Count; i++)
                        {
                            for (int j = 0; j < dataGridViewResults.Columns.Count; j++)
                            {
                                object cellValue = dataGridViewResults.Rows[i].Cells[j].Value;
                                worksheet.Cells[i + 2, j + 1].Value = cellValue?.ToString() ?? "";
                            }
                        }

                        // Автонастройка ширины столбцов
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        // Сохраняем файл
                        FileInfo excelFile = new FileInfo(saveDialog.FileName);
                        excelPackage.SaveAs(excelFile);

                        MessageBox.Show($"Данные успешно экспортированы в файл:\n{saveDialog.FileName}",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте в Excel:\n{ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void toEmptyButton_Click(object sender, EventArgs e)
        {
            NameBookTextBox.Clear();
            AuthorTextBox.Clear();
            yearTextBox.Clear();
            LibraryTextBox.Clear();
            dataGridViewResults.DataSource = null;
        }

        private void fromSrchToMain_Click(object sender, EventArgs e)
        {
            MainForm mainform = new MainForm();
            mainform.Show();
            this.Hide();
        }
    }
}
