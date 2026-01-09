using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form13ListaCompra : Form
    {
        public Form13ListaCompra()
        {
            InitializeComponent();
            lstProductos.SelectionMode = SelectionMode.MultiExtended;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            for (int i = lstProductos.SelectedIndices.Count - 1; i >= 0; i--)
            {
                int index = lstProductos.SelectedIndices[i];
                lstAlmacen.Items.Add(lstProductos.Items[index]);
                lstProductos.Items.RemoveAt(index);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            lstProductos.Items.Add(txtProducto.Text);
            txtProducto.Focus();
            txtProducto.SelectAll();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            for (int i = lstProductos.SelectedIndices.Count - 1; i >= 0; i--)
            {
                int index = lstProductos.SelectedIndices[i];
                lstProductos.Items.RemoveAt(index);

            }
        }

        private void btnBorrarTodo_Click(object sender, EventArgs e)
        {
            for (int i = lstProductos.Items.Count - 1; i >= 0; i--)
            {
                lstProductos.Items.RemoveAt(i);

            }
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            for (int i = lstProductos.Items.Count - 1; i >= 0; i--)
            {
                lstAlmacen.Items.Add(lstProductos.Items[i]);
                lstProductos.Items.RemoveAt(i);

            }
        }

        private void btnSubir_Click(object sender, EventArgs e)
        {
            int select = lstAlmacen.SelectedIndex;

            if (select > 0 && select != -1)
            {
                object item = lstAlmacen.Items[select];
                lstAlmacen.Items.RemoveAt(select);
                lstAlmacen.Items.Insert(select - 1, item);
                lstAlmacen.SelectedIndex = select - 1;
            }


        }

        private void btnBajar_Click(object sender, EventArgs e)
        {
            int select = lstAlmacen.SelectedIndex;

            if (select < lstAlmacen.Items.Count - 1 && select !=-1)
            {
                object item = lstAlmacen.Items[select];
                lstAlmacen.Items.RemoveAt(select);
                lstAlmacen.Items.Insert(select + 1, item);
                lstAlmacen.SelectedIndex = select + 1;
            }
        }
    }
}
