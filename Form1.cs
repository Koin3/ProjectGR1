using Npgsql;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ProjectGR1
{
    public partial class Form1 : Form
    {
        private string connString = DbConfig.ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadPatients();
            LoadDoctors();
            LoadAppointments();
            LoadPatientsHistory();
            LoadUsers();
            ApplyRoleRestrictions();
        }

        private void ApplyRoleRestrictions()
        {
            this.Text = $"Учёт посещений — Вы вошли как: {UserSession.Username} ({UserSession.Role})";

            bool isAdmin = UserSession.Role == "Администратор";
            bool isDoctor = UserSession.Role == "Врач";
            bool isRegistrator = UserSession.Role == "Регистратор";

            // Админ: всё
            // Врач: полный доступ (кроме управления пользователями)
            // Регистратор: только просмотр

            // Пациенты
            btnAddPatient.Enabled = isAdmin || isDoctor;
            btnEditPatient.Enabled = isAdmin || isDoctor;
            btnDeletePatient.Enabled = isAdmin;

            // Врачи
            btnAddDoctor.Enabled = isAdmin || isDoctor;
            btnEditDoctor.Enabled = isAdmin || isDoctor;
            btnDeleteDoctor.Enabled = isAdmin;

            // Приёмы
            btnAddAppointment.Enabled = isAdmin || isDoctor;
            btnViewAppointment.Enabled = isAdmin || isDoctor;
            btnDeleteAppointment.Enabled = isAdmin;

            // Глобальные
            btnOpenRegister.Visible = isAdmin;
            btnExportReport.Enabled = isAdmin || isDoctor;

            // Вкладка "Пользователи" — только админ
            tabControl1.TabPages.Remove(tabPage5);
            if (isAdmin)
                tabControl1.TabPages.Add(tabPage5);
        }

        // ==================== ПАЦИЕНТЫ ====================

        private void LoadPatients()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT patient_id AS ""ID"",
                            last_name AS ""Фамилия"", first_name AS ""Имя"", middle_name as ""Отчество"",
                            birth_date AS ""Дата рождения"", gender AS ""Пол"",
                            phone AS ""Телефон"", address AS ""Адрес"",
                            diagnosis_category AS ""Диагноз""
                            FROM patients ORDER BY last_name";
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvPatients.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки пациентов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            AddPatientForm addForm = new AddPatientForm();
            if (addForm.ShowDialog() == DialogResult.OK)
                LoadPatients();
        }

        private void btnEditPatient_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пациента в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow row = dgvPatients.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string lastName = row.Cells["Фамилия"].Value.ToString();
            string firstName = row.Cells["Имя"].Value.ToString();
            string middleName = row.Cells["Отчество"].Value != DBNull.Value ? row.Cells["Отчество"].Value.ToString() : "";
            DateTime birthDate = Convert.ToDateTime(row.Cells["Дата рождения"].Value);
            string gender = row.Cells["Пол"].Value != DBNull.Value ? row.Cells["Пол"].Value.ToString() : "";
            string phone = row.Cells["Телефон"].Value != DBNull.Value ? row.Cells["Телефон"].Value.ToString() : "";
            string address = row.Cells["Адрес"].Value != DBNull.Value ? row.Cells["Адрес"].Value.ToString() : "";
            string diagnosisCategory = row.Cells["Диагноз"].Value != DBNull.Value ? row.Cells["Диагноз"].Value.ToString() : "";

            AddPatientForm editForm = new AddPatientForm(id, lastName, firstName, middleName, birthDate, gender, phone, address, diagnosisCategory);
            if (editForm.ShowDialog() == DialogResult.OK)
                LoadPatients();
        }

        private void btnDeletePatient_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пациента в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Удалить пациента и все его записи?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int patientId = Convert.ToInt32(dgvPatients.SelectedRows[0].Cells["ID"].Value);
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM patients WHERE patient_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", patientId);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Пациент удалён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPatients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== ВРАЧИ ====================

        private void LoadDoctors()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT doctor_id AS ""ID"",
                            last_name AS ""Фамилия"", first_name AS ""Имя"", middle_name AS ""Отчество"",
                            specialization AS ""Специализация"", phone AS ""Телефон"", email AS ""Email""
                            FROM doctors ORDER BY last_name";
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvDoctors.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки врачей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddDoctor_Click(object sender, EventArgs e)
        {
            AddDoctorForm form = new AddDoctorForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadDoctors();
        }

        private void btnEditDoctor_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите врача в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow row = dgvDoctors.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["ID"].Value);
            AddDoctorForm form = new AddDoctorForm(
                id,
                row.Cells["Фамилия"].Value.ToString(),
                row.Cells["Имя"].Value.ToString(),
                row.Cells["Отчество"].Value != DBNull.Value ? row.Cells["Отчество"].Value.ToString() : "",
                row.Cells["Специализация"].Value.ToString(),
                row.Cells["Телефон"].Value != DBNull.Value ? row.Cells["Телефон"].Value.ToString() : "",
                row.Cells["Email"].Value != DBNull.Value ? row.Cells["Email"].Value.ToString() : ""
            );
            if (form.ShowDialog() == DialogResult.OK)
                LoadDoctors();
        }

        private void btnDeleteDoctor_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите врача в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Удалить врача?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(dgvDoctors.SelectedRows[0].Cells["ID"].Value);
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM doctors WHERE doctor_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Врач удалён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDoctors();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== ПРИЁМЫ ====================

        private void LoadAppointments()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                        SELECT a.appointment_id AS ""ID"",
                               p.last_name || ' ' || p.first_name AS ""Пациент"",
                               d.last_name || ' ' || SUBSTRING(d.first_name, 1, 1) || '.' AS ""Врач"",
                               a.appointment_date AS ""Дата приёма"",
                               a.complaints AS ""Жалобы"",
                               a.status AS ""Статус""
                        FROM appointments a
                        JOIN patients p ON a.patient_id = p.patient_id
                        JOIN doctors d ON a.doctor_id = d.doctor_id
                        ORDER BY a.appointment_date DESC";
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvAppointments.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки приёмов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            AddAppointmentForm form = new AddAppointmentForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadAppointments();
        }

        private void btnViewAppointment_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите приём в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int appointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["ID"].Value);
            ViewAppointmentForm form = new ViewAppointmentForm(appointmentId);
            form.ShowDialog();
        }

        private void btnDeleteAppointment_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите приём в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Удалить приём?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["ID"].Value);
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM appointments WHERE appointment_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Приём удалён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAppointments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== ИСТОРИЯ БОЛЕЗНИ ====================

        private void LoadPatientsHistory()
        {
            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(
                    "SELECT patient_id, last_name || ' ' || first_name || ' ' || COALESCE(middle_name, '') AS fio FROM patients ORDER BY last_name", conn);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                cmbHistoryPatient.DisplayMember = "fio";
                cmbHistoryPatient.ValueMember = "patient_id";
                cmbHistoryPatient.DataSource = dt;
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пациентов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void cmbHistoryPatient_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void LoadHistory()
        {
            if (cmbHistoryPatient.SelectedValue == null) return;

            int patientId = Convert.ToInt32(cmbHistoryPatient.SelectedValue);
            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                string query = @"
                    SELECT a.appointment_date AS ""Дата"",
                           d.last_name || ' ' || SUBSTRING(d.first_name, 1, 1) || '.' AS ""Врач"",
                           mh.diagnosis_text AS ""Диагноз"",
                           mh.symptoms AS ""Симптомы""
                    FROM appointments a
                    JOIN doctors d ON a.doctor_id = d.doctor_id
                    LEFT JOIN medical_history mh ON a.appointment_id = mh.appointment_id
                    WHERE a.patient_id = @pid
                    ORDER BY a.appointment_date DESC";

                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", patientId);
                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvHistory.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки истории: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        // ==================== ВЫГРУЗКА В TXT ====================

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пациента в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvPatients.SelectedRows[0];
            int patientId = Convert.ToInt32(row.Cells["ID"].Value);
            string patientFio = $"{row.Cells["Фамилия"].Value} {row.Cells["Имя"].Value} {row.Cells["Отчество"].Value}".Trim();

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовые файлы (*.txt)|*.txt";
                sfd.FileName = $"Выписка_{row.Cells["Фамилия"].Value}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                        {
                            conn.Open();

                            string historyQuery = @"
                                SELECT a.appointment_date,
                                       d.last_name || ' ' || SUBSTRING(d.first_name, 1, 1) || '.' as doctor,
                                       mh.diagnosis_text as diagnosis,
                                       mh.symptoms
                                FROM appointments a
                                JOIN doctors d ON a.doctor_id = d.doctor_id
                                LEFT JOIN medical_history mh ON a.appointment_id = mh.appointment_id
                                WHERE a.patient_id = @pId
                                ORDER BY a.appointment_date DESC";

                            using (StreamWriter writer = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                            {
                                writer.WriteLine("=======================================================================");
                                writer.WriteLine("                      МЕДИЦИНСКАЯ ВЫПИСКА ПАЦИЕНТА");
                                writer.WriteLine("=======================================================================");
                                writer.WriteLine($"ФИО Пациента:  {patientFio}");
                                writer.WriteLine($"Дата рождения: {Convert.ToDateTime(row.Cells["Дата рождения"].Value).ToShortDateString()}");
                                writer.WriteLine($"Телефон:       {row.Cells["Телефон"].Value}");
                                writer.WriteLine($"Адрес:         {row.Cells["Адрес"].Value}");
                                writer.WriteLine($"Диагноз:       {row.Cells["Диагноз"].Value}");
                                writer.WriteLine("-----------------------------------------------------------------------");
                                writer.WriteLine("ИСТОРИЯ ПРИЁМОВ И НАЗНАЧЕННОЕ ЛЕЧЕНИЕ:");
                                writer.WriteLine();

                                using (NpgsqlCommand cmd = new NpgsqlCommand(historyQuery, conn))
                                {
                                    cmd.Parameters.AddWithValue("@pId", patientId);
                                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        int counter = 1;
                                        if (!reader.HasRows)
                                            writer.WriteLine("  [История приёмов пуста]");

                                        while (reader.Read())
                                        {
                                            DateTime appDate = reader.GetDateTime(0);
                                            string docName = reader.GetString(1);
                                            string diagnosis = reader.IsDBNull(2) ? "—" : reader.GetString(2);
                                            string symptoms = reader.IsDBNull(3) ? "—" : reader.GetString(3);

                                            writer.WriteLine($"{counter++}. Дата посещения: {appDate:dd.MM.yyyy HH:mm}");
                                            writer.WriteLine($"   Лечащий врач:  {docName}");
                                            writer.WriteLine($"   Диагноз:       {diagnosis}");
                                            writer.WriteLine($"   Симптомы:      {symptoms}");
                                            writer.WriteLine("-----------------------------------------------------------------------");
                                        }
                                    }
                                }

                                writer.WriteLine();
                                writer.WriteLine($"Документ сформирован: {UserSession.Username} ({UserSession.Role})");
                                writer.WriteLine($"Дата выгрузки: {DateTime.Now:dd.MM.yyyy HH:mm}");
                                writer.WriteLine("=======================================================================");
                            }
                        }
                        MessageBox.Show("Медицинская выписка сохранена в файл!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ==================== РЕГИСТРАЦИЯ ПОЛЬЗОВАТЕЛЕЙ ====================

        private void btnOpenRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(adminMode: true);
            registerForm.ShowDialog();
        }

        // ==================== УПРАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯМИ ====================

        private void LoadUsers()
        {
            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(
                    "SELECT user_id AS \"ID\", username AS \"Логин\", role AS \"Роль\" FROM users ORDER BY user_id", conn);
                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvUsers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                string role = dgvUsers.SelectedRows[0].Cells["Роль"].Value.ToString();
                cmbRoleChange.SelectedItem = role;
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["ID"].Value);

            if (userId == UserSession.UserId)
            {
                MessageBox.Show("Вы не можете удалить самого себя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Удалить этого пользователя?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM users WHERE user_id = @id", conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Пользователь удалён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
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

        private void btnApplyRole_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["ID"].Value);
            string newRole = cmbRoleChange.SelectedItem.ToString();

            NpgsqlConnection conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("UPDATE users SET role = @role WHERE user_id = @id", conn);
                cmd.Parameters.AddWithValue("@role", newRole);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Роль изменена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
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
    }
}
