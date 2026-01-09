using System;
using System.Collections.Generic;
using System.Text;
using ProyectoClases.Models;

namespace ProyectoClases.HelperFiles
{
    public class HelpersMascotas
    {
        public List<Mascota> Mascotas { get; set; }
        //Queremos almacenar de forma sdisica las mascotas en files
        private HelperFile helper;
        private string ruta;
        public HelpersMascotas()
        {
            this.Mascotas = new List<Mascota>();
            this.helper = new HelperFile();
            this.ruta="mascotas.txt";
        }
        private void ConvertirMascotasList(string data)
        {
            //Convertir el string del read a list
            //Garfield,gato@Pluto,perro
            this.Mascotas.Clear();
            string[] datosMascota = data.Split('@');
            foreach(string propiedades in datosMascota)
            {
                string[] datos = propiedades.Split(',');
                Mascota mascota = new Mascota();
                mascota.Nombre = datos[0];
                mascota.Raza = datos[1];
                this.Mascotas.Add(mascota);
            }
        }
        private string ConverturMascotasString()
        {
            string data="";
            foreach(Mascota mascota in this.Mascotas)
            {
                string propiedades = mascota.Nombre + "," + mascota.Raza;
                data += propiedades + "@";
            }
            data = data.TrimEnd('@');
            return data;
        }
        public async Task WriteMascotasAsync()
        {
            string data = this.ConverturMascotasString();
            await this.helper.WriteFileAsync(this.ruta, data);
        }
        public async Task ReadMascotasAsync()
        {
            string data = await this.helper.ReadFileAsync(this.ruta);
            this.ConvertirMascotasList(data);
        }
    }
}
