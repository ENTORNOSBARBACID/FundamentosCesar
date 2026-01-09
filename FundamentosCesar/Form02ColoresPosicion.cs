using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form02ColoresPosicion : Form
    {
        public Form02ColoresPosicion()
        {
            InitializeComponent();
        }

        private void lblY_Click(object sender, EventArgs e)
        {

        }

        private void btnCambiar_Click(object sender, EventArgs e)
        {
            int X = int.Parse(txtX.Text);
            int Y = int.Parse(txtY.Text);
            int red = int.Parse(txtRed.Text);
            int green = int.Parse(txtGreen.Text);
            int blue = int.Parse(txtBlue.Text);

            btnResultado.Location = new Point(X, Y);
            btnResultado.BackColor=Color.FromArgb(red, green, blue);
            //this.BackColor= Color.FromArgb(red, green, blue);
        }
    }
}
