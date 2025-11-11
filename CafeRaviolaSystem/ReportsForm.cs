using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace CafeRaviolaSystem
{
    public partial class ReportsForm : Form
    {
        private int userRoleId;
        public ReportsForm(int roleId)
        {
            InitializeComponent();
            userRoleId = roleId;

            // Проверка прав доступа
            if (userRoleId != 2 && userRoleId != 3) // Админ и менеджер
            {
                MessageBox.Show("У вас нет доступа к этой форме");
                this.DialogResult = DialogResult.Cancel; // Устанавливаем результат диалога
                return;
            }
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today.AddDays(-7);
            dtpEnd.Value = DateTime.Today;
            cmbReportType.SelectedIndex = 0;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                string reportType = cmbReportType.SelectedItem.ToString();
                DateTime startDate = dtpStart.Value;
                DateTime endDate = dtpEnd.Value;

                DataTable reportData = GetReportData(reportType, startDate, endDate);
                dgvReport.DataSource = reportData;
                CalculateTotals(reportData, reportType);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable GetReportData(string reportType, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "";

                switch (reportType)
                {
                    case "Продажи по дням":
                        query = @"SELECT CONVERT(date, з.ВремяЗаказа) AS [Дата], 
                                 COUNT(*) AS [Кол-во заказов],
                                 SUM(з.ОбщаяСумма) AS [Сумма продаж]
                                 FROM Заказы з
                                 WHERE з.ВремяЗаказа BETWEEN @StartDate AND @EndDate
                                 GROUP BY CONVERT(date, з.ВремяЗаказа)
                                 ORDER BY [Дата] DESC";
                        break;

                    case "Популярные блюда":
                        query = @"SELECT б.НазваниеБлюда AS [Блюдо], 
                                 SUM(пз.Количество) AS [Кол-во продаж],
                                 SUM(пз.Количество * пз.ЦенаПозиции) AS [Общая выручка]
                                 FROM ПозицииЗаказа пз
                                 JOIN Блюда б ON пз.ИдентификаторБлюда = б.ИдентификаторБлюда
                                 JOIN Заказы з ON пз.ИдентификаторЗаказа = з.ИдентификаторЗаказа
                                 WHERE з.ВремяЗаказа BETWEEN @StartDate AND @EndDate
                                 GROUP BY б.НазваниеБлюда
                                 ORDER BY [Кол-во продаж] DESC";
                        break;

                    case "Финансовый отчет":
                        query = @"SELECT 
                                 CONVERT(date, з.ВремяЗаказа) AS [Дата],
                                 SUM(з.ОбщаяСумма) AS [Доход]
                                 FROM Заказы з
                                 WHERE з.ВремяЗаказа BETWEEN @StartDate AND @EndDate
                                 GROUP BY CONVERT(date, з.ВремяЗаказа)
                                 ORDER BY [Дата] DESC";
                        break;

                    case "Остатки на складе":
                        query = @"SELECT и.НазваниеИнгредиента AS [Ингредиент], 
                                 и.ТекущийЗапас AS [Количество], 
                                 и.ЕдиницаИзмерения AS [Ед. изм.]
                                 FROM Ингредиенты и
                                 WHERE и.ТекущийЗапас < и.МинимальныйЗапас";
                        break;
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (reportType != "Остатки на складе")
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.AddDays(1));
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        private void CalculateTotals(DataTable data, string reportType)
        {
            decimal totalIncome = 0;

            if (reportType == "Финансовый отчет" && data.Rows.Count > 0)
            {
                foreach (DataRow row in data.Rows)
                {
                    totalIncome += row["Доход"] != DBNull.Value ? Convert.ToDecimal(row["Доход"]) : 0;
                }
            }
            else if (reportType == "Продажи по дням")
            {
                foreach (DataRow row in data.Rows)
                {
                    totalIncome += row["Сумма продаж"] != DBNull.Value ? Convert.ToDecimal(row["Сумма продаж"]) : 0;
                }
            }

            lblTotalIncome.Text = totalIncome.ToString("C");
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Информация",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Excel Files|*.xlsx",
                Title = "Сохранить отчет",
                FileName = $"Отчет_{cmbReportType.SelectedItem}_{DateTime.Now:yyyyMMdd}.xlsx"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Отчет");

                            for (int i = 0; i < dgvReport.Columns.Count; i++)
                            {
                                worksheet.Cell(1, i + 1).Value = dgvReport.Columns[i].HeaderText;
                            }

                            for (int i = 0; i < dgvReport.Rows.Count; i++)
                            {
                                for (int j = 0; j < dgvReport.Columns.Count; j++)
                                {
                                    if (dgvReport[j, i].Value != null)
                                    {
                                        worksheet.Cell(i + 2, j + 1).Value = dgvReport[j, i].Value.ToString();
                                    }
                                }
                            }

                            worksheet.Columns().AdjustToContents();
                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("Экспорт завершен успешно!", "Экспорт в Excel",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}