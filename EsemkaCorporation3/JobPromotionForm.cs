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
    public partial class JobPromotionForm : Form
    {
        EsemkaCorporationEntities1 db = new EsemkaCorporationEntities1();
        private employee employee;
        private int currentLevelJobId;
        private List<int> appliedJobs = new List<int>();

        public JobPromotionForm(employee employee)
        {
            InitializeComponent();
            this.employee = employee;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm form = new MainForm(employee);
            form.Show();
            this.Hide();
            form.FormClosing += (s, args) => this.Close();
        }

        private void JobPromotionForm_Load(object sender, EventArgs e)
        {
            var employePosition = db.position.FirstOrDefault(s => s.id == employee.id);
            if (employePosition != null)
            {
                var job = db.job.FirstOrDefault(s => s.id == employePosition.job_id);
                if (job != null)
                {
                    txtname.Text = db.employee.FirstOrDefault(s => s.id == employee.id).name;
                    txtDepartmenet.Text = db.department.FirstOrDefault(s => s.id == job.department_id).name;
                    txtPosition.Text = job.name;
                    currentLevelJobId = job.job_level_id;
                    txtJobLevel.Text = db.job_level.FirstOrDefault(s => s.id == currentLevelJobId)?.name;
                }
            }

            LoadDgv();
        }

        private void LoadDgv()
        {
            appliedJobs = db.promotion.Where(m => m.employee_id == employee.id).Select(m => m.job_id).ToList();

            var availableJobs = db.job.Where(j => j.job_level_id == currentLevelJobId + 1)
                .ToList()
                .Where(j => (j.head_count - j.position.Count(p => p.deleted_at == null)) > 0)
                .ToList();
            dgPromotion.DataSource = availableJobs;
        }

        private void dgPromotion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgPromotion.Rows[e.RowIndex].DataBoundItem is job j)
            {
                if (ApplyColumn.Index == e.ColumnIndex)
                {
                    if (appliedJobs.Contains(j.id))
                    {
                        MessageBox.Show("You already apply for this position.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    ApplyJob(j.id);
                }
            }
        }

        private void ApplyJob(int id)
        {
            var promotion = new promotion
            {
                job_id = id,
                employee_id = employee.id,
                status = "P",
                created_at = DateTime.Now,
            };

            try
            {
                db.promotion.Add(promotion);
                db.SaveChanges();
                MessageBox.Show("Apply success!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDgv();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgPromotion_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgPromotion.Rows[e.RowIndex].DataBoundItem is job j)
            {
                if (departmentDataGridViewTextBoxColumn.Index == e.ColumnIndex) e.Value = j.department.name;
                if (positionDataGridViewTextBoxColumn.Index == e.ColumnIndex) e.Value = j.name;
                if (ApplyColumn.Index == e.ColumnIndex)
                {
                    if (appliedJobs.Contains(j.id))
                    {
                        e.Value = "Pending";
                    }
                    else
                    {
                        e.Value = "Apply";
                    }
                }
            }
        }
    }
}
