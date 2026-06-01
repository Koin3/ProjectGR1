namespace ProjectGR1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvPatients = new System.Windows.Forms.DataGridView();
            this.btnAddPatient = new System.Windows.Forms.Button();
            this.btnEditPatient = new System.Windows.Forms.Button();
            this.btnDeletePatient = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvDoctors = new System.Windows.Forms.DataGridView();
            this.btnAddDoctor = new System.Windows.Forms.Button();
            this.btnEditDoctor = new System.Windows.Forms.Button();
            this.btnDeleteDoctor = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.btnAddAppointment = new System.Windows.Forms.Button();
            this.btnViewAppointment = new System.Windows.Forms.Button();
            this.btnDeleteAppointment = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.cmbHistoryPatient = new System.Windows.Forms.ComboBox();
            this.lblHistoryPatient = new System.Windows.Forms.Label();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.cmbRoleChange = new System.Windows.Forms.ComboBox();
            this.btnApplyRole = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.btnExportReport = new System.Windows.Forms.Button();
            this.btnOpenRegister = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(960, 400);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvPatients);
            this.tabPage1.Controls.Add(this.btnAddPatient);
            this.tabPage1.Controls.Add(this.btnEditPatient);
            this.tabPage1.Controls.Add(this.btnDeletePatient);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(952, 374);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Пациенты";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvPatients
            // 
            this.dgvPatients.AllowUserToAddRows = false;
            this.dgvPatients.AllowUserToDeleteRows = false;
            this.dgvPatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatients.Location = new System.Drawing.Point(0, 0);
            this.dgvPatients.MultiSelect = false;
            this.dgvPatients.Name = "dgvPatients";
            this.dgvPatients.ReadOnly = true;
            this.dgvPatients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatients.Size = new System.Drawing.Size(952, 340);
            this.dgvPatients.TabIndex = 0;
            // 
            // btnAddPatient
            // 
            this.btnAddPatient.Location = new System.Drawing.Point(6, 346);
            this.btnAddPatient.Name = "btnAddPatient";
            this.btnAddPatient.Size = new System.Drawing.Size(100, 25);
            this.btnAddPatient.TabIndex = 1;
            this.btnAddPatient.Text = "Добавить";
            this.btnAddPatient.UseVisualStyleBackColor = true;
            this.btnAddPatient.Click += new System.EventHandler(this.btnAddPatient_Click);
            // 
            // btnEditPatient
            // 
            this.btnEditPatient.Location = new System.Drawing.Point(112, 346);
            this.btnEditPatient.Name = "btnEditPatient";
            this.btnEditPatient.Size = new System.Drawing.Size(100, 25);
            this.btnEditPatient.TabIndex = 2;
            this.btnEditPatient.Text = "Изменить";
            this.btnEditPatient.UseVisualStyleBackColor = true;
            this.btnEditPatient.Click += new System.EventHandler(this.btnEditPatient_Click);
            // 
            // btnDeletePatient
            // 
            this.btnDeletePatient.Location = new System.Drawing.Point(218, 346);
            this.btnDeletePatient.Name = "btnDeletePatient";
            this.btnDeletePatient.Size = new System.Drawing.Size(100, 25);
            this.btnDeletePatient.TabIndex = 3;
            this.btnDeletePatient.Text = "Удалить";
            this.btnDeletePatient.UseVisualStyleBackColor = true;
            this.btnDeletePatient.Click += new System.EventHandler(this.btnDeletePatient_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvDoctors);
            this.tabPage2.Controls.Add(this.btnAddDoctor);
            this.tabPage2.Controls.Add(this.btnEditDoctor);
            this.tabPage2.Controls.Add(this.btnDeleteDoctor);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(952, 374);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Врачи";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvDoctors
            // 
            this.dgvDoctors.AllowUserToAddRows = false;
            this.dgvDoctors.AllowUserToDeleteRows = false;
            this.dgvDoctors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoctors.Location = new System.Drawing.Point(0, 0);
            this.dgvDoctors.MultiSelect = false;
            this.dgvDoctors.Name = "dgvDoctors";
            this.dgvDoctors.ReadOnly = true;
            this.dgvDoctors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoctors.Size = new System.Drawing.Size(952, 340);
            this.dgvDoctors.TabIndex = 0;
            // 
            // btnAddDoctor
            // 
            this.btnAddDoctor.Location = new System.Drawing.Point(6, 346);
            this.btnAddDoctor.Name = "btnAddDoctor";
            this.btnAddDoctor.Size = new System.Drawing.Size(100, 25);
            this.btnAddDoctor.TabIndex = 1;
            this.btnAddDoctor.Text = "Добавить";
            this.btnAddDoctor.UseVisualStyleBackColor = true;
            this.btnAddDoctor.Click += new System.EventHandler(this.btnAddDoctor_Click);
            // 
            // btnEditDoctor
            // 
            this.btnEditDoctor.Location = new System.Drawing.Point(112, 346);
            this.btnEditDoctor.Name = "btnEditDoctor";
            this.btnEditDoctor.Size = new System.Drawing.Size(100, 25);
            this.btnEditDoctor.TabIndex = 2;
            this.btnEditDoctor.Text = "Изменить";
            this.btnEditDoctor.UseVisualStyleBackColor = true;
            this.btnEditDoctor.Click += new System.EventHandler(this.btnEditDoctor_Click);
            // 
            // btnDeleteDoctor
            // 
            this.btnDeleteDoctor.Location = new System.Drawing.Point(218, 346);
            this.btnDeleteDoctor.Name = "btnDeleteDoctor";
            this.btnDeleteDoctor.Size = new System.Drawing.Size(100, 25);
            this.btnDeleteDoctor.TabIndex = 3;
            this.btnDeleteDoctor.Text = "Удалить";
            this.btnDeleteDoctor.UseVisualStyleBackColor = true;
            this.btnDeleteDoctor.Click += new System.EventHandler(this.btnDeleteDoctor_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvAppointments);
            this.tabPage3.Controls.Add(this.btnAddAppointment);
            this.tabPage3.Controls.Add(this.btnViewAppointment);
            this.tabPage3.Controls.Add(this.btnDeleteAppointment);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(952, 374);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Приёмы";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointments.Location = new System.Drawing.Point(0, 0);
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(952, 340);
            this.dgvAppointments.TabIndex = 0;
            // 
            // btnAddAppointment
            // 
            this.btnAddAppointment.Location = new System.Drawing.Point(6, 346);
            this.btnAddAppointment.Name = "btnAddAppointment";
            this.btnAddAppointment.Size = new System.Drawing.Size(120, 25);
            this.btnAddAppointment.TabIndex = 1;
            this.btnAddAppointment.Text = "Новый приём";
            this.btnAddAppointment.UseVisualStyleBackColor = true;
            this.btnAddAppointment.Click += new System.EventHandler(this.btnAddAppointment_Click);
            // 
            // btnViewAppointment
            // 
            this.btnViewAppointment.Location = new System.Drawing.Point(132, 346);
            this.btnViewAppointment.Name = "btnViewAppointment";
            this.btnViewAppointment.Size = new System.Drawing.Size(150, 25);
            this.btnViewAppointment.TabIndex = 2;
            this.btnViewAppointment.Text = "Просмотр / Диагнозы";
            this.btnViewAppointment.UseVisualStyleBackColor = true;
            this.btnViewAppointment.Click += new System.EventHandler(this.btnViewAppointment_Click);
            // 
            // btnDeleteAppointment
            // 
            this.btnDeleteAppointment.Location = new System.Drawing.Point(288, 346);
            this.btnDeleteAppointment.Name = "btnDeleteAppointment";
            this.btnDeleteAppointment.Size = new System.Drawing.Size(100, 25);
            this.btnDeleteAppointment.TabIndex = 3;
            this.btnDeleteAppointment.Text = "Удалить";
            this.btnDeleteAppointment.UseVisualStyleBackColor = true;
            this.btnDeleteAppointment.Click += new System.EventHandler(this.btnDeleteAppointment_Click);
            // 
            // tabPage4
            //
            this.tabPage4.Controls.Add(this.cmbHistoryPatient);
            this.tabPage4.Controls.Add(this.lblHistoryPatient);
            this.tabPage4.Controls.Add(this.dgvHistory);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(952, 374);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "История болезни";
            this.tabPage4.UseVisualStyleBackColor = true;
            //
            // cmbHistoryPatient
            //
            this.cmbHistoryPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHistoryPatient.FormattingEnabled = true;
            this.cmbHistoryPatient.Location = new System.Drawing.Point(130, 5);
            this.cmbHistoryPatient.Name = "cmbHistoryPatient";
            this.cmbHistoryPatient.Size = new System.Drawing.Size(250, 21);
            this.cmbHistoryPatient.TabIndex = 1;
            this.cmbHistoryPatient.SelectedIndexChanged += new System.EventHandler(this.cmbHistoryPatient_SelectedIndexChanged);
            //
            // lblHistoryPatient
            //
            this.lblHistoryPatient.AutoSize = true;
            this.lblHistoryPatient.Location = new System.Drawing.Point(5, 8);
            this.lblHistoryPatient.Name = "lblHistoryPatient";
            this.lblHistoryPatient.Size = new System.Drawing.Size(119, 13);
            this.lblHistoryPatient.TabIndex = 2;
            this.lblHistoryPatient.Text = "Выберите пациента:";
            //
            // dgvHistory
            //
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Location = new System.Drawing.Point(0, 30);
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new System.Drawing.Size(952, 344);
            this.dgvHistory.TabIndex = 0;
            //
            // tabPage5
            //
            this.tabPage5.Controls.Add(this.btnDeleteUser);
            this.tabPage5.Controls.Add(this.lblUserRole);
            this.tabPage5.Controls.Add(this.cmbRoleChange);
            this.tabPage5.Controls.Add(this.btnApplyRole);
            this.tabPage5.Controls.Add(this.dgvUsers);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(952, 374);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Пользователи";
            this.tabPage5.UseVisualStyleBackColor = true;
            //
            // dgvUsers
            //
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(0, 0);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(952, 330);
            this.dgvUsers.TabIndex = 0;
            this.dgvUsers.SelectionChanged += new System.EventHandler(this.dgvUsers_SelectionChanged);
            //
            // cmbRoleChange
            //
            this.cmbRoleChange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoleChange.FormattingEnabled = true;
            this.cmbRoleChange.Items.AddRange(new object[] { "Администратор", "Врач", "Регистратор" });
            this.cmbRoleChange.Location = new System.Drawing.Point(80, 340);
            this.cmbRoleChange.Name = "cmbRoleChange";
            this.cmbRoleChange.Size = new System.Drawing.Size(140, 21);
            this.cmbRoleChange.TabIndex = 1;
            //
            // btnApplyRole
            //
            this.btnApplyRole.Location = new System.Drawing.Point(230, 338);
            this.btnApplyRole.Name = "btnApplyRole";
            this.btnApplyRole.Size = new System.Drawing.Size(130, 25);
            this.btnApplyRole.TabIndex = 2;
            this.btnApplyRole.Text = "Назначить роль";
            this.btnApplyRole.UseVisualStyleBackColor = true;
            this.btnApplyRole.Click += new System.EventHandler(this.btnApplyRole_Click);
            //
            // btnDeleteUser
            //
            this.btnDeleteUser.Location = new System.Drawing.Point(370, 338);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(100, 25);
            this.btnDeleteUser.TabIndex = 4;
            this.btnDeleteUser.Text = "Удалить";
            this.btnDeleteUser.UseVisualStyleBackColor = true;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            //
            // lblUserRole
            //
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Location = new System.Drawing.Point(10, 343);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(66, 13);
            this.lblUserRole.TabIndex = 3;
            this.lblUserRole.Text = "Новая роль:";
            //
            // btnExportReport
            //
            this.btnExportReport.Location = new System.Drawing.Point(22, 420);
            this.btnExportReport.Name = "btnExportReport";
            this.btnExportReport.Size = new System.Drawing.Size(140, 28);
            this.btnExportReport.TabIndex = 10;
            this.btnExportReport.Text = "Выгрузить выписку";
            this.btnExportReport.UseVisualStyleBackColor = true;
            this.btnExportReport.Click += new System.EventHandler(this.btnExportReport_Click);
            // 
            // btnOpenRegister
            // 
            this.btnOpenRegister.Location = new System.Drawing.Point(169, 420);
            this.btnOpenRegister.Name = "btnOpenRegister";
            this.btnOpenRegister.Size = new System.Drawing.Size(150, 28);
            this.btnOpenRegister.TabIndex = 11;
            this.btnOpenRegister.Text = "Рег. пользователей";
            this.btnOpenRegister.UseVisualStyleBackColor = true;
            this.btnOpenRegister.Click += new System.EventHandler(this.btnOpenRegister_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 461);
            this.Controls.Add(this.btnOpenRegister);
            this.Controls.Add(this.btnExportReport);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Учёт посещений";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dgvPatients;
        private System.Windows.Forms.Button btnAddPatient;
        private System.Windows.Forms.Button btnEditPatient;
        private System.Windows.Forms.Button btnDeletePatient;

        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvDoctors;
        private System.Windows.Forms.Button btnAddDoctor;
        private System.Windows.Forms.Button btnEditDoctor;
        private System.Windows.Forms.Button btnDeleteDoctor;

        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Button btnAddAppointment;
        private System.Windows.Forms.Button btnViewAppointment;
        private System.Windows.Forms.Button btnDeleteAppointment;

        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.ComboBox cmbHistoryPatient;
        private System.Windows.Forms.Label lblHistoryPatient;

        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.ComboBox cmbRoleChange;
        private System.Windows.Forms.Button btnApplyRole;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Label lblUserRole;

        private System.Windows.Forms.Button btnExportReport;
        private System.Windows.Forms.Button btnOpenRegister;
    }
}
