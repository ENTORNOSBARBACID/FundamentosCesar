using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form07sumarStrings : Form
    {
        public Form07sumarStrings()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            string textoNumeros = this.txtNumeros.Text;
            int suma = 0;
            for(int c = 0; c<textoNumeros.Length; c++)
            {
                char caracter = textoNumeros[c];
                int numero = caracter;
                suma += numero;
            }
            lblResultado.Text = "La suma de " + textoNumeros + " es " + suma;
        }
    }
}
