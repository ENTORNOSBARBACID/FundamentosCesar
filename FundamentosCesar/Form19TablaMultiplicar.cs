using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form19TablaMultiplicar : Form
    {
            List<TextBox> text = new List<TextBox>();
        public Form19TablaMultiplicar()
        {
            InitializeComponent();
            List<Button> botones = new List<Button>();
            foreach(Control b in this.Controls)
            {
                if (b is Button)
                {
                    b.Click += MostrarTabla;
                    botones.Add((Button)b);
                }
            }
            foreach(Control t in this.Controls)
            {
                if(t is TextBox)
                {
                    text.Add((TextBox)t);
                }
            }
            text.Reverse();

        }
        private void MostrarTabla(object sender, EventArgs e)
        {
            Button boton= (Button)sender;
            int numero = int.Parse(boton.Text);
            int resultado = 0;
            int c = 1;
            foreach(TextBox t in text)
            {
                resultado = c * numero;
                t.Text = resultado.ToString();
                c += 1;
            }
        }

        private void Form19TablaMultiplicar_Load(object sender, EventArgs e)
        {

        }
    }
}
