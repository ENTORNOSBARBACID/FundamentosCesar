using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form18SumarCheckbox : Form
    {
        int c = 0;
        public Form18SumarCheckbox()
        {
            InitializeComponent();
            List<CheckBox> cb = new List<CheckBox>();
            Random random = new Random();
            foreach (CheckBox b in panel1.Controls)
            {
                b.Click += SumarBotones;
                cb.Add(b);
            }
            foreach (CheckBox c in cb)
            {
                c.Text = random.Next(1, 100).ToString();
            }
        }
        void SumarBotones(object sender, EventArgs e)
        {
            int calculo = 0;
            CheckBox cb = (CheckBox)sender;
            if (cb.Checked)
            {
                calculo = int.Parse(cb.Text);
                c += calculo;
            }
            else
            {
                calculo = int.Parse(cb.Text);
                c -= calculo;
            }
                txtResultado.Text = c.ToString();
        }
    }
}
