using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ProyectoClases
{
    public class Empleado:Persona
    {
        protected int salarioMinimo { get; set; }
        
        public Empleado()//:base("Fernando", "Salcedo")
        {
            Debug.WriteLine("Constuctor EMPLEADO vacio");
            this.salarioMinimo = 2000;
        }
        public virtual int getDiasVacaciones()
        {
            return 22;
        }
        public int getSalarioMinimo()
        {
            return this.salarioMinimo;
        }
        public Empleado(string nombre, string apellido) //: base(nombre, apellido )
        {
            this.Nombre = nombre;
            this.Apellidos = apellido;
            Debug.WriteLine("Constructor EMPLEADO con dos parametros");
        }
    }
}
