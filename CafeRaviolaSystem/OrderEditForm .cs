using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeRaviolaSystem
{
    public partial class OrderEditForm : Form
    {
        private int orderId = -1;
        private int userId;
        private DataTable orderItems = new DataTable();
        private DataTable originalOrderItems; // Для хранения оригинальных позиций
        private int? originalTableId = null; // Для хранения оригинального стола
        private string originalStatus = null; // Для хранения оригинального статуса

        public OrderEditForm(int userId, int orderId = -1)
        {
            InitializeComponent();
            this.userId = userId;
            this.orderId = orderId;
            InitializeOrderItemsTable();

            // Заполняем ComboBox статусами
            cbStatus.Items.AddRange(new string[] { "Новый", "В процессе", "Готов", "Оплачен", "Отменен" });

            // Инициализируем кнопку Отмена
            btnOtm.Click += BtnOtm_Click;
        }

        private void InitializeOrderItemsTable()
        {
            orderItems.Columns.Add("ИдентификаторБлюда", typeof(int));
            orderItems.Columns.Add("НазваниеБлюда", typeof(string));
            orderItems.Columns.Add("ЦенаПозиции", typeof(decimal));
            orderItems.Columns.Add("Количество", typeof(int));
            orderItems.Columns.Add("Итого", typeof(decimal), "ЦенаПозиции * Количество");

            dgvOrderItems.DataSource = orderItems;
        }

        private void OrderEditForm_Load(object sender, EventArgs e)
        {
            LoadTables();
            LoadDishes();

            if (orderId > 0)
            {
                // Сохраняем исходные данные для возможности отмены
                SaveOriginalState();
                LoadOrderDetails();
                Text = "Редактирование заказа";
            }
            else
            {
                Text = "Создание нового заказа";
                // Устанавливаем статус по умолчанию для нового заказа
                cbStatus.SelectedIndex = 0; // "Новый"
            }
        }

        private void SaveOriginalState()
        {
            // Сохраняем оригинальные позиции заказа
            originalOrderItems = orderItems.Clone();

            string query = "SELECT ИдентификаторСтола, Статус FROM Заказы WHERE ИдентификаторЗаказа = @OrderID";
            SqlParameter[] parameters = { new SqlParameter("@OrderID", orderId) };
            DataTable orderInfo = DatabaseHelper.ExecuteParameterizedQuery(query, parameters);

            if (orderInfo.Rows.Count > 0)
            {
                originalTableId = orderInfo.Rows[0]["ИдентификаторСтола"] as int?;
                originalStatus = orderInfo.Rows[0]["Статус"] as string;
            }

            query = "SELECT б.ИдентификаторБлюда, б.НазваниеБлюда, пз.ЦенаПозиции, пз.Количество " +
                    "FROM ПозицииЗаказа пз " +
                    "JOIN Блюда б ON пз.ИдентификаторБлюда = б.ИдентификаторБлюда " +
                    "WHERE пз.ИдентификаторЗаказа = @OrderID";

            DataTable items = DatabaseHelper.ExecuteParameterizedQuery(query, parameters);

            foreach (DataRow row in items.Rows)
            {
                originalOrderItems.ImportRow(row);
            }
        }

        private void LoadTables()
        {
            string query = "SELECT ИдентификаторСтола, НомерСтола FROM Столы";
            DataTable tables = DatabaseHelper.ExecuteQuery(query);

            cbTable.DataSource = tables;
            cbTable.DisplayMember = "НомерСтола";
            cbTable.ValueMember = "ИдентификаторСтола";
        }

        private void LoadDishes()
        {
            string query = "SELECT ИдентификаторБлюда, НазваниеБлюда FROM Блюда";
            DataTable dishes = DatabaseHelper.ExecuteQuery(query);

            cbDish.DataSource = dishes;
            cbDish.DisplayMember = "НазваниеБлюда";
            cbDish.ValueMember = "ИдентификаторБлюда";
        }

        private void LoadOrderDetails()
        {
            string query = "SELECT ИдентификаторСтола, Статус FROM Заказы WHERE ИдентификаторЗаказа = @OrderID";
            SqlParameter[] parameters = { new SqlParameter("@OrderID", orderId) };

            DataTable orderInfo = DatabaseHelper.ExecuteParameterizedQuery(query, parameters);

            if (orderInfo.Rows.Count > 0)
            {
                // Устанавливаем значение стола
                if (orderInfo.Rows[0]["ИдентификаторСтола"] != DBNull.Value)
                {
                    cbTable.SelectedValue = orderInfo.Rows[0]["ИдентификаторСтола"];
                }

                // Устанавливаем статус
                if (orderInfo.Rows[0]["Статус"] != DBNull.Value)
                {
                    string status = orderInfo.Rows[0]["Статус"].ToString();

                    // Ищем точное совпадение в Items
                    int index = cbStatus.FindStringExact(status);
                    if (index >= 0)
                    {
                        cbStatus.SelectedIndex = index;
                    }
                    else
                    {
                        // Если статус не найден, добавляем его и выбираем
                        cbStatus.Items.Add(status);
                        cbStatus.SelectedItem = status;
                    }
                }
            }

            query = "SELECT б.ИдентификаторБлюда, б.НазваниеБлюда, пз.ЦенаПозиции, пз.Количество " +
                    "FROM ПозицииЗаказа пз " +
                    "JOIN Блюда б ON пз.ИдентификаторБлюда = б.ИдентификаторБлюда " +
                    "WHERE пз.ИдентификаторЗаказа = @OrderID";

            DataTable items = DatabaseHelper.ExecuteParameterizedQuery(query, parameters);

            foreach (DataRow row in items.Rows)
            {
                orderItems.Rows.Add(
                    row["ИдентификаторБлюда"],
                    row["НазваниеБлюда"],
                    row["ЦенаПозиции"],
                    row["Количество"]
                );
            }

            CalculateTotal();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cbDish.SelectedValue == null)
            {
                MessageBox.Show("Выберите блюдо");
                return;
            }

            int dishId = (int)cbDish.SelectedValue;
            int quantity = (int)nudQuantity.Value;
            string dishName = cbDish.Text;

            string query = "SELECT Цена FROM Блюда WHERE ИдентификаторБлюда = @DishID";
            SqlParameter[] parameters = { new SqlParameter("@DishID", dishId) };

            decimal price = Convert.ToDecimal(DatabaseHelper.ExecuteScalar(query, parameters));

            DataRow[] existingRows = orderItems.Select($"ИдентификаторБлюда = {dishId}");
            if (existingRows.Length > 0)
            {
                existingRows[0]["Количество"] = Convert.ToInt32(existingRows[0]["Количество"]) + quantity;
            }
            else
            {
                DataRow newRow = orderItems.NewRow();
                newRow["ИдентификаторБлюда"] = dishId;
                newRow["НазваниеБлюда"] = dishName;
                newRow["ЦенаПозиции"] = price;
                newRow["Количество"] = quantity;
                orderItems.Rows.Add(newRow);
            }

            CalculateTotal();
        }

        private void CalculateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in orderItems.Rows)
            {
                total += Convert.ToDecimal(row["Итого"]);
            }
            lblTotal.Text = total.ToString("C");
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvOrderItems.CurrentRow != null)
            {
                DataRowView rowView = (DataRowView)dgvOrderItems.CurrentRow.DataBoundItem;
                rowView.Row.Delete();
                CalculateTotal();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cbTable.SelectedValue == null)
            {
                MessageBox.Show("Выберите стол");
                return;
            }

            if (string.IsNullOrEmpty(cbStatus.Text))
            {
                MessageBox.Show("Выберите статус заказа");
                return;
            }

            if (orderItems.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одно блюдо");
                return;
            }

            int tableId = (int)cbTable.SelectedValue;
            string status = cbStatus.Text;
            decimal totalAmount = 0;

            foreach (DataRow row in orderItems.Rows)
            {
                totalAmount += Convert.ToDecimal(row["Итого"]);
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    if (orderId == -1)
                    {
                        string orderQuery = @"INSERT INTO Заказы (ИдентификаторСтола, ИдентификаторПользователя, ВремяЗаказа, Статус, ОбщаяСумма) 
                                             OUTPUT INSERTED.ИдентификаторЗаказа
                                             VALUES (@TableID, @UserID, GETDATE(), @Status, @TotalAmount)";

                        SqlCommand orderCmd = new SqlCommand(orderQuery, conn, transaction);
                        orderCmd.Parameters.AddWithValue("@TableID", tableId);
                        orderCmd.Parameters.AddWithValue("@UserID", userId);
                        orderCmd.Parameters.AddWithValue("@Status", status);
                        orderCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);

                        orderId = Convert.ToInt32(orderCmd.ExecuteScalar());
                    }
                    else
                    {
                        string orderQuery = @"UPDATE Заказы SET 
                                             ИдентификаторСтола = @TableID, 
                                             Статус = @Status, 
                                             ОбщаяСумма = @TotalAmount 
                                             WHERE ИдентификаторЗаказа = @OrderID";

                        SqlCommand orderCmd = new SqlCommand(orderQuery, conn, transaction);
                        orderCmd.Parameters.AddWithValue("@TableID", tableId);
                        orderCmd.Parameters.AddWithValue("@Status", status);
                        orderCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        orderCmd.Parameters.AddWithValue("@OrderID", orderId);
                        orderCmd.ExecuteNonQuery();

                        string deleteItemsQuery = "DELETE FROM ПозицииЗаказа WHERE ИдентификаторЗаказа = @OrderID";
                        SqlCommand deleteCmd = new SqlCommand(deleteItemsQuery, conn, transaction);
                        deleteCmd.Parameters.AddWithValue("@OrderID", orderId);
                        deleteCmd.ExecuteNonQuery();
                    }

                    foreach (DataRow row in orderItems.Rows)
                    {
                        string itemQuery = @"INSERT INTO ПозицииЗаказа (ИдентификаторЗаказа, ИдентификаторБлюда, Количество, ЦенаПозиции) 
                                            VALUES (@OrderID, @DishID, @Quantity, @Price)";

                        SqlCommand itemCmd = new SqlCommand(itemQuery, conn, transaction);
                        itemCmd.Parameters.AddWithValue("@OrderID", orderId);
                        itemCmd.Parameters.AddWithValue("@DishID", row["ИдентификаторБлюда"]);
                        itemCmd.Parameters.AddWithValue("@Quantity", row["Количество"]);
                        itemCmd.Parameters.AddWithValue("@Price", row["ЦенаПозиции"]);
                        itemCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Заказ успешно сохранен");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Ошибка при сохранении заказа: " + ex.Message);
                }
            }
        }

        // Обработчик кнопки "Отмена"
        private void BtnOtm_Click(object sender, EventArgs e)
        {
            ResetToOriginalState();
        }

        private void ResetToOriginalState()
        {
            if (orderId > 0) // Режим редактирования существующего заказа
            {
                // Восстанавливаем стол
                if (originalTableId.HasValue)
                {
                    cbTable.SelectedValue = originalTableId.Value;
                }

                // Восстанавливаем статус
                if (!string.IsNullOrEmpty(originalStatus))
                {
                    int index = cbStatus.FindStringExact(originalStatus);
                    if (index >= 0)
                    {
                        cbStatus.SelectedIndex = index;
                    }
                    else
                    {
                        cbStatus.Items.Add(originalStatus);
                        cbStatus.SelectedItem = originalStatus;
                    }
                }

                // Восстанавливаем позиции
                orderItems.Clear();
                foreach (DataRow row in originalOrderItems.Rows)
                {
                    orderItems.ImportRow(row);
                }

                CalculateTotal();
                MessageBox.Show("Изменения отменены. Восстановлено исходное состояние заказа.");
            }
            else // Режим создания нового заказа
            {
                // Сбрасываем стол
                if (cbTable.Items.Count > 0)
                    cbTable.SelectedIndex = 0;

                // Сбрасываем статус
                cbStatus.SelectedIndex = 0;

                // Очищаем позиции
                orderItems.Clear();

                // Сбрасываем количество
                nudQuantity.Value = 1;

                // Сбрасываем итоговую сумму
                lblTotal.Text = 0.ToString("C");

                MessageBox.Show("Все изменения сброшены. Форма восстановлена в исходное состояние.");
            }
        }
    }
}