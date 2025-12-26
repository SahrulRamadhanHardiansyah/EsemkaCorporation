namespace EsemkaCorporation3
{
    partial class JobPromotionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgPromotion = new System.Windows.Forms.DataGridView();
            this.ApplyColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.txtJobLevel = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDepartmenet = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.departmentDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.positionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.departmentidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.joblevelidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.supervisorjobidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jobBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPromotion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgPromotion);
            this.groupBox2.Location = new System.Drawing.Point(56, 335);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(588, 243);
            this.groupBox2.TabIndex = 42;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Available Job Promotion";
            // 
            // dgPromotion
            // 
            this.dgPromotion.AllowUserToAddRows = false;
            this.dgPromotion.AllowUserToDeleteRows = false;
            this.dgPromotion.AutoGenerateColumns = false;
            this.dgPromotion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgPromotion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgPromotion.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.departmentDataGridViewTextBoxColumn,
            this.positionDataGridViewTextBoxColumn,
            this.ApplyColumn,
            this.departmentidDataGridViewTextBoxColumn,
            this.joblevelidDataGridViewTextBoxColumn,
            this.supervisorjobidDataGridViewTextBoxColumn});
            this.dgPromotion.DataSource = this.jobBindingSource;
            this.dgPromotion.Location = new System.Drawing.Point(7, 28);
            this.dgPromotion.Name = "dgPromotion";
            this.dgPromotion.ReadOnly = true;
            this.dgPromotion.RowHeadersWidth = 62;
            this.dgPromotion.RowTemplate.Height = 28;
            this.dgPromotion.Size = new System.Drawing.Size(575, 215);
            this.dgPromotion.TabIndex = 1;
            this.dgPromotion.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPromotion_CellContentClick);
            this.dgPromotion.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgPromotion_CellFormatting);
            // 
            // ApplyColumn
            // 
            this.ApplyColumn.HeaderText = "Action";
            this.ApplyColumn.MinimumWidth = 8;
            this.ApplyColumn.Name = "ApplyColumn";
            this.ApplyColumn.ReadOnly = true;
            this.ApplyColumn.Text = "Apply";
            this.ApplyColumn.UseColumnTextForButtonValue = true;
            // 
            // txtJobLevel
            // 
            this.txtJobLevel.Location = new System.Drawing.Point(265, 274);
            this.txtJobLevel.Name = "txtJobLevel";
            this.txtJobLevel.ReadOnly = true;
            this.txtJobLevel.Size = new System.Drawing.Size(379, 26);
            this.txtJobLevel.TabIndex = 41;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label7.Location = new System.Drawing.Point(52, 277);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(142, 20);
            this.label7.TabIndex = 40;
            this.label7.Text = "Current Job Level";
            // 
            // txtPosition
            // 
            this.txtPosition.Location = new System.Drawing.Point(265, 236);
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.ReadOnly = true;
            this.txtPosition.Size = new System.Drawing.Size(379, 26);
            this.txtPosition.TabIndex = 39;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label4.Location = new System.Drawing.Point(52, 239);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 20);
            this.label4.TabIndex = 38;
            this.label4.Text = "Current Position";
            // 
            // txtDepartmenet
            // 
            this.txtDepartmenet.Location = new System.Drawing.Point(265, 197);
            this.txtDepartmenet.Name = "txtDepartmenet";
            this.txtDepartmenet.ReadOnly = true;
            this.txtDepartmenet.Size = new System.Drawing.Size(379, 26);
            this.txtDepartmenet.TabIndex = 37;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label3.Location = new System.Drawing.Point(52, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(167, 20);
            this.label3.TabIndex = 36;
            this.label3.Text = "Current Departement";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(265, 159);
            this.txtname.Name = "txtname";
            this.txtname.ReadOnly = true;
            this.txtname.Size = new System.Drawing.Size(379, 26);
            this.txtname.TabIndex = 35;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label2.Location = new System.Drawing.Point(52, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 20);
            this.label2.TabIndex = 34;
            this.label2.Text = "Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(295, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 29);
            this.label1.TabIndex = 33;
            this.label1.Text = "Promotion";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(56, 44);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 39);
            this.button1.TabIndex = 32;
            this.button1.Text = "Main";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "id";
            this.idDataGridViewTextBoxColumn.HeaderText = "id";
            this.idDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            this.idDataGridViewTextBoxColumn.Visible = false;
            // 
            // departmentDataGridViewTextBoxColumn
            // 
            this.departmentDataGridViewTextBoxColumn.DataPropertyName = "department";
            this.departmentDataGridViewTextBoxColumn.HeaderText = "Department";
            this.departmentDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.departmentDataGridViewTextBoxColumn.Name = "departmentDataGridViewTextBoxColumn";
            this.departmentDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // positionDataGridViewTextBoxColumn
            // 
            this.positionDataGridViewTextBoxColumn.DataPropertyName = "position";
            this.positionDataGridViewTextBoxColumn.HeaderText = "Position";
            this.positionDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.positionDataGridViewTextBoxColumn.Name = "positionDataGridViewTextBoxColumn";
            this.positionDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // departmentidDataGridViewTextBoxColumn
            // 
            this.departmentidDataGridViewTextBoxColumn.DataPropertyName = "department_id";
            this.departmentidDataGridViewTextBoxColumn.HeaderText = "department_id";
            this.departmentidDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.departmentidDataGridViewTextBoxColumn.Name = "departmentidDataGridViewTextBoxColumn";
            this.departmentidDataGridViewTextBoxColumn.ReadOnly = true;
            this.departmentidDataGridViewTextBoxColumn.Visible = false;
            // 
            // joblevelidDataGridViewTextBoxColumn
            // 
            this.joblevelidDataGridViewTextBoxColumn.DataPropertyName = "job_level_id";
            this.joblevelidDataGridViewTextBoxColumn.HeaderText = "job_level_id";
            this.joblevelidDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.joblevelidDataGridViewTextBoxColumn.Name = "joblevelidDataGridViewTextBoxColumn";
            this.joblevelidDataGridViewTextBoxColumn.ReadOnly = true;
            this.joblevelidDataGridViewTextBoxColumn.Visible = false;
            // 
            // supervisorjobidDataGridViewTextBoxColumn
            // 
            this.supervisorjobidDataGridViewTextBoxColumn.DataPropertyName = "supervisor_job_id";
            this.supervisorjobidDataGridViewTextBoxColumn.HeaderText = "supervisor_job_id";
            this.supervisorjobidDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.supervisorjobidDataGridViewTextBoxColumn.Name = "supervisorjobidDataGridViewTextBoxColumn";
            this.supervisorjobidDataGridViewTextBoxColumn.ReadOnly = true;
            this.supervisorjobidDataGridViewTextBoxColumn.Visible = false;
            // 
            // jobBindingSource
            // 
            this.jobBindingSource.DataSource = typeof(EsemkaCorporation3.job);
            // 
            // JobPromotionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(707, 637);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.txtJobLevel);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtPosition);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtDepartmenet);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Name = "JobPromotionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Promotion";
            this.Load += new System.EventHandler(this.JobPromotionForm_Load);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgPromotion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtJobLevel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDepartmenet;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgPromotion;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn departmentDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn positionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewButtonColumn ApplyColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn departmentidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn joblevelidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn supervisorjobidDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource jobBindingSource;
    }
}