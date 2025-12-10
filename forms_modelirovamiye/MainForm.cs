using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace forms_modelirovamiye
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void goToSearchButton_Click(object sender, EventArgs e)
        {
            SearchForm searchform = new SearchForm();
            searchform.Show();
            this.Hide();
        }

        private void goToAdminButton_Click(object sender, EventArgs e)
        {
            AdminForm adminform = new AdminForm();
            adminform.Show();
            this.Hide();
        }

        private void goToExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void testBtn_Click(object sender, EventArgs e)
        {
            DataHelper db = new DataHelper();

            // Пробуем получить хотя бы одну книгу
            DataTable result = db.SearchBooks("", "", "", "", "");

            if (result.Rows.Count > 0)
            {
                MessageBox.Show($"Успех! Найдено {result.Rows.Count} книг");
            }
            else
            {
                MessageBox.Show("Нет книг в базе или ошибка подключения");
            }
        }
    }
}
