using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form16LisdDelegados : Form
    {
        int contador = 0;
        public Form16LisdDelegados()
        {
            InitializeComponent();
            List<Button> botones = new List<Button>();
          
            foreach(Control control in this.Controls)
            {
                if(control is Button)
                    botones.Add((Button)control);
            }
            foreach(Button b in botones)
            {
                b.Click += PulsarBoton;
            }
        }
        private void PulsarBoton(object? sender, EventArgs e)
        {
            contador += 1;
            txtTexto.Text = contador.ToString();
            ((Button)sender).BackColor = Color.LightCoral;
        }
    }
}
