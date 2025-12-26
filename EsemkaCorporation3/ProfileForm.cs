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
    public partial class ProfileForm : Form
    {
        EsemkaCorporationEntities1 db = new EsemkaCorporationEntities1 ();
        private employee employee;
        public ProfileForm(employee employee)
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

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            txtname.Text = employee.name;
            txtEmail.Text = employee.email;
            txtPhone.Text = employee.phone_number;
            txtHireDate.Text = employee.hire_date.ToString("dd MMMM yyyy");

            var position = employee.position.FirstOrDefault(p => p.deleted_at == null);
            if (position != null)
            {
                txtPosition.Text = position.job.name;
                txtJobLevel.Text = position.job.job_level.name;
                txtDepartement.Text = position.job.department.name;

                var supervisorPosition = db.position.FirstOrDefault(s => s.job_id == position.job.supervisor_job_id && s.deleted_at == null);
                if (supervisorPosition != null)
                {
                    var supervisor = supervisorPosition.employee;
                    if (supervisor != null)
                    {
                        lblSupervisor.Text = supervisor.name;
                        lblSupervisor.Tag = supervisor.id;
                    }
                } else
                {
                    lblSupervisor.Text = "This employee dont have a supervisor";
                }

                var jobHistory = db.position.Where(s =>
                    s.deleted_at == null && s.employee_id == employee.id)
                    .OrderByDescending(j => j.created_at)
                    .Select(s => new
                    {
                        Department = s.job.department.name,
                        Position = s.job.name,
                    })
                    .ToList();

                dgJob.DataSource = jobHistory;

                var subordinates = db.employee.Where(s => 
                    s.deleted_at == null && 
                    s.position
                        .Any(p => p.deleted_at == null && p.job.job_level_id == position.job.job_level_id - 1))
                    .Select(s => new
                    {
                        Name = s.name,
                        Position = s.position.FirstOrDefault(P => P.deleted_at == null).job.name
                    })
                    .ToList();

                dgSubordinate.DataSource = subordinates;

                var worksWith = db.employee.Where(s => 
                s.deleted_at == null && s.position.Any(p => p.job.department_id == position.job.department_id && p.deleted_at == null && p.id != employee.id))
                    .Select(s => new
                    {
                        Name = s.name,
                        Position = s.position.FirstOrDefault(p => p.deleted_at == null).job.name
                    })
                    .ToList();

                dgWorks.DataSource = worksWith;
            }
        }

        private void lblSupervisor_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lblSupervisor.Tag != null)
            {
                int supervisorId = (int)lblSupervisor.Tag;
                var supervisorProfile = new ProfileForm(db.employee.FirstOrDefault(s => s.id == supervisorId));
                supervisorProfile.Show();
                this.Hide();
                supervisorProfile.FormClosing += (s, args) => this.Show();
            }
        }
    }
}
