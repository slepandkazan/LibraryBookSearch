using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace forms_modelirovamiye
{
    public partial class AdminForm : Form
    {
        private DataHelper dbHelper = new DataHelper();
        public AdminForm()
        {
            InitializeComponent();
        }

        private void toAddButton_Click(object sender, EventArgs e)
        {
            string title = NameTextBox.Text;
            string author = authorTextBox.Text;
            string isbn = ISBNTextBox.Text;
            string year = YearTextBox.Text;
            string genre = genreTextBox.Text;
            string publisher = publisherButton.Text;

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введите название книги!");
                return;
            }

            bool success = dbHelper.AddBook(title, author, isbn, year, genre, publisher);

            if (success)
            {
                MessageBox.Show("Книга успешно добавлена!");
                ClearFields();
            }
            else
            {
                MessageBox.Show("Ошибка при добавлении книги");
            }
        }
            
            private void ClearFields()
            {
                NameTextBox.Clear();
                authorTextBox.Clear();
                ISBNTextBox.Clear();
                YearTextBox.Clear();
                genreTextBox.Clear();
                publisherButton.Clear();
            }

        private void toCleanButton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void fromAdmToMain_Click(object sender, EventArgs e)
        {
            MainForm mainform = new MainForm();
            mainform.Show();
            this.Hide();
        }
    }
    }

