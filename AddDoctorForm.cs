using System;
using System.Windows.Forms;
using Npgsql;

namespace ProjectGR1
{
    public partial class AddDoctorForm : Form
    {
        private string connString = DbConfig.ConnectionString;
        private int? editDoctorId = null;

        public AddDoctorForm()
        {
            InitializeComponent();
            this.Text = "Добавление врача";
        }

        public AddDoctorForm(int id, string lastName, string firstName, string middleName,
                             string specialization, string phone, string email)
        {
            InitializeComponent();
            this.editDoctorId = id;
            this.Text = "Редактирование врача";
            this.btnSave.Text = "Обновить";

            txtLastName.Text = lastName;
            txtFirstName.Text = firstName;
            txtMiddleName.Text = middleName;
            txtSpecialization.Text = specialization;
            txtPhone.Text = phone;
            txtEmail.Text = email;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLastName.Text.Trim()) ||
                string.IsNullOrEmpty(txtFirstName.Text.Trim()) ||
                string.IsNullOrEmpty(txtSpecialization.Text.Trim()))
            {
                MessageBox.Show("Фамилия, Имя и Специализация обязательны!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query;
                    if (editDoctorId == null)
                        query = "INSERT INTO doctors (last_name, first_name, middle_name, specialization, phone, email) VALUES (@ln, @fn, @mn, @spec, @ph, @em)";
                    else
                        query = "UPDATE doctors SET last_name=@ln, first_name=@fn, middle_name=@mn, specialization=@spec, phone=@ph, email=@em WHERE doctor_id=@id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@mn", string.IsNullOrEmpty(txtMiddleName.Text.Trim()) ? (object)DBNull.Value : txtMiddleName.Text.Trim());
                        cmd.Parameters.AddWithValue("@spec", txtSpecialization.Text.Trim());
                        cmd.Parameters.AddWithValue("@ph", string.IsNullOrEmpty(txtPhone.Text.Trim()) ? (object)DBNull.Value : txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@em", string.IsNullOrEmpty(txtEmail.Text.Trim()) ? (object)DBNull.Value : txtEmail.Text.Trim());

                        if (editDoctorId != null)
                            cmd.Parameters.AddWithValue("@id", editDoctorId);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(editDoctorId == null ? "Врач добавлен!" : "Данные обновлены!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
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
