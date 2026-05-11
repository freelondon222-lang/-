using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using БагировКурсовая.ТипографияDataSetTableAdapters;

namespace БагировКурсовая
{
    public partial class OrdersForm : Form
    {
        public OrdersForm()
        {
            InitializeComponent();
            txtSearch.Text = "Поиск...";
            txtSearch.ForeColor = Color.Gray;
            txtSearch.Enter += txtSearch_Enter;
            txtSearch.Leave += txtSearch_Leave;

            this.BackColor = Color.FromArgb(240, 230, 255); // Светло-фиолетовый фон

            // Стилизация таблицы dgvOrders
            dgvOrders.BackgroundColor = Color.FromArgb(240, 230, 255); // Фон таблицы = фон формы
            dgvOrders.BorderStyle = BorderStyle.None;

            // Настройка заголовков столбцов
            dgvOrders.EnableHeadersVisualStyles = false;
            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(106, 13, 173); // Насыщенный фиолетовый
            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // Настройка строк таблицы
            dgvOrders.DefaultCellStyle.BackColor = Color.FromArgb(240, 230, 255); // Светло-фиолетовый фон ячеек
            dgvOrders.DefaultCellStyle.ForeColor = Color.FromArgb(74, 20, 140); // Тёмно-фиолетовый текст
            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 229, 245); // Чередующийся цвет строк
            dgvOrders.DefaultCellStyle.SelectionBackColor = Color.FromArgb(206, 147, 216); // Цвет выделенной строки


            cmbStatus.Items.Add("Новый");
            cmbStatus.Items.Add("В процессе");
            cmbStatus.Items.Add("Напечатан");
            cmbStatus.Items.Add("Завершён");
            
            btnAdd.BackColor = Color.FromArgb(124, 58, 237);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;

            btnUpdate.BackColor = Color.FromArgb(90, 60, 200);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnNext.BackColor = Color.FromArgb(124, 58, 237);
            btnNext.ForeColor = Color.White;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;


            btnPrevious.BackColor = Color.FromArgb(124, 58, 237);
            btnPrevious.ForeColor = Color.White;
            btnPrevious.FlatStyle = FlatStyle.Flat;
            btnPrevious.FlatAppearance.BorderSize = 0;
            btnDelete.BackColor = Color.FromArgb(200, 50, 80);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;

            btnMainMenu.BackColor = Color.FromArgb(124, 58, 237);
            btnMainMenu.ForeColor = Color.White;
            btnMainMenu.FlatStyle = FlatStyle.Flat;
            btnMainMenu.FlatAppearance.BorderSize = 0;
            btnMainMenu.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btnMainMenu.Height = 40;
            btnMainMenu.Width = 100;
        }
        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Поиск...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.White;
              
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Поиск...";
                txtSearch.ForeColor = Color.Gray;
            }
        }
        private void OrdersForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "типографияDataSet.Employees". При необходимости она может быть перемещена или удалена.

            // TODO: данная строка кода позволяет загрузить данные в таблицу "типографияDataSet.Employees". При необходимости она может быть перемещена или удалена.
            productsTableAdapter1.Fill(типографияDataSet.Products);
            cmbProduct.DataSource = типографияDataSet.Products;
            cmbProduct.DisplayMember = "ProductID";
            cmbProduct.ValueMember = "ProductID";
            // TODO: данная строка кода позволяет загрузить данные в таблицу "типографияDataSet.Employees". При необходимости она может быть перемещена или удалена.
            this.employeesTableAdapter1.Fill(this.типографияDataSet.Employees);
            
            cmbEmployees.DataSource = типографияDataSet.Employees;
            cmbEmployees.DisplayMember = "EmployeesID";
            cmbEmployees.ValueMember = "EmployeesID";
            // TODO: данная строка кода позволяет загрузить данные в таблицу "типографияDataSet.Clients". При необходимости она может быть перемещена или удалена.
            this.clientsTableAdapter1.Fill(this.типографияDataSet.Clients);
            cmbClient.DataSource = типографияDataSet.Clients;
            cmbClient.DisplayMember = "ClientID";   
            cmbClient.ValueMember = "ClientID";
            // TODO: данная строка кода позволяет загрузить данные в таблицу "типографияDataSet.Orders". При необходимости она может быть перемещена или удалена.
            this.ordersTableAdapter.Fill(this.типографияDataSet.Orders);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "типографияDataSet.Orders". При необходимости она может быть перемещена или удалена.
            this.ordersTableAdapter.Fill(this.типографияDataSet.Orders);
            dgvOrders.Columns["orderIDDataGridViewTextBoxColumn"].Visible = false;
            dgvOrders.Columns["clientIDDataGridViewTextBoxColumn"].Visible = false;
            dgvOrders.Columns["employeesIDDataGridViewTextBoxColumn"].Visible = false;
            dgvOrders.Columns["productIDDataGridViewTextBoxColumn"].Visible = false;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
   
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
    {
                if (dgvOrders.CurrentRow != null)
                {
                    dgvOrders.Rows.RemoveAt(dgvOrders.CurrentRow.Index);

                    ordersTableAdapter.Update(типографияDataSet.Orders);
                }
            }
    catch (Exception ex)
    {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            panelMenu PanelMenu = new panelMenu();
            PanelMenu.Show();


        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch.Text.Trim();

                if (string.IsNullOrEmpty(search))
                {
                    ordersTableAdapter.Fill(типографияDataSet.Orders);
                    return;
                }

                DataView dv = new DataView(типографияDataSet.Orders);

                dv.RowFilter = $"Convert(OrderID, 'System.String') LIKE '%{search}%' " +
                               $"OR Convert(ClientID, 'System.String') LIKE '%{search}%' " +
                               $"OR Convert(ProductID, 'System.String') LIKE '%{search}%' " +
                               $"OR Status LIKE '%{search}%'";

                dgvOrders.DataSource = dv;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ordersTableAdapter.Fill(типографияDataSet.Orders);
        }

        private void panelBottom_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var row = типографияDataSet.Orders.NewOrdersRow();

                row.ClientID = (int)cmbClient.SelectedValue;
                row.EmployeesID = (int)cmbEmployees.SelectedValue;
                row.ProductID = (int)cmbProduct.SelectedValue;

                row.DueDate = dtpDueDate.Value;
                row.Quantity = int.Parse(txtQuantity.Text);
                row.TotalPrice = decimal.Parse(txtTotalPrice.Text);

                row.Status = cmbStatus.Text;

                

                типографияDataSet.Orders.Rows.Add(row);

                ordersTableAdapter.Update(типографияDataSet.Orders);
                ordersTableAdapter.Fill(типографияDataSet.Orders);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            ordersBindingSource.MovePrevious(); // показывает предыдущую запись
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            ordersBindingSource.MoveNext();// показывает следующую запись
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
