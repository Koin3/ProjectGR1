using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace ProjectGR1
{
    public partial class ViewAppointmentForm : Form
    {
        private string connString = DbConfig.ConnectionString;
        private int appointmentId;

        public ViewAppointmentForm(int appointmentId)
        {
            InitializeComponent();
            this.appointmentId = appointmentId;
            LoadAppointmentInfo();
            LoadDiagnoses();
            LoadPrescriptions();
        }

        private void LoadAppointmentInfo()
        {
            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                string query = @"
                    SELECT a.appointment_date, a.complaints, a.status,
                           p.last_name || ' ' || p.first_name AS patient,
                           d.last_name || ' ' || d.first_name AS doctor
                    FROM appointments a
                    JOIN patients p ON a.patient_id = p.patient_id
                    JOIN doctors d ON a.doctor_id = d.doctor_id
                    WHERE a.appointment_id = @id";

                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", appointmentId);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    DateTime dt = reader.GetDateTime(0);
                    string complaints = reader.IsDBNull(1) ? "—" : reader.GetString(1);
                    string status = reader.GetString(2);
                    string patient = reader.GetString(3);
                    string doctor = reader.GetString(4);

                    lblAppointmentInfo.Text = $"Пациент: {patient} | Врач: {doctor}\n" +
                                              $"Дата: {dt:dd.MM.yyyy HH:mm} | Статус: {status}\n" +
                                              $"Жалобы: {complaints}";

                    // Устанавливаем текущий статус в комбобокс
                    if (cmbEditStatus.Items.Contains(status))
                        cmbEditStatus.SelectedItem = status;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void LoadDiagnoses()
        {
            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                string query = @"
                    SELECT history_id AS ""ID"",
                           diagnosis_text AS ""Диагноз"",
                           symptoms AS ""Симптомы""
                    FROM medical_history
                    WHERE appointment_id = @id
                    ORDER BY history_id";

                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", appointmentId);
                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvDiagnoses.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void LoadPrescriptions()
        {
            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                string query = @"
                    SELECT prescription_id AS ""ID"",
                           medication_name AS ""Лекарство"",
                           dosage AS ""Дозировка"",
                           duration AS ""Длительность"",
                           notes AS ""Примечание""
                    FROM prescriptions
                    WHERE appointment_id = @id
                    ORDER BY prescription_id";

                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", appointmentId);
                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvPrescriptions.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnAddDiagnosis_Click(object sender, EventArgs e)
        {
            string diagnosis = txtDiagnosis.Text.Trim();
            string symptoms = txtSymptoms.Text.Trim();

            if (diagnosis == "" && symptoms == "")
            {
                MessageBox.Show("Введите диагноз или симптомы!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                string query = "INSERT INTO medical_history (appointment_id, diagnosis_text, symptoms) VALUES (@aid, @diag, @symp)";
                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@aid", appointmentId);
                cmd.Parameters.AddWithValue("@diag", diagnosis == "" ? (object)DBNull.Value : diagnosis);
                cmd.Parameters.AddWithValue("@symp", symptoms == "" ? (object)DBNull.Value : symptoms);
                cmd.ExecuteNonQuery();

                txtDiagnosis.Clear();
                txtSymptoms.Clear();
                LoadDiagnoses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnAddPrescription_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMedication.Text.Trim()))
            {
                MessageBox.Show("Введите название лекарства!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                string query = "INSERT INTO prescriptions (appointment_id, medication_name, dosage, duration, notes) VALUES (@aid, @med, @dos, @dur, @notes)";
                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@aid", appointmentId);
                cmd.Parameters.AddWithValue("@med", txtMedication.Text.Trim());
                cmd.Parameters.AddWithValue("@dos", string.IsNullOrEmpty(txtDosage.Text.Trim()) ? (object)DBNull.Value : txtDosage.Text.Trim());
                cmd.Parameters.AddWithValue("@dur", string.IsNullOrEmpty(txtDuration.Text.Trim()) ? (object)DBNull.Value : txtDuration.Text.Trim());
                cmd.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(txtPrescriptionNotes.Text.Trim()) ? (object)DBNull.Value : txtPrescriptionNotes.Text.Trim());
                cmd.ExecuteNonQuery();

                MessageBox.Show("Рецепт добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMedication.Clear();
                txtDosage.Clear();
                txtDuration.Clear();
                txtPrescriptionNotes.Clear();
                LoadPrescriptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnSaveStatus_Click(object sender, EventArgs e)
        {
            string newStatus = cmbEditStatus.SelectedItem.ToString();

            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("UPDATE appointments SET status = @status WHERE appointment_id = @id", conn);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@id", appointmentId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Статус обновлён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointmentInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
