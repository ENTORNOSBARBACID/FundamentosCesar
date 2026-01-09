using ProyectoClases.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;
using ProyectoClases.Models;

namespace FundamentosCesar
{
    public partial class Form24ColeccionMascotasXML : Form
    {
        XmlSerializer serializer;
        ColeccionMascotas coleccion;
        public Form24ColeccionMascotasXML()
        {
            InitializeComponent();
            this.serializer = new XmlSerializer(typeof(ColeccionMascotas));
            this.coleccion = new ColeccionMascotas();
        }
        private void DibujarMascotas()
        {
            this.lstMascotas.Items.Clear();
            foreach (Mascota mascota in this.coleccion)
            {
                lstMascotas.Items.Add(mascota.Nombre);

            }
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            using (StreamReader reader = new StreamReader("listamascotas.xml"))
            {
                this.coleccion = (ColeccionMascotas)this.serializer.Deserialize(reader);

                reader.Close();
                this.DibujarMascotas();
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            using (StreamWriter writer = new StreamWriter("listamascotas.xml"))
            {
                this.serializer.Serialize(writer, this.coleccion);
                await writer.FlushAsync();
                writer.Close();
            }
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            Mascota mascota = new Mascota();
            mascota.Nombre = txtNombre.Text;
            mascota.Raza = txtRaza.Text;
            mascota.Edad = int.Parse(txtEdad.Text);
            this.coleccion.Add(mascota);
            DibujarMascotas();
            txtNombre.Clear();
            txtRaza.Clear();
            txtEdad.Clear();
        }

        private void lstMascotas_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstMascotas.SelectedIndex;
            if (index != -1)
            {
                Mascota mascota = this.coleccion[index];
                txtNombre.Text = mascota.Nombre;
                txtRaza.Text = mascota.Raza;
                txtEdad.Text = mascota.Edad.ToString();
            }
        }

        private void btnExaminar_Click(object sender, EventArgs e)
        {
            //Abrir el openfile para seleccionar la imagen
            this.openFileDialog1.ShowDialog();
            //Recuperamos la ruta de la imagen
            string path = this.openFileDialog1.FileName;
            //Dibujamos la imagen
            this.pictureBox1.Image = Image.FromFile(path);
        }
    }
}
