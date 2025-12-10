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
    public partial class registration : Form
    {
        public registration()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Регистрация успешна!!!");
            login loginForm = new login();
            loginForm.Show();
            this.Hide();
        }
    }
}
