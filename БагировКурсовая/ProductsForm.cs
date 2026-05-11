using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace БагировКурсовая
{
    public partial class ProductsForm : Form
    {
        public ProductsForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(240, 230, 255); // Светло-фиолетовый фон

            // Стилизация таблицы dgvProducts
            dgvProducts.BackgroundColor = Color.FromArgb(240, 230, 255); // Фон таблицы = фон формы
            dgvProducts.BorderStyle = BorderStyle.None;

            // Настройка заголовков столбцов
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(106, 13, 173); // Насыщенный фиолетовый
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // Настройка строк таблицы
            dgvProducts.DefaultCellStyle.BackColor = Color.FromArgb(240, 230, 255); // Светло-фиолетовый фон ячеек
            dgvProducts.DefaultCellStyle.ForeColor = Color.FromArgb(74, 20, 140); // Тёмно-фиолетовый текст
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 229, 245); // Чередующийся цвет строк
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(206, 147, 216); // Цвет выделенной строки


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

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "типографияDataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.типографияDataSet.Products);

        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            panelMenu PanelMenu = new panelMenu();
            PanelMenu.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProducts.CurrentRow != null)
                {
                    dgvProducts.Rows.RemoveAt(dgvProducts.CurrentRow.Index);

                    
                    productsTableAdapter.Update(типографияDataSet.Products);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            try
            {
                
                var row = типографияDataSet.Products.NewProductsRow();

                row.NameProduct = txtNameProduct.Text;
                row.Description = txtDescription.Text;
                row.Price = decimal.Parse(txtPrice.Text);
                row.Format = txtFormat.Text;

                типографияDataSet.Products.Rows.Add(row);

                productsTableAdapter.Update(типографияDataSet.Products);

                
                productsTableAdapter.Fill(типографияDataSet.Products);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            productsTableAdapter.Fill(типографияDataSet.Products);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            productsBindingSource.MovePrevious(); // показывает предыдущую запись
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            productsBindingSource.MoveNext();// показывает следующую запись
        }

        private void dgvProducts_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
    
}
