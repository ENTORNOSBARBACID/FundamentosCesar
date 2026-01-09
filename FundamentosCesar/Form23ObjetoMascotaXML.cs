using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using ProyectoClases.Models;

namespace FundamentosCesar
{
    public partial class Form23ObjetoMascotaXML : Form
    {
        XmlSerializer serializer;
        public Form23ObjetoMascotaXML()
        {
            InitializeComponent();
            this.serializer = new XmlSerializer(typeof(Mascota));
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            Mascota mascota = null;
            using (StreamReader reader = new StreamReader("mascota.xml"))
            {
                mascota = (Mascota)this.serializer.Deserialize(reader);
                reader.Close();
                this.txtNombre.Text = mascota.Nombre;
                this.txtRaza.Text = mascota.Raza;
                this.txtEdad.Text = mascota.Edad.ToString();
                
                    using (MemoryStream ms = new MemoryStream(mascota.image))
                    {
                        this.pictureBox1.Image = Image.FromStream(ms);
                    }
                
            }


        }

        private async void btnEscribir_Click(object sender, EventArgs e)
        {
            Mascota mascota = new Mascota();
            mascota.Nombre = this.txtNombre.Text;
            mascota.Raza = this.txtRaza.Text;
            mascota.Edad = int.Parse(this.txtEdad.Text);
            mascota.image = File.ReadAllBytes(openFileDialog1.FileName);
            using (StreamWriter writer = new StreamWriter("mascota.xml"))
            {
                this.serializer.Serialize(writer, mascota);
                await writer.FlushAsync();
                writer.Close();
            }
            this.txtRaza.Clear();
            this.txtNombre.Clear();
            this.txtEdad.Clear();
            this.pictureBox1.Image = null;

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
