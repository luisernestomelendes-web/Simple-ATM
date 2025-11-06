using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;


namespace SimpleATM
{
    public partial class ATMMenu : Form
    {
        double balance = 1000;

        public ATMMenu()
        {
            InitializeComponent();
        }

        private void btnBalance_Click(object sender, EventArgs e)
        {
            lblBalance.Text = "Tu balance actual es: $" + balance;
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            string amountStr = Microsoft.VisualBasic.Interaction.InputBox("Cantidad a depositar:", "Depósito");
            if (double.TryParse(amountStr, out double amount))
            {
                balance += amount;
                MessageBox.Show("Depósito exitoso.");
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            string amountStr = Microsoft.VisualBasic.Interaction.InputBox("Cantidad a retirar:", "Retiro");
            if (double.TryParse(amountStr, out double amount))
            {
                if (amount <= balance)
                {
                    balance -= amount;
                    MessageBox.Show("Retiro exitoso.");
                }
                else
                {
                    MessageBox.Show("Fondos insuficientes.");
                }
            }
        }

        private void btnBalance_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Tu balance es de 10,000$");
        }

        private void btnDeposit_Click_1(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtdepositar.Text, out decimal monto) && monto > 0)
            {
                MessageBox.Show("Tu depósito ha sido exitoso");
            }
            else
            {
                MessageBox.Show("Ingrese una cantidad válida");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnWithdraw_Click_1(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtdepositar.Text, out decimal monto) && monto > 0)
            {
                MessageBox.Show("Tu retiro ha sido exitoso");
            }
            else
            {
                MessageBox.Show("Ingrese una cantidad válida");
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void ATMMenu_Load(object sender, EventArgs e)
        {

        }

        private void txtdepositar_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}




