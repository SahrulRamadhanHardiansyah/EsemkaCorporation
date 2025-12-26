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
    public partial class MainForm : Form
    {
        private employee employee;
        public MainForm(employee employee)
        {
            InitializeComponent();
            this.employee = employee;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            label1.Text = $"Welcome, {employee.name}";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
            form.FormClosing += (s, args) => this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            JobMutationForm form = new JobMutationForm(employee);
            form.Show();
            this.Hide();
            form.FormClosing += (s, args) => this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            JobPromotionForm form = new JobPromotionForm(employee);
            form.Show();
            this.Hide();
            form.FormClosing += (s, args) => this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProfileForm form = new ProfileForm(employee);
            form.Show();
            this.Hide();
            form.FormClosing += (s, args) => this.Close();
        }
    }
}
