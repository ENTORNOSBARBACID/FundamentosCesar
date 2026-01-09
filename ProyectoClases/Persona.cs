using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ProyectoClases
{
    public enum TipoGenero { Masculino, Femenino}
    public enum Paises { España, Francia, Holanda, Andorra, Colombia }
    public class Persona
    {
        #region MetodosPolimorfismo
        public string GetNombreCompleto()
        {
            return this.Nombre + " " + this.Apellidos;
        }
        public string GetNombreCompleto( bool orden)
        {
            return this.Apellidos + " " + this.Nombre;
        }
        public string GetNombreCompleto(int num1)
        {
            return (this.Nombre + " " + this.Apellidos).ToUpper();
        }
        public string GetNombreCompleto(int num1, int num2)
        {
            return (this.Nombre + " " + this.Apellidos).ToLower();
        }
        #endregion

        #region propiedades
        public TipoGenero _Genero;
        public TipoGenero Genero
        {
            get { return this._Genero; }
            set
            {
                if (value != TipoGenero.Femenino && value != TipoGenero.Masculino)
                {
                    throw new Exception("Donde vas, alimaña");
                }
                else
                {
                    this._Genero = value;
                }
            }
        }
        public Paises Nacionalidad { get; set; }
        public Direccion Domicilio { get; set; }
        public Direccion DomicilioVacaciones { get; set; }
        public Persona()
        {
            this.Domicilio = new Direccion();
            this.DomicilioVacaciones = new Direccion();
        }
        public Persona(string nombre, string apellido)
        {
            this.Nombre = nombre;
            this.Apellidos = apellido;
            Debug.WriteLine("Constructor PERSONA con dos parametros");
        }

        public string Nombre { get; set; } 
        public string Apellidos { get; set; }
        private int _Edad;
        public int Edad
        {
           
            get { return this._Edad; }
            set {
                if(value < 0)
                    this._Edad = 0;
                else
                    this._Edad = value; }
        }
        private string _Descripcion { get; set; }
        public string this[int indice]
        {
            get { return this._Descripcion; }
            set { //Devolvemos una descripcion aleatoria de nuestro numero
                Random random = new Random();
                int dato = random.Next(1, 20);
                this._Descripcion = "Descripcion " + dato;
            }
        }

        #endregion

    }
}
