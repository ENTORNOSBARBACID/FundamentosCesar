using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form03DiaNacimineto : Form
    {
        public Form03DiaNacimineto()
        {
            InitializeComponent();
        }

        private void btnResultado_Click(object sender, EventArgs e)
        {
            
            int dia = int.Parse(txtDia.Text);
            int mes = int.Parse(txtMes.Text);
            int año = int.Parse(txtAño.Text);

            if(mes==1)
            {
                mes = 13;
                año = año - 1;
            }
             else if (mes == 2)
              {
                mes = 14;
                año = año - 1;
              }

            int o1 = ((mes + 1) * 3) / 5;
            int o2 = año / 4;
            int o3 = año / 100;
            int o4 = año / 400;
            int o5 = dia + (mes * 2) + año + o1 + o2 - o3 + o4 + 2;
            int o6 = o5 / 7;
            int o7 = o5 - (o6 * 7);

            string dSemana = "";
            switch (o7)
            {
                case 0:
                    dSemana = "sabado";
                    break;
                case 1:
                    dSemana = "domingo";
                    break;
                case 2:
                    dSemana = "lunes";
                    break;
                case 3:
                    dSemana = "martes";
                    break;
                case 4:
                    dSemana = "miercoles";
                    break;
                case 5:
                    dSemana = "jueves";
                    break;
                case 6:
                    dSemana = "viernes";
                    break;

            }

            this.lblResultado.Text = "El dia de la semana es " + dSemana;

        }

    }
}
