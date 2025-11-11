using System;
using System.Windows.Forms;

namespace CafeRaviolaSystem
{
    public partial class MainForm : Form
    {
        private int userRoleId;
        private string fullName;

        public MainForm(int roleId, string fullName)
        {
            InitializeComponent();
            userRoleId = roleId;
            this.fullName = fullName;
            lblWelcome.Text = $"Добро пожаловать, {fullName}!";
            ConfigureMenuBasedOnRole();

        }

        private void ConfigureMenuBasedOnRole()
        {
            заказыToolStripMenuItem.Visible = false;
            менюToolStripMenuItem.Visible = false;
            складToolStripMenuItem.Visible = false;
            пользователиToolStripMenuItem.Visible = false;
            отчетыToolStripMenuItem.Visible = false;

            заказыToolStripMenuItem.Visible = true;

            switch (userRoleId)
            {
                case 1: // Официант
                    break;
                case 2: // Администратор
                    менюToolStripMenuItem.Visible = true;
                    складToolStripMenuItem.Visible = true;
                    пользователиToolStripMenuItem.Visible = true;
                    отчетыToolStripMenuItem.Visible = true;
                    break;
                case 3: // Менеджер
                    менюToolStripMenuItem.Visible = true;
                    складToolStripMenuItem.Visible = true;
                    отчетыToolStripMenuItem.Visible = true;
                    break;
                case 4: // Повар
                    складToolStripMenuItem.Visible = true;
                    break;
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Информационная система кафе 'Равиолла'\nВерсия 1.0\n2025");
        }

        private void заказыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm(userRoleId);
            ordersForm.ShowDialog();
        }

        private void блюдаМенюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MenuForm menuForm = new MenuForm(userRoleId);
            if (menuForm.DialogResult != DialogResult.Cancel)
            {
                menuForm.ShowDialog();
            }
            else
            {
                menuForm.Dispose(); // Корректно освобождаем ресурсы
            }
        }

        private void ингредиентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InventoryForm inventoryForm = new InventoryForm(userRoleId);
            if (inventoryForm.DialogResult != DialogResult.Cancel)
            {
                inventoryForm.ShowDialog();
            }
            else
            {
                inventoryForm.Dispose(); // Корректно освобождаем ресурсы
            }
        }

        private void пользователиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UsersForm usersForm = new UsersForm(userRoleId);
            if (usersForm.DialogResult != DialogResult.Cancel)
            {
                usersForm.ShowDialog();
            }
            else
            {
                usersForm.Dispose(); // Корректно освобождаем ресурсы
            }
        }

        private void отчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm(userRoleId);
            if (reportsForm.DialogResult != DialogResult.Cancel)
            {
                reportsForm.ShowDialog();
            }
            else
            {
                reportsForm.Dispose(); // Корректно освобождаем ресурсы
            }
        }
    }
}