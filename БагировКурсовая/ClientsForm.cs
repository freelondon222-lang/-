using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace БагировКурсовая
{
    public partial class ClientsForm : Form
    {
        
        
 
        public ClientsForm()
        {

            InitializeComponent();
          
            
           
            this.BackColor = Color.FromArgb(240, 230, 255); // Светло-фиолетовый фон

            // Стилизация таблицы dgvClients
            dgvClients.BackgroundColor = Color.FromArgb(240, 230, 255); // Фон таблицы = фон формы
            dgvClients.BorderStyle = BorderStyle.None;

            // Настройка заголовков столбцов
            dgvClients.EnableHeadersVisualStyles = false;
            dgvClients.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(106, 13, 173); // Насыщенный фиолетовый
            dgvClients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // Настройка строк таблицы
            dgvClients.DefaultCellStyle.BackColor = Color.FromArgb(240, 230, 255); // Светло-фиолетовый фон ячеек
            dgvClients.DefaultCellStyle.ForeColor = Color.FromArgb(74, 20, 140); // Тёмно-фиолетовый текст
            dgvClients.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 229, 245); // Чередующийся цвет строк
            dgvClients.DefaultCellStyle.SelectionBackColor = Color.FromArgb(206, 147, 216); // Цвет выделенной строки

            // Стилизация кнопок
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

        private void ClientsForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "типографияDataSet.Clients". При необходимости она может быть перемещена или удалена.
            this.clientsTableAdapter.Fill(this.типографияDataSet.Clients);

        }

        private void button1_Click(object sender, EventArgs e)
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
                var row = типографияDataSet.Clients.NewClientsRow();

                row.NameClient = txtNameClient.Text;
                row.Phone = txtPhone.Text;

                
                if (string.IsNullOrEmpty(txtEmail.Text))
                    row.SetEmailNull();
                else
                    row.Email = txtEmail.Text;

            
                if (string.IsNullOrEmpty(txtAdress.Text))
                    row.SetAddressNull();
                else
                    row.Address = txtAdress.Text;

                

                типографияDataSet.Clients.Rows.Add(row);

                clientsTableAdapter.Update(типографияDataSet.Clients);

                clientsTableAdapter.Fill(типографияDataSet.Clients);

              
                txtNameClient.Clear();
                txtPhone.Clear();
                txtEmail.Clear();
                txtAdress.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            clientsTableAdapter.Fill(типографияDataSet.Clients);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvClients.CurrentRow != null)
                {
                    dgvClients.Rows.RemoveAt(dgvClients.CurrentRow.Index);

                    clientsTableAdapter.Update(типографияDataSet.Clients);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void txtNameClient_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            clientsBindingSource.MoveNext();// показывает следующую запись

        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            clientsBindingSource.MovePrevious(); // показывает предыдущую запись

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
