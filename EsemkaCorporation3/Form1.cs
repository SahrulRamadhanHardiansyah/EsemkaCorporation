using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EsemkaCorporation3
{
    public partial class Form1 : Form
    {
        EsemkaCorporationEntities1 db = new EsemkaCorporationEntities1();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtEmail.Text = "aadamsonu@opera.com";
            txtPassword.Text = "NpbzEPkhFPw6";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("All fields must be filled");
                return;
            }

            var emp = db.employee.FirstOrDefault(s => s.email == txtEmail.Text && s.password == txtPassword.Text);
            if (emp == null)
            {
                label4.Text = "the combination doesn’t exist";
                label4.Visible = true;
                return;
            }

            MainForm form = new MainForm(emp);
            form.Show();
            this.Hide();
            form.FormClosing += (s, args) => this.Close();
        }
    }
}
