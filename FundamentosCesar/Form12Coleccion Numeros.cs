using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form12Coleccion_Numeros : Form
    {
        public Form12Coleccion_Numeros()
        {
            InitializeComponent();
            lstNumeros.SelectionMode = SelectionMode.MultiExtended;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 10; i++)
            {
                int random = new Random().Next(1, 100);
                lstNumeros.Items.Add(random.ToString());
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            int suma = 0;
            int pares = 0;
            int impares = 0;
            foreach(string items in lstNumeros.SelectedItems)
            {
                int item= int.Parse(items);
                suma += item;
                if (item % 2 == 0)
                {
                    pares += item;
                }
                else
                {
                    impares += item;

                }
            }
            txtSuma.Text = suma.ToString();
            txtPares.Text = pares.ToString();
            txtImpar.Text = impares.ToString();
        }
    }
}
