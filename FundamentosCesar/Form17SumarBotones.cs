using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form17SumarBotones : Form
    {
        int c = 0;
        public Form17SumarBotones()
        {
            InitializeComponent();
            List<Button> botones = new List<Button>();
            Random random = new Random();
            foreach (Button b in panel1.Controls)
            {
                b.Click += SumarBotones;
                botones.Add(b);
            }
            foreach (Button boton in botones)
            {
                boton.Text = random.Next(1, 100).ToString();
            }
        }
        void SumarBotones(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            int sumar = int.Parse(boton.Text);
            c += sumar;
            txtSuma.Text = c.ToString() ;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            
        }
    }
}
