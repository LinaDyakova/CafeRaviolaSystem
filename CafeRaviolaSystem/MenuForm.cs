using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeRaviolaSystem
{
    public partial class MenuForm : Form
    {
        private int userRoleId;
        private int currentDishId = -1; // Добавляем поле для хранения текущего ID

        public MenuForm(int roleId)
        {
            InitializeComponent();
            userRoleId = roleId;

            // Проверка прав доступа
            if (userRoleId != 2 && userRoleId != 3) // Только админ и менеджер
            {
                MessageBox.Show("У вас нет доступа к этой форме");
                this.DialogResult = DialogResult.Cancel; // Устанавливаем результат диалога
                return;
            }
            LoadDishes();
            LoadCategories();
            // Добавляем обработчик изменения выбора строк
            dataGridViewDishes.SelectionChanged += DataGridViewDishes_SelectionChanged;
        }

        private void LoadDishes()
        {
            // Добавляем ИдентификаторКатегории в выборку
            string query = "SELECT б.ИдентификаторБлюда, б.НазваниеБлюда, к.НазваниеКатегории, " +
                           "б.Описание, б.Цена, б.ИдентификаторКатегории " + // Добавлено
                           "FROM Блюда б " +
                           "JOIN КатегорииБлюд к ON б.ИдентификаторКатегории = к.ИдентификаторКатегории";

            dataGridViewDishes.DataSource = DatabaseHelper.ExecuteQuery(query);
            dataGridViewDishes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadCategories()
        {
            string query = "SELECT ИдентификаторКатегории, НазваниеКатегории FROM КатегорииБлюд";
            DataTable categories = DatabaseHelper.ExecuteQuery(query);

            cbCategory.DataSource = categories;
            cbCategory.DisplayMember = "НазваниеКатегории";
            cbCategory.ValueMember = "ИдентификаторКатегории";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string dishName = txtDishName.Text;
            string description = txtDescription.Text;
            decimal price;

            if (!decimal.TryParse(txtPrice.Text, out price) ||
                string.IsNullOrWhiteSpace(dishName) ||
                cbCategory.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля корректно");
                return;
            }

            int categoryId = (int)cbCategory.SelectedValue;

            string query = "INSERT INTO Блюда (НазваниеБлюда, Описание, Цена, ИдентификаторКатегории) " +
                           "VALUES (@DishName, @Description, @Price, @CategoryID)";

            SqlParameter[] parameters = {
                new SqlParameter("@DishName", dishName),
                new SqlParameter("@Description", description),
                new SqlParameter("@Price", price),
                new SqlParameter("@CategoryID", categoryId)
            };

            if (DatabaseHelper.ExecuteParameterizedNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Блюдо добавлено");
                LoadDishes();
                ClearFields();
                currentDishId = -1; // Сбрасываем текущий ID
            }
        }

        // Обработчик выбора строки в таблице
        private void DataGridViewDishes_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewDishes.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridViewDishes.SelectedRows[0];
                currentDishId = Convert.ToInt32(selectedRow.Cells["ИдентификаторБлюда"].Value);
                txtDishName.Text = selectedRow.Cells["НазваниеБлюда"].Value.ToString();
                txtDescription.Text = selectedRow.Cells["Описание"].Value.ToString();
                txtPrice.Text = selectedRow.Cells["Цена"].Value.ToString();

                // Устанавливаем категорию по ID
                int categoryId = Convert.ToInt32(selectedRow.Cells["ИдентификаторКатегории"].Value);
                cbCategory.SelectedValue = categoryId;
            }
        }

        // Исправленный метод редактирования
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (currentDishId <= 0)
            {
                MessageBox.Show("Выберите блюдо для редактирования");
                return;
            }

            string dishName = txtDishName.Text;
            string description = txtDescription.Text;
            decimal price;

            if (!decimal.TryParse(txtPrice.Text, out price) ||
                string.IsNullOrWhiteSpace(dishName) ||
                cbCategory.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля корректно");
                return;
            }

            int categoryId = (int)cbCategory.SelectedValue;

            string query = "UPDATE Блюда SET " +
                           "НазваниеБлюда = @DishName, " +
                           "Описание = @Description, " +
                           "Цена = @Price, " +
                           "ИдентификаторКатегории = @CategoryID " +
                           "WHERE ИдентификаторБлюда = @DishID";

            SqlParameter[] parameters = {
                new SqlParameter("@DishName", dishName),
                new SqlParameter("@Description", description),
                new SqlParameter("@Price", price),
                new SqlParameter("@CategoryID", categoryId),
                new SqlParameter("@DishID", currentDishId)
            };

            if (DatabaseHelper.ExecuteParameterizedNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Данные обновлены");
                LoadDishes();
                ClearFields();
                currentDishId = -1; // Сбрасываем текущий ID
            }
            else
            {
                MessageBox.Show("Ошибка при обновлении данных");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentDishId <= 0)
            {
                MessageBox.Show("Выберите блюдо");
                return;
            }

            if (MessageBox.Show("Удалить это блюдо?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string query = "DELETE FROM Блюда WHERE ИдентификаторБлюда = @DishID";
                SqlParameter[] parameters = {
                    new SqlParameter("@DishID", currentDishId)
                };

                if (DatabaseHelper.ExecuteParameterizedNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("Блюдо удалено");
                    LoadDishes();
                    ClearFields();
                    currentDishId = -1; // Сбрасываем текущий ID
                }
            }
        }

        private void ClearFields()
        {
            txtDishName.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            if (cbCategory.Items.Count > 0)
                cbCategory.SelectedIndex = 0;
        }
    }
}