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
    public partial class verification : Form
    {
        public verification()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (txtVerify.Text == "123456")
            {
                MessageBox.Show("Вход подтвержден!");
                MainForm mainform = new MainForm();
                mainform.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный код!");
            }
        }
    }
}
