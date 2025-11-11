using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeRaviolaSystem
{
    public partial class OrdersForm : Form
    {
        private int userRoleId;

        public OrdersForm(int roleId)
        {
            InitializeComponent();
            userRoleId = roleId;
            LoadOrders();

            // Назначаем обработчики событий для кнопок
            button1.Click += btnEditOrder_Click;
            btnCreateOrder.Click += btnCreateOrder_Click;
        }

        private void LoadOrders()
        {
            try
            {
                string query = @"SELECT 
                    з.ИдентификаторЗаказа, 
                    с.НомерСтола, 
                    п.ПолноеИмя AS Официант, 
                    з.ВремяЗаказа, 
                    з.Статус, 
                    з.ОбщаяСумма 
                FROM Заказы з 
                JOIN Столы с ON з.ИдентификаторСтола = с.ИдентификаторСтола 
                JOIN Пользователи п ON з.ИдентификаторПользователя = п.ИдентификаторПользователя
                ORDER BY з.ВремяЗаказа DESC";

                // Используем параметризованный запрос для безопасности
                DataTable orders = DatabaseHelper.ExecuteQuery(query);

                // Настройка DataGridView
                dataGridViewOrders.DataSource = orders;
                dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Проверяем наличие необходимых столбцов
                if (dataGridViewOrders.Columns.Contains("ИдентификаторЗаказа"))
                {
                    dataGridViewOrders.Columns["ИдентификаторЗаказа"].Visible = false;
                }
                else
                {
                    MessageBox.Show("Предупреждение: Столбец 'ИдентификаторЗаказа' не найден");
                }

                if (!dataGridViewOrders.Columns.Contains("Статус"))
                {
                    MessageBox.Show("Ошибка: Столбец 'Статус' не найден в результатах запроса");
                }

                // Добавляем форматирование для столбцов
                if (dataGridViewOrders.Columns.Contains("ВремяЗаказа"))
                {
                    dataGridViewOrders.Columns["ВремяЗаказа"].DefaultCellStyle.Format = "g";
                }

                if (dataGridViewOrders.Columns.Contains("ОбщаяСумма"))
                {
                    dataGridViewOrders.Columns["ОбщаяСумма"].DefaultCellStyle.Format = "C2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке заказов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Редактирование выбранного заказа
        private void btnEditOrder_Click(object sender, EventArgs e)
        {
            int orderId = GetSelectedOrderId();
            if (orderId == -1) return;

            using (OrderEditForm editForm = new OrderEditForm(userRoleId, orderId))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // Обновляем данные с задержкой для гарантии обновления
                    System.Threading.Thread.Sleep(100);
                    LoadOrders();

                    // Явное обновление интерфейса
                    dataGridViewOrders.Refresh();
                    Application.DoEvents();
                }
            }
        }


        // Создание нового заказа
        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            using (OrderEditForm createOrderForm = new OrderEditForm(userRoleId))
            {
                if (createOrderForm.ShowDialog() == DialogResult.OK)
                {
                    // Обновляем список заказов после создания
                    LoadOrders();
                }
            }
        }

        // Получение ID выбранного заказа
        private int GetSelectedOrderId()
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите заказ из списка", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return -1;
            }

            DataGridViewRow selectedRow = dataGridViewOrders.SelectedRows[0];

            // Проверяем наличие столбца с ID
            if (selectedRow.Cells["ИдентификаторЗаказа"].Value == null)
            {
                MessageBox.Show("Не удалось получить ID заказа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }

            return Convert.ToInt32(selectedRow.Cells["ИдентификаторЗаказа"].Value);
        }

        // Обновление списка заказов по нажатию кнопки
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }
    }
}