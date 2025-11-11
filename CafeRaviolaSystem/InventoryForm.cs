using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeRaviolaSystem
{
    public partial class InventoryForm : Form
    {
        public InventoryForm(int roleId)
        {
            InitializeComponent();
            userRoleId = roleId;

            // Проверка прав доступа
            if (userRoleId != 2 && userRoleId != 3 && userRoleId != 4) // Админ, менеджер, повар
            {
                MessageBox.Show("У вас нет доступа к этой форме");
                this.DialogResult = DialogResult.Cancel; // Устанавливаем результат диалога
                return;
            }
            LoadIngredients();
        }
        private int userRoleId;
        private int currentIngredientId = -1;

        private void LoadIngredients()
        {
            string query = "SELECT ИдентификаторИнгредиента, НазваниеИнгредиента, ЕдиницаИзмерения, " +
                           "ТекущийЗапас, МинимальныйЗапас " +
                           "FROM Ингредиенты";

            dataGridViewIngredients.DataSource = DatabaseHelper.ExecuteQuery(query);
            dataGridViewIngredients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string unit = txtUnit.Text;
            decimal currentQty, minQty;

            if (!decimal.TryParse(txtCurrentQty.Text, out currentQty) ||
                !decimal.TryParse(txtMinQty.Text, out minQty) ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(unit))
            {
                MessageBox.Show("Заполните все поля корректно");
                return;
            }

            string query = "INSERT INTO Ингредиенты (НазваниеИнгредиента, ЕдиницаИзмерения, ТекущийЗапас, МинимальныйЗапас) " +
                           "VALUES (@Name, @Unit, @CurrentQty, @MinQty)";

            SqlParameter[] parameters = {
                new SqlParameter("@Name", name),
                new SqlParameter("@Unit", unit),
                new SqlParameter("@CurrentQty", currentQty),
                new SqlParameter("@MinQty", minQty)
            };

            if (DatabaseHelper.ExecuteParameterizedNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Ингредиент добавлен");
                LoadIngredients();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (currentIngredientId <= 0)
            {
                MessageBox.Show("Выберите ингредиент для редактирования");
                return;
            }

            string name = txtName.Text;
            string unit = txtUnit.Text;
            decimal currentQty, minQty;

            if (!decimal.TryParse(txtCurrentQty.Text, out currentQty) ||
                !decimal.TryParse(txtMinQty.Text, out minQty) ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(unit))
            {
                MessageBox.Show("Заполните все поля корректно");
                return;
            }

            string query = "UPDATE Ингредиенты SET " +
                           "НазваниеИнгредиента = @Name, " +
                           "ЕдиницаИзмерения = @Unit, " +
                           "ТекущийЗапас = @CurrentQty, " +
                           "МинимальныйЗапас = @MinQty " +
                           "WHERE ИдентификаторИнгредиента = @IngredientID";

            SqlParameter[] parameters = {
        new SqlParameter("@Name", name),
        new SqlParameter("@Unit", unit),
        new SqlParameter("@CurrentQty", currentQty),
        new SqlParameter("@MinQty", minQty),
        new SqlParameter("@IngredientID", currentIngredientId)
    };

            if (DatabaseHelper.ExecuteParameterizedNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Данные обновлены");
                LoadIngredients(); // Обновляем таблицу
                ClearFields();
                currentIngredientId = -1; // Сбрасываем ID после обновления
            }
            else
            {
                MessageBox.Show("Ошибка при обновлении данных");
            }
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            string query = "SELECT НазваниеИнгредиента, ЕдиницаИзмерения, ТекущийЗапас, МинимальныйЗапас " +
                           "FROM Ингредиенты WHERE ТекущийЗапас < МинимальныйЗапас";

            dataGridViewIngredients.DataSource = DatabaseHelper.ExecuteQuery(query);
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtUnit.Clear();
            txtCurrentQty.Clear();
            txtMinQty.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewIngredients.CurrentRow != null)
            {
                int ingredientId = Convert.ToInt32(dataGridViewIngredients.CurrentRow.Cells["ИдентификаторИнгредиента"].Value);

                if (MessageBox.Show("Удалить этот ингредиент?", "Подтверждение",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string query = "DELETE FROM Ингредиенты WHERE ИдентификаторИнгредиента = @IngredientID";
                    SqlParameter[] parameters = {
                        new SqlParameter("@IngredientID", ingredientId)
                    };

                    if (DatabaseHelper.ExecuteParameterizedNonQuery(query, parameters) > 0)
                    {
                        MessageBox.Show("Ингредиент удален");
                        LoadIngredients();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите ингредиент");
            }
        }

        private void dataGridViewIngredients_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewIngredients.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridViewIngredients.SelectedRows[0];
                currentIngredientId = Convert.ToInt32(selectedRow.Cells["ИдентификаторИнгредиента"].Value);
                txtName.Text = selectedRow.Cells["НазваниеИнгредиента"].Value.ToString();
                txtUnit.Text = selectedRow.Cells["ЕдиницаИзмерения"].Value.ToString();
                txtCurrentQty.Text = selectedRow.Cells["ТекущийЗапас"].Value.ToString();
                txtMinQty.Text = selectedRow.Cells["МинимальныйЗапас"].Value.ToString();
            }
            else
            {
                // Сбрасываем значения, если ничего не выбрано
                currentIngredientId = -1;
                ClearFields();
            }
        }
    }
}