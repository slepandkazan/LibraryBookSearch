using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace forms_modelirovamiye
{
    public class DataHelper
    {
        private string connectionString;
        public DataHelper()
        {
            // Всегда ищем базу в папке с программой
            string dbPath = Path.Combine(Application.StartupPath, "Libraries.accdb");
            connectionString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";

            // Проверяем наличие файла
            if (!File.Exists(dbPath))
            {
                MessageBox.Show($"Файл базы данных не найден:\n{dbPath}\n" +
                              "Поместите файл Libraries.accdb в папку с программой.",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Для поиска книг
        public DataTable SearchBooks(string title, string author, string genre, string year, string library)
        {
            DataTable dt = new DataTable();

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"
                    SELECT b.Title, b.Author, b.Genre, b.YearPublished, 
                           l.Name as LibraryName, lb.Quantity, lb.Available
                    FROM ((books b
                    INNER JOIN LibraryBooks lb ON b.BookID = lb.BookID)
                    INNER JOIN libraries l ON lb.LibraryID = l.LibraryID)
                    WHERE 1=1";

                    // Добавляем условия поиска
                    if (!string.IsNullOrEmpty(title))
                        query += " AND b.Title LIKE @Title";
                    if (!string.IsNullOrEmpty(author))
                        query += " AND b.Author LIKE @Author";
                    if (!string.IsNullOrEmpty(genre))
                        query += " AND b.Genre LIKE @Genre";
                    if (!string.IsNullOrEmpty(year))
                        query += " AND b.YearPublished = @Year";
                    if (!string.IsNullOrEmpty(library))
                        query += " AND l.Name LIKE @Library";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        if (!string.IsNullOrEmpty(title))
                            command.Parameters.AddWithValue("@Title", "%" + title + "%");
                        if (!string.IsNullOrEmpty(author))
                            command.Parameters.AddWithValue("@Author", "%" + author + "%");
                        if (!string.IsNullOrEmpty(genre))
                            command.Parameters.AddWithValue("@Genre", "%" + genre + "%");
                        if (!string.IsNullOrEmpty(year))
                            command.Parameters.AddWithValue("@Year", year);
                        if (!string.IsNullOrEmpty(library))
                            command.Parameters.AddWithValue("@Library", "%" + library + "%");

                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при поиске: " + ex.Message);
                }
            }

            return dt;
        }

        // Для добавления книги
        public bool AddBook(string title, string author, string isbn, string year, string genre, string publisher)
        {
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO books (Title, Author, ISBN, YearPublished, Genre, Publisher) " +
                                   "VALUES (@Title, @Author, @ISBN, @Year, @Genre, @Publisher)";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", title);
                        command.Parameters.AddWithValue("@Author", author);
                        command.Parameters.AddWithValue("@ISBN", isbn);
                        command.Parameters.AddWithValue("@Year", year);
                        command.Parameters.AddWithValue("@Genre", genre);
                        command.Parameters.AddWithValue("@Publisher", publisher);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при добавлении: " + ex.Message);
                    return false;
                }
            }
        }
    }
}
    

