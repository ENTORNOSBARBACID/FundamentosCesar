using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form11ColeccionMultiple : Form
    {
        public Form11ColeccionMultiple()
        {
            InitializeComponent();
            lstColeccion.SelectionMode = SelectionMode.MultiExtended;
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            string elemen = txtNuevo.Text;
            lstColeccion.Items.Add(elemen);
            txtNuevo.Focus();
            txtNuevo.SelectAll();
        }

        private void btnSeleccionados_Click(object sender, EventArgs e)
        {
            string indice = "";
            string items = "";
            for (int i = 0; i < lstColeccion.Items.Count; i++)
            {
                object cosa = lstColeccion.Items[i];
                string text = cosa.ToString();
            }
            foreach (string item in lstColeccion.SelectedItems)
            {
                items += item + ", ";
            }
            foreach (int i in lstColeccion.SelectedIndices)
            {
                indice += i + ", ";
            }
            lblIbm.Text = items.Trim(',');
            lblIndex.Text = indice.Trim(',');
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            for(int i = lstColeccion.SelectedIndices.Count - 1; i >= 0; i--)
            {
                int index = lstColeccion.SelectedIndices[i];
                lstColeccion.Items.RemoveAt(index);

            }
        }
    }
}
