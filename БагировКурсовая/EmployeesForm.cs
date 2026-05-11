using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using БагировКурсовая.ТипографияDataSetTableAdapters;

namespace БагировКурсовая
{
    public partial class EmployeesForm : Form
    {
        public EmployeesForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(240, 230, 255); // Светло-фиолетовый фон

            // Стилизация таблицы dgvClients
            dgvEmployees.BackgroundColor = Color.FromArgb(240, 230, 255); // Фон таблицы = фон формы
            dgvEmployees.BorderStyle = BorderStyle.None;

            // Настройка заголовков столбцов
            dgvEmployees.EnableHeadersVisualStyles = false;
            dgvEmployees.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(106, 13, 173); // Насыщенный фиолетовый
            dgvEmployees.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEmployees.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // Настройка строк таблицы
            dgvEmployees.DefaultCellStyle.BackColor = Color.FromArgb(240, 230, 255); // Светло-фиолетовый фон ячеек
            dgvEmployees.DefaultCellStyle.ForeColor = Color.FromArgb(74, 20, 140); // Тёмно-фиолетовый текст
            dgvEmployees.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 229, 245); // Чередующийся цвет строк
            dgvEmployees.DefaultCellStyle.SelectionBackColor = Color.FromArgb(206, 147, 216); // Цвет выделенной строки
            cmbRole.Items.Add("Админ");
            cmbRole.Items.Add("Мененджер");
            cmbRole.Items.Add("Оператор");

            cmbRole.SelectedIndex = 0;
            btnAdd.BackColor = Color.FromArgb(124, 58, 237);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnNext.BackColor = Color.FromArgb(124, 58, 237);
            btnNext.ForeColor = Color.White;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;


            btnPrevious.BackColor = Color.FromArgb(124, 58, 237);
            btnPrevious.ForeColor = Color.White;
            btnPrevious.FlatStyle = FlatStyle.Flat;
            btnPrevious.FlatAppearance.BorderSize = 0;
            btnUpdate.BackColor = Color.FromArgb(90, 60, 200);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;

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

        private void EmployeesForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "типографияDataSet.Employees". При необходимости она может быть перемещена или удалена.
            this.employeesTableAdapter.Fill(this.типографияDataSet.Employees);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            panelMenu PanelMenu = new panelMenu();
            PanelMenu.Show();
        }

        private void panelBottom_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var row = типографияDataSet.Employees.NewEmployeesRow();

                row.Username = txtUsername.Text;
                row.Password = txtPassword.Text;
                row.Role = cmbRole.Text;
                row.Email = txtEmail.Text;

                типографияDataSet.Employees.Rows.Add(row);

                employeesTableAdapter.Update(типографияDataSet.Employees);

                employeesTableAdapter.Fill(типографияDataSet.Employees);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEmployees.CurrentRow != null)
                {
                    dgvEmployees.Rows.RemoveAt(dgvEmployees.CurrentRow.Index);

                    employeesTableAdapter.Update(типографияDataSet.Employees);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            employeesTableAdapter.Fill(типографияDataSet.Employees);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            employeesBindingSource.MovePrevious(); // показывает предыдущую запись
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            employeesBindingSource.MoveNext();// показывает следующую запись
        }
    }
}
