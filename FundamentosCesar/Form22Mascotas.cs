using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ProyectoClases.HelperFiles;
using ProyectoClases.Models;

namespace FundamentosCesar
{
    public partial class Form22Mascotas : Form
    {
        HelpersMascotas helper;
        public Form22Mascotas()
        {
            InitializeComponent();
            this.helper = new HelpersMascotas();
        }
        private void dibujarMascotas()
        {
            lstMascotas.Items.Clear();
            foreach (Mascota mascota in this.helper.Mascotas)
            {
                string mascotas = mascota.Nombre + ", " + mascota.Raza;
                lstMascotas.Items.Add(mascotas);
            }
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            Mascota mascota = new Mascota();
            mascota.Nombre = txtNombre.Text;
            mascota.Raza = txtRaza.Text;
            this.helper.Mascotas.Add(mascota);
            this.dibujarMascotas();
        }

        private async void btnRead_Click(object sender, EventArgs e)
        {
            await this.helper.ReadMascotasAsync();
            this.dibujarMascotas();
        }

        private async void btnWrite_Click(object sender, EventArgs e)
        {
            await this.helper.WriteMascotasAsync();
            lstMascotas.Items.Clear();
        }
    }
}
