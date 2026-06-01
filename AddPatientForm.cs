using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace ProjectGR1
{
    public partial class AddPatientForm : Form
    {
        private string connString = DbConfig.ConnectionString;

        // Сюда мы сохраним ID пациента, если мы РЕДАКТИРУЕМ. Если добавляем — тут будет null.
        private int? editPatientId = null;

        // Конструктор 1: Используется для ДОБАВЛЕНИЯ нового пациента
        public AddPatientForm()
        {
            InitializeComponent();
            this.Text = "Добавление нового пациента";
        }

        // Конструктор 2: Используется для ИЗМЕНЕНИЯ (передаем ID и старые данные)
        public AddPatientForm(int patientId, string lastName, string firstName, string middleName, DateTime birthDate, string gender, string phone, string address, string diagnosisCategory)
        {
            InitializeComponent();

            // Настраиваем форму под режим редактирования
            this.editPatientId = patientId;
            this.Text = "Редактирование данных пациента";
            btnSave.Text = "Обновить"; // Меняем текст на кнопке

            // Заполняем поля старыми данными из таблицы
            txtLastName.Text = lastName;
            txtFirstName.Text = firstName;
            txtMiddleName.Text = middleName;
            dtpBirthDate.Value = birthDate;
            cmbGender.SelectedItem = gender;
            txtPhone.Text = phone;
            txtAddress.Text = address;
            txtDiagnosisCategory.Text = diagnosisCategory;
        }
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLastName.Text.Trim()) || string.IsNullOrEmpty(txtFirstName.Text.Trim()))
            {
                MessageBox.Show("Поля 'Фамилия' и 'Имя' обязательны!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "";

                    // Если editPatientId пустой — делаем INSERT (Добавление), если есть ID — делаем UPDATE (Изменение)
                    if (editPatientId == null)
                    {
                        query = "INSERT INTO patients (last_name, first_name, middle_name, birth_date, gender, phone, address, diagnosis_category) " +
                                "VALUES (@ln, @fn, @mn, @bd, @g, @p, @a, @dc)";
                    }
                    else
                    {
                        query = "UPDATE patients SET last_name=@ln, first_name=@fn, middle_name=@mn, " +
                                "birth_date=@bd, gender=@g, phone=@p, address=@a, diagnosis_category=@dc WHERE patient_id=@id";
                    }

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@mn", string.IsNullOrEmpty(txtMiddleName.Text.Trim()) ? (object)DBNull.Value : txtMiddleName.Text.Trim());
                        cmd.Parameters.AddWithValue("@bd", dtpBirthDate.Value.Date);
                        cmd.Parameters.AddWithValue("@g", cmbGender.SelectedItem != null ? cmbGender.SelectedItem.ToString() : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@p", string.IsNullOrEmpty(txtPhone.Text.Trim()) ? (object)DBNull.Value : txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@a", string.IsNullOrEmpty(txtAddress.Text.Trim()) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@dc", string.IsNullOrEmpty(txtDiagnosisCategory.Text.Trim()) ? (object)DBNull.Value : txtDiagnosisCategory.Text.Trim());

                        if (editPatientId != null)
                        {
                            cmd.Parameters.AddWithValue("@id", editPatientId);
                        }

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(editPatientId == null ? "Пациент добавлен!" : "Данные обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка работы с БД: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Событие для кнопки "Отмена"
        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}