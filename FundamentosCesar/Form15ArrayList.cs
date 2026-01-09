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
    public partial class Form15ArrayList : Form
    {
        void metodoDelegado(object sender, EventArgs e)
        {

        }
        public Form15ArrayList()
        {
            InitializeComponent();

            List<Control> botones = new List<Control>();

            botones.Add(btn1);
            botones.Add(btn2);
            botones.Add(btn3);
            botones.Add(txtTexto);




            ArrayList coleccion = new ArrayList();
            coleccion.Add(btn1);
            coleccion.Add(btn2);
            coleccion.Add(btn3);


            foreach(Button b in coleccion)
            {
                b.BackColor = Color.LightCoral;
            }

            coleccion.Add(txtTexto);
            foreach(Control b in coleccion)
            {
                b.BackColor = Color.LightCoral;
                if( b is TextBox) 
                    ((TextBox)b).Paste();
            }
            this.btn1.Click += metodoDelegado;

        }

    }

}
