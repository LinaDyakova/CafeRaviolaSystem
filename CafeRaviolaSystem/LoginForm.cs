using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeRaviolaSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
        }

        private bool isPasswordVisible = false;

        private void pictureBoxEye_Click(object sender, EventArgs e)
        {
            if (isPasswordVisible)
            {
                // Переключаем на закрытый глаз и скрываем пароль
                pictureBoxEye.Image = Properties.Resources.eye_closed;
                txtPassword.PasswordChar = '*';
                isPasswordVisible = false;
            }
            else
            {
                // Переключаем на открытый глаз и показываем пароль
                pictureBoxEye.Image = Properties.Resources.eye_open;
                txtPassword.PasswordChar = '\0';
                isPasswordVisible = true;
            }
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            string query = "SELECT ИдентификаторРоли, ПолноеИмя FROM Пользователи WHERE Логин = @Login AND Пароль = @Password";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Login", login);
                    cmd.Parameters.AddWithValue("@Password", password);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int roleId = reader.GetInt32(0);
                        string fullName = reader.GetString(1);

                        MainForm mainForm = new MainForm(roleId, fullName);
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка авторизации: " + ex.Message);
                }
            }
        }
    }
}