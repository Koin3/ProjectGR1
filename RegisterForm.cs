using System;
using System.Windows.Forms;
using Npgsql;

namespace ProjectGR1
{
    public partial class RegisterForm : Form
    {
        private string connString = DbConfig.ConnectionString;
        private bool isAdminMode;

        public RegisterForm() : this(false) { }

        public RegisterForm(bool adminMode)
        {
            InitializeComponent();
            isAdminMode = adminMode;
            cmbRole.SelectedIndex = 0;
            lblRole.Visible = adminMode;
            cmbRole.Visible = adminMode;
            if (!adminMode)
            {
                this.Height -= 40;
                btnRegisterUser.Top -= 40;
                txtRegError.Top -= 40;
                this.Text = "Регистрация";
            }
        }

        private void btnRegisterUser_Click(object sender, EventArgs e)
        {
            string username = txtRegUsername.Text.Trim();
            string password = txtRegPassword.Text.Trim();
            string confirm = txtRegConfirm.Text.Trim();
            string role = isAdminMode ? cmbRole.SelectedItem?.ToString() : "Регистратор";

            txtRegError.Visible = false;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Заполните логин и пароль");
                return;
            }

            if (password != confirm)
            {
                ShowError("Пароли не совпадают");
                return;
            }

            if (password.Length < 4)
            {
                ShowError("Пароль должен быть минимум 4 символа");
                return;
            }

            string hashedPassword = PasswordHasher.HashPassword(password);

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO users (username, password_text, role) VALUES (@user, @pass, @role)";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", hashedPassword);
                        cmd.Parameters.AddWithValue("@role", role);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Пользователь {username} создан! Роль: {role}", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (PostgresException ex) when (ex.SqlState == "23505")
                {
                    ShowError("Этот логин уже занят");
                }
                catch (Exception ex)
                {
                    ShowError($"Ошибка: {ex.Message}");
                }
            }
        }

        private void txt_Enter(object sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.TextBox tb)
                tb.BackColor = System.Drawing.Color.FromArgb(235, 245, 255);
        }

        private void txt_Leave(object sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.TextBox tb)
                tb.BackColor = System.Drawing.Color.White;
        }

        private void ShowError(string msg)
        {
            txtRegError.Text = msg;
            txtRegError.Visible = true;
        }
    }
}
