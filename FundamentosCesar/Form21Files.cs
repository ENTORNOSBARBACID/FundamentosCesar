using ProyectoClases.HelperFiles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace FundamentosCesar
{
    public partial class Form21Files : Form
    {
        public string Path { get; set; }
        HelperFile helper;
        public Form21Files()
        {
            InitializeComponent();
            //Cuando hablamos de rutas o caracteres especiales dentro de string tenemos dos formas de escribir dichos caracteres
            //1. C:\Carpeta\1.txt
            //Utilizar doble barra
            //this.Path = "C:\\Carpeta\\1.txt";
            //2. Utilizar @ antes del string y fuera del string
            //this.Path = @"C:\Carpeta\1.txt";
            this.Path = "file1.txt";
            this.helper = new HelperFile();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.lstLista.Items.Add(this.txtNombre.Text);
            this.txtNombre.SelectAll();
            this.txtNombre.Focus();
        }

        private async void btnLeer_Click(object sender, EventArgs e)
        {

            string content= await this.helper.ReadFileAsync(this.Path);
            this.txtContenido.Text = content;
            string[] nombres = content.Split(',');
            this.lstLista.Items.Clear();
            foreach(string name in nombres)
            {
                this.lstLista.Items.Add(name);
            }

            //FileInfo file = new FileInfo(this.Path);
            //using (TextReader reader= file.OpenText())
            //{
            //    string content = await reader.ReadToEndAsync();
            //    reader.Close();
            //    this.txtContenido.Text = content;
            //}
        }

        private async void btnWrite_Click(object sender, EventArgs e)
        {
            ////Tenemos una clase llamada fileInfo que nos devuelve un File 
            ////Y podemos generar un writer/reader
            //FileInfo file = new FileInfo(this.Path);
            ////Creamos el fichero
            //using (TextWriter writer = file.CreateText())
            //{
            //    string content = this.getNombresListBox();
            //    //Escribimos en el fichero
            //    await writer.WriteAsync(content);
            //    //Despues de escribir en cualquier fichero debemos liberar la memoria para que se quede fijo
            //    await writer.FlushAsync();
            //    //Cerramos el fichero
            //    writer.Close();
            //    MessageBox.Show("Fichero almacenado");
            //}

            string content = this.getNombresListBox();
            await this.helper.WriteFileAsync(this.Path, content);
            MessageBox.Show("Fichero almacenado");
        }
        public string getNombresListBox() {

            string data = "";
            foreach(string name in this.lstLista.Items)
            {
                data += name + ", ";
            }
            data = data.Trim(',');
            return data;
        }

    }
}
