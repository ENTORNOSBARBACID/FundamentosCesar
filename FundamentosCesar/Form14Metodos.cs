using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form14Metodos : Form
    {
        public Form14Metodos()
        {
            InitializeComponent();
            ArrayList botones = new ArrayList();
            botones.Add(btnDobleReferencia);
            botones.Add(btnDobleValor);

            //foreach(Button b in botones)
            //{
            //    b.BackColor = Color.Beige;
            //}

            //foreach(object b in botones)
            //{
            //    Button bu = (Button)b;
            //    bu.BackColor = Color.Beige;
            //}

            foreach (Control b in botones)
            {
                b.BackColor = Color.Beige;
            }
        }

        void getDobleValor(ref int n)
        {
            n = n * 2;
        }

        private void btnDobleValor_Click(object sender, EventArgs e)
        {
            int num = int.Parse(txtNumero.Text);
            getDobleValor(ref num);
            lblResultado.Text = num.ToString();

        }

        private void lblRaton_MouseMove(object sender, MouseEventArgs e)
        {
            lblRaton.Text = "X: " + e.X + " + Y: " + e.Y;
        }

        private void txtNumerosSolo_KeyPress(object sender, KeyPressEventArgs e)
        {
            char caracter = e.KeyChar;
            char teclaBorrar = (char)Keys.Back;
            if(!char.IsDigit(caracter) && caracter != teclaBorrar)
                e.Handled = true;

        }

        private void txtTexto_KeyPress(object sender, KeyPressEventArgs e)
        {
            char caracter = e.KeyChar;
            char teclaBorrar = (char)Keys.Back;
            if (!char.IsLetter(caracter) && caracter != teclaBorrar)
                e.Handled = true;
        }
    }
}
