using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form10coleccionGrafica : Form
    {
        public Form10coleccionGrafica()
        {
            InitializeComponent();
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            this.lstColeccion.Items.Add(txtNuevo.Text);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //string elemento = lstColeccion.SelectedItem.ToString();
            //lstColeccion.Items.Remove(elemento);
            int elemento = lstColeccion.SelectedIndex;
            lstColeccion.Items.RemoveAt(elemento);
        }

        private void btnBorrarTodo_Click(object sender, EventArgs e)
        {
            lstColeccion.Items.Clear();
        }

        private void lstColeccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(lstColeccion.SelectedIndex != -1)
            {
                lblIndex.Text = lstColeccion.SelectedIndex.ToString();
                lblIbm.Text = lstColeccion.SelectedItem.ToString();
            }
        }
    }
}
