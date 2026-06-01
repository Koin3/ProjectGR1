using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectGR1
{
    public partial class Login67 : Form
    {
        private string connectionString = DbConfig.ConnectionString;

        public Login67()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            txtError.Visible = false;

            if (username == "" || password == "")
            {
                ShowError("Введите логин и пароль");
                return;
            }

            // Хешируем введенный пароль
            string hashedPassword = PasswordHasher.HashPassword(password);

            // Подключаемся к базе
            NpgsqlConnection conn = new NpgsqlConnection(connectionString);

            try
            {
                conn.Open();

                // Ищем пользователя в базе
                string query = "SELECT user_id, password_text, role FROM users WHERE username = @username";
                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);

                NpgsqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int userId = Convert.ToInt32(reader["user_id"]);
                    string dbPassword = Convert.ToString(reader["password_text"]).Trim();
                    string userRole = Convert.ToString(reader["role"]).Trim();

                    if (dbPassword == hashedPassword)
                    {
                        UserSession.SuccessLogin(userId, username, userRole);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        ShowError("Неверные логин или пароль");
                        txtPassword.Clear();
                    }
                }
                else
                {
                    ShowError("Неверные логин или пароль");
                    txtPassword.Clear();
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка подключения к БД: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm(false);
            regForm.ShowDialog();
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visible = true;
        }
    }
}
