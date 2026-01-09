using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form06email : Form
    {
        public Form06email()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            string email = this.txtEmail.Text;
            int posA = email.IndexOf("@");
            int posP= email.IndexOf(".");

            if (!email.Contains("@"))
                MessageBox.Show("Tiene que contener un @");
            else if (email.StartsWith("@") || email.EndsWith("@"))
                MessageBox.Show("No puede empezar ni terminar por @");
            else if(email.Count(c => c == '@') > 1)
                MessageBox.Show("No puede tener mas de un @");
            else if(!email.Contains("."))
                MessageBox.Show("Tiene que contener un punto");
            else if(posA>posP)
                MessageBox.Show("Tiene que contener un punto despues de la @");
            else if(email.Substring(posP).Length < 3 || email.Substring(posP).Length > 4)
                MessageBox.Show("El dominio tiene que tener de 2 a 3 caracteres");

        }
    }
}
