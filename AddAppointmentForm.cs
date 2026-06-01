using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace ProjectGR1
{
    public partial class AddAppointmentForm : Form
    {
        private string connString = DbConfig.ConnectionString;

        public AddAppointmentForm()
        {
            InitializeComponent();
            LoadPatients();
            LoadDoctors();
        }

        private void LoadPatients()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(
                        "SELECT patient_id, last_name || ' ' || first_name || ' ' || COALESCE(middle_name, '') AS fio FROM patients ORDER BY last_name", conn))
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        cmbPatient.DisplayMember = "fio";
                        cmbPatient.ValueMember = "patient_id";
                        cmbPatient.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки пациентов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadDoctors()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(
                        "SELECT doctor_id, last_name || ' ' || first_name || ' (' || specialization || ')' AS fio FROM doctors ORDER BY last_name", conn))
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        cmbDoctor.DisplayMember = "fio";
                        cmbDoctor.ValueMember = "doctor_id";
                        cmbDoctor.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки врачей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null || cmbDoctor.SelectedValue == null)
            {
                MessageBox.Show("Выберите пациента и врача!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO appointments (patient_id, doctor_id, appointment_date, complaints, status)
                                     VALUES (@pid, @did, @date, @complaints, @status)";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", (int)cmbPatient.SelectedValue);
                        cmd.Parameters.AddWithValue("@did", (int)cmbDoctor.SelectedValue);
                        cmd.Parameters.AddWithValue("@date", dtpAppointment.Value);
                        cmd.Parameters.AddWithValue("@complaints", string.IsNullOrEmpty(txtComplaints.Text.Trim()) ? (object)DBNull.Value : txtComplaints.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Приём добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
