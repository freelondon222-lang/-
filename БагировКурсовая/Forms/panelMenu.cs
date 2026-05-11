using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace БагировКурсовая
{
    public partial class panelMenu : Form
    {
        public panelMenu()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml("#1E1B2E");
        }
        private void btnClients_MouseEnter(object sender, EventArgs e)
        {
            btnClients.BackColor = Color.FromArgb(124, 58, 237);
        }

        private void btnClients_MouseLeave(object sender, EventArgs e)
        {
            btnClients.BackColor = Color.FromArgb(42, 35, 64); 
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
               
            ClientsForm clientsForm = new ClientsForm();
            clientsForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            EmployeesForm employeesForm = new EmployeesForm();
            employeesForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            ProductsForm productsForm = new ProductsForm();
            productsForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            OrdersForm ordersForm = new OrdersForm();
            ordersForm.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
