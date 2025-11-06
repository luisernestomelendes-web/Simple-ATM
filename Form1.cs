using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleATM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string pin = txtPin.Text;

            if (pin == "1234")
            {
                MessageBox.Show("Login exitoso.");
                ATMMenu menu = new ATMMenu();
                menu.Show();
                this.Hide();
            }
            else
            {
                lblMessage.Text = "PIN incorrecto.";
            }
        }

        private void txtPin_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    }

