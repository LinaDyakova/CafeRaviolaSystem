using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CafeRaviolaSystem
{
    public partial class UsersForm : Form
    {
        private int userRoleId;
        private int currentUserId = -1;
        private bool isPasswordVisible = false;
        private bool isPasswordLoaded = false; // Флаг, указывающий загружен ли реальный пароль
        private string originalPassword = ""; // Для хранения реального пароля

        public UsersForm(int roleId)
        {
            InitializeComponent();
            userRoleId = roleId;

            // Проверка прав доступа (только администратор)
            if (userRoleId != 2)
            {
                MessageBox.Show("У вас нет доступа к этой форме");
                this.DialogResult = DialogResult.Cancel; // Устанавливаем результат диалога
                return;
            }
            // Инициализация иконки глаза
            pictureBoxEye.Image = Properties.Resources.eye_closed;
            txtPassword.PasswordChar = '*';
            pictureBoxEye.Cursor = Cursors.Hand;
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
            LoadRoles();
        }

        private void LoadUsers()
        {
            string query = "SELECT u.ИдентификаторПользователя, u.Логин, u.ПолноеИмя, r.НазваниеРоли " +
                           "FROM Пользователи u " +
                           "JOIN Роли r ON u.ИдентификаторРоли = r.ИдентификаторРоли";

            dgvUsers.DataSource = DatabaseHelper.ExecuteQuery(query);
        }

        private void LoadRoles()
        {
            string query = "SELECT ИдентификаторРоли, НазваниеРоли FROM Роли";
            DataTable roles = DatabaseHelper.ExecuteQuery(query);

            cbRole.DataSource = roles;
            cbRole.DisplayMember = "НазваниеРоли";
            cbRole.ValueMember = "ИдентификаторРоли";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;
            string fullName = txtFullName.Text;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fullName) ||
                cbRole.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            int roleId = (int)cbRole.SelectedValue;

            string query = "INSERT INTO Пользователи (Логин, Пароль, ПолноеИмя, ИдентификаторРоли) " +
                           "VALUES (@Login, @Password, @FullName, @RoleID)";

            SqlParameter[] parameters = {
                new SqlParameter("@Login", login),
                new SqlParameter("@Password", password),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@RoleID", roleId)
            };

            if (DatabaseHelper.ExecuteParameterizedNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Пользователь добавлен");
                LoadUsers();
                ClearFields();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            currentUserId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["ИдентификаторПользователя"].Value);
            string login = txtLogin.Text;
            string password = txtPassword.Text;
            string fullName = txtFullName.Text;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(fullName) ||
                cbRole.SelectedValue == null)
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }

            int roleId = (int)cbRole.SelectedValue;

            // Обновляем пароль только если он был изменен
            string passwordUpdate = "";
            if (password != "********" && !string.IsNullOrWhiteSpace(password))
            {
                passwordUpdate = ", Пароль = @Password";
            }
            else if (isPasswordLoaded) // Если пароль был загружен и не изменен
            {
                password = originalPassword;
                passwordUpdate = ", Пароль = @Password";
            }

            string query = "UPDATE Пользователи SET " +
                           "Логин = @Login, " +
                           "ПолноеИмя = @FullName, " +
                           "ИдентификаторРоли = @RoleID " +
                           passwordUpdate +
                           " WHERE ИдентификаторПользователя = @UserID";

            SqlParameter[] parameters = {
                new SqlParameter("@Login", login),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@RoleID", roleId),
                new SqlParameter("@UserID", currentUserId)
            };

            if (!string.IsNullOrEmpty(passwordUpdate))
            {
                Array.Resize(ref parameters, parameters.Length + 1);
                parameters[parameters.Length - 1] = new SqlParameter("@Password", password);
            }

            if (DatabaseHelper.ExecuteParameterizedNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Данные пользователя обновлены");
                LoadUsers();
                ClearFields();
                currentUserId = -1;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["ИдентификаторПользователя"].Value);

            if (MessageBox.Show("Удалить этого пользователя?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string query = "DELETE FROM Пользователи WHERE ИдентификаторПользователя = @UserID";
                SqlParameter[] parameters = {
                    new SqlParameter("@UserID", userId)
                };

                if (DatabaseHelper.ExecuteParameterizedNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("Пользователь удален");
                    LoadUsers();
                }
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                DataGridViewRow row = dgvUsers.CurrentRow;
                currentUserId = Convert.ToInt32(row.Cells["ИдентификаторПользователя"].Value);
                txtLogin.Text = row.Cells["Логин"].Value.ToString();
                txtFullName.Text = row.Cells["ПолноеИмя"].Value.ToString();

                string roleName = row.Cells["НазваниеРоли"].Value.ToString();
                foreach (DataRowView item in cbRole.Items)
                {
                    if (item["НазваниеРоли"].ToString() == roleName)
                    {
                        cbRole.SelectedValue = item["ИдентификаторРоли"];
                        break;
                    }
                }

                // Загружаем реальный пароль из базы данных
                LoadUserPassword();
                ResetPasswordField();
            }
        }

        private void LoadUserPassword()
        {
            if (currentUserId <= 0) return;

            string query = "SELECT Пароль FROM Пользователи WHERE ИдентификаторПользователя = @UserID";
            SqlParameter[] parameters = {
                new SqlParameter("@UserID", currentUserId)
            };

            DataTable result = DatabaseHelper.ExecuteParameterizedQuery(query, parameters);
            if (result.Rows.Count > 0)
            {
                originalPassword = result.Rows[0]["Пароль"].ToString();
                isPasswordLoaded = true;
            }
        }

        private void ClearFields()
        {
            currentUserId = -1;
            txtLogin.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            originalPassword = "";
            isPasswordLoaded = false;

            if (cbRole.Items.Count > 0)
                cbRole.SelectedIndex = 0;

            ResetPasswordField();
        }

        private void ResetPasswordField()
        {
            isPasswordVisible = false;
            pictureBoxEye.Image = Properties.Resources.eye_closed;
            txtPassword.PasswordChar = '*';

            // Устанавливаем маску или реальный пароль
            if (isPasswordLoaded)
            {
                txtPassword.Text = "********";
            }
            else
            {
                txtPassword.Text = "";
            }
        }

        private void pictureBoxEye_Click(object sender, EventArgs e)
        {
            TogglePasswordVisibility();
        }

        private void TogglePasswordVisibility()
        {
            if (isPasswordVisible)
            {
                // Скрываем пароль
                txtPassword.PasswordChar = '*';
                pictureBoxEye.Image = Properties.Resources.eye_closed;
                isPasswordVisible = false;
            }
            else
            {
                // Показываем пароль
                txtPassword.PasswordChar = '\0';
                pictureBoxEye.Image = Properties.Resources.eye_open;
                isPasswordVisible = true;

                // Если это загруженный пароль и отображается маска
                if (isPasswordLoaded && txtPassword.Text == "********")
                {
                    txtPassword.Text = originalPassword;
                }
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            // Если пользователь начал вводить пароль, сбрасываем флаг загруженного пароля
            if (isPasswordLoaded && txtPassword.Text != "********" && txtPassword.Text != originalPassword)
            {
                isPasswordLoaded = false;
                originalPassword = "";
            }
        }

    }
}