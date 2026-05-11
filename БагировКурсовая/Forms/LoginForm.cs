using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace БагировКурсовая
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            btnLogin.FlatAppearance.BorderSize = 0;
            // Placeholder логина
            txtLogin.Text = "Введите логин";
            txtLogin.ForeColor = Color.Gray;

            txtLogin.Enter += (s, e) =>
            {
                if (txtLogin.Text == "Введите логин")
                {
                    txtLogin.Text = "";
                    txtLogin.ForeColor = Color.White;
                }
            };

            txtLogin.Leave += (s, e) =>
            {
                if (txtLogin.Text == "")
                {
                    txtLogin.Text = "Введите логин";
                    txtLogin.ForeColor = Color.Gray;
                }
            };

          

            // Эффект наведения
            btnLogin.MouseEnter += (s, e) =>
            {
                btnLogin.BackColor = Color.FromArgb(150, 0, 150);
            };

            btnLogin.MouseLeave += (s, e) =>
            {
                btnLogin.BackColor = Color.FromArgb(124, 58, 237);
            };

            // Пароль
            txtPassword.UseSystemPasswordChar = true;

            // Показать пароль
            checkBox1.Text = "Показать пароль";
            checkBox1.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar = !checkBox1.Checked;
            };
        }

      

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text == "admin" && txtPassword.Text == "123")
            {
                MessageBox.Show("Успешная авторизация!");
               
                panelMenu PanelMenu = new panelMenu();
                PanelMenu.Show(); 
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLogin.Clear(); 
                txtPassword.Clear(); 
                txtPassword.Focus(); 
            }
        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
