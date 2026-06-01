namespace ProjectGR1
{
    partial class ViewAppointmentForm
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
            this.lblAppointmentInfo = new System.Windows.Forms.Label();
            this.groupDiagnosis = new System.Windows.Forms.GroupBox();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.txtSymptoms = new System.Windows.Forms.TextBox();
            this.btnAddDiagnosis = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvDiagnoses = new System.Windows.Forms.DataGridView();
            this.groupPrescriptions = new System.Windows.Forms.GroupBox();
            this.txtMedication = new System.Windows.Forms.TextBox();
            this.txtDosage = new System.Windows.Forms.TextBox();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.txtPrescriptionNotes = new System.Windows.Forms.TextBox();
            this.btnAddPrescription = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvPrescriptions = new System.Windows.Forms.DataGridView();
            this.cmbEditStatus = new System.Windows.Forms.ComboBox();
            this.btnSaveStatus = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupDiagnosis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiagnoses)).BeginInit();
            this.groupPrescriptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptions)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAppointmentInfo
            // 
            this.lblAppointmentInfo.Location = new System.Drawing.Point(12, 9);
            this.lblAppointmentInfo.Name = "lblAppointmentInfo";
            this.lblAppointmentInfo.Size = new System.Drawing.Size(660, 40);
            this.lblAppointmentInfo.TabIndex = 0;
            this.lblAppointmentInfo.Text = "Загрузка...";
            // 
            // groupDiagnosis
            // 
            this.groupDiagnosis.Controls.Add(this.lblStatus);
            this.groupDiagnosis.Controls.Add(this.txtDiagnosis);
            this.groupDiagnosis.Controls.Add(this.cmbEditStatus);
            this.groupDiagnosis.Controls.Add(this.btnSaveStatus);
            this.groupDiagnosis.Controls.Add(this.txtSymptoms);
            this.groupDiagnosis.Controls.Add(this.btnAddDiagnosis);
            this.groupDiagnosis.Controls.Add(this.label1);
            this.groupDiagnosis.Controls.Add(this.label2);
            this.groupDiagnosis.Controls.Add(this.dgvDiagnoses);
            this.groupDiagnosis.Location = new System.Drawing.Point(12, 55);
            this.groupDiagnosis.Name = "groupDiagnosis";
            this.groupDiagnosis.Size = new System.Drawing.Size(330, 390);
            this.groupDiagnosis.TabIndex = 1;
            this.groupDiagnosis.TabStop = false;
            this.groupDiagnosis.Text = "Диагнозы";
            // 
            // txtDiagnosis
            // 
            this.txtDiagnosis.Location = new System.Drawing.Point(10, 35);
            this.txtDiagnosis.Name = "txtDiagnosis";
            this.txtDiagnosis.Size = new System.Drawing.Size(310, 20);
            this.txtDiagnosis.TabIndex = 0;
            // 
            // txtSymptoms
            // 
            this.txtSymptoms.Location = new System.Drawing.Point(10, 78);
            this.txtSymptoms.Multiline = true;
            this.txtSymptoms.Name = "txtSymptoms";
            this.txtSymptoms.Size = new System.Drawing.Size(310, 40);
            this.txtSymptoms.TabIndex = 1;
            // 
            // btnAddDiagnosis
            // 
            this.btnAddDiagnosis.Location = new System.Drawing.Point(10, 127);
            this.btnAddDiagnosis.Name = "btnAddDiagnosis";
            this.btnAddDiagnosis.Size = new System.Drawing.Size(150, 28);
            this.btnAddDiagnosis.TabIndex = 2;
            this.btnAddDiagnosis.Text = "Добавить диагноз";
            this.btnAddDiagnosis.UseVisualStyleBackColor = true;
            this.btnAddDiagnosis.Click += new System.EventHandler(this.btnAddDiagnosis_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Диагноз:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Симптомы:";
            // 
            // dgvDiagnoses
            // 
            this.dgvDiagnoses.AllowUserToAddRows = false;
            this.dgvDiagnoses.AllowUserToDeleteRows = false;
            this.dgvDiagnoses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiagnoses.Location = new System.Drawing.Point(10, 161);
            this.dgvDiagnoses.Name = "dgvDiagnoses";
            this.dgvDiagnoses.ReadOnly = true;
            this.dgvDiagnoses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiagnoses.Size = new System.Drawing.Size(310, 185);
            this.dgvDiagnoses.TabIndex = 6;
            // 
            // groupPrescriptions
            // 
            this.groupPrescriptions.Controls.Add(this.txtMedication);
            this.groupPrescriptions.Controls.Add(this.txtDosage);
            this.groupPrescriptions.Controls.Add(this.txtDuration);
            this.groupPrescriptions.Controls.Add(this.txtPrescriptionNotes);
            this.groupPrescriptions.Controls.Add(this.btnAddPrescription);
            this.groupPrescriptions.Controls.Add(this.label3);
            this.groupPrescriptions.Controls.Add(this.label4);
            this.groupPrescriptions.Controls.Add(this.label5);
            this.groupPrescriptions.Controls.Add(this.label6);
            this.groupPrescriptions.Controls.Add(this.dgvPrescriptions);
            this.groupPrescriptions.Location = new System.Drawing.Point(350, 55);
            this.groupPrescriptions.Name = "groupPrescriptions";
            this.groupPrescriptions.Size = new System.Drawing.Size(330, 390);
            this.groupPrescriptions.TabIndex = 2;
            this.groupPrescriptions.TabStop = false;
            this.groupPrescriptions.Text = "Рецепты";
            // 
            // txtMedication
            // 
            this.txtMedication.Location = new System.Drawing.Point(10, 35);
            this.txtMedication.Name = "txtMedication";
            this.txtMedication.Size = new System.Drawing.Size(310, 20);
            this.txtMedication.TabIndex = 0;
            // 
            // txtDosage
            // 
            this.txtDosage.Location = new System.Drawing.Point(10, 75);
            this.txtDosage.Name = "txtDosage";
            this.txtDosage.Size = new System.Drawing.Size(150, 20);
            this.txtDosage.TabIndex = 1;
            // 
            // txtDuration
            // 
            this.txtDuration.Location = new System.Drawing.Point(170, 75);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(150, 20);
            this.txtDuration.TabIndex = 2;
            // 
            // txtPrescriptionNotes
            // 
            this.txtPrescriptionNotes.Location = new System.Drawing.Point(10, 115);
            this.txtPrescriptionNotes.Multiline = true;
            this.txtPrescriptionNotes.Name = "txtPrescriptionNotes";
            this.txtPrescriptionNotes.Size = new System.Drawing.Size(310, 40);
            this.txtPrescriptionNotes.TabIndex = 3;
            // 
            // btnAddPrescription
            // 
            this.btnAddPrescription.Location = new System.Drawing.Point(10, 160);
            this.btnAddPrescription.Name = "btnAddPrescription";
            this.btnAddPrescription.Size = new System.Drawing.Size(150, 28);
            this.btnAddPrescription.TabIndex = 4;
            this.btnAddPrescription.Text = "Добавить рецепт";
            this.btnAddPrescription.UseVisualStyleBackColor = true;
            this.btnAddPrescription.Click += new System.EventHandler(this.btnAddPrescription_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Название лекарства:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Дозировка:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(167, 62);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Длительность:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 102);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "Примечание:";
            // 
            // dgvPrescriptions
            // 
            this.dgvPrescriptions.AllowUserToAddRows = false;
            this.dgvPrescriptions.AllowUserToDeleteRows = false;
            this.dgvPrescriptions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrescriptions.Location = new System.Drawing.Point(10, 195);
            this.dgvPrescriptions.Name = "dgvPrescriptions";
            this.dgvPrescriptions.ReadOnly = true;
            this.dgvPrescriptions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrescriptions.Size = new System.Drawing.Size(310, 185);
            this.dgvPrescriptions.TabIndex = 9;
            // 
            // cmbEditStatus
            // 
            this.cmbEditStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEditStatus.FormattingEnabled = true;
            this.cmbEditStatus.Items.AddRange(new object[] {
            "Запланирован",
            "Завершён",
            "Отменён"});
            this.cmbEditStatus.Location = new System.Drawing.Point(71, 359);
            this.cmbEditStatus.Name = "cmbEditStatus";
            this.cmbEditStatus.Size = new System.Drawing.Size(130, 21);
            this.cmbEditStatus.TabIndex = 10;
            // 
            // btnSaveStatus
            // 
            this.btnSaveStatus.Location = new System.Drawing.Point(220, 359);
            this.btnSaveStatus.Name = "btnSaveStatus";
            this.btnSaveStatus.Size = new System.Drawing.Size(100, 25);
            this.btnSaveStatus.TabIndex = 11;
            this.btnSaveStatus.Text = "Изменить статус";
            this.btnSaveStatus.UseVisualStyleBackColor = true;
            this.btnSaveStatus.Click += new System.EventHandler(this.btnSaveStatus_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(7, 362);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(44, 13);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "Статус:";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(290, 455);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 28);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ViewAppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(694, 495);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.groupPrescriptions);
            this.Controls.Add(this.groupDiagnosis);
            this.Controls.Add(this.lblAppointmentInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "ViewAppointmentForm";
            this.Text = "Просмотр приёма";
            this.groupDiagnosis.ResumeLayout(false);
            this.groupDiagnosis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiagnoses)).EndInit();
            this.groupPrescriptions.ResumeLayout(false);
            this.groupPrescriptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptions)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblAppointmentInfo;
        private System.Windows.Forms.GroupBox groupDiagnosis;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.TextBox txtSymptoms;
        private System.Windows.Forms.Button btnAddDiagnosis;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvDiagnoses;

        private System.Windows.Forms.GroupBox groupPrescriptions;
        private System.Windows.Forms.TextBox txtMedication;
        private System.Windows.Forms.TextBox txtDosage;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.TextBox txtPrescriptionNotes;
        private System.Windows.Forms.Button btnAddPrescription;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvPrescriptions;

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ComboBox cmbEditStatus;
        private System.Windows.Forms.Button btnSaveStatus;
        private System.Windows.Forms.Label lblStatus;
    }
}
