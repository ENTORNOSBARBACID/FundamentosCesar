using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ProyectoClases
{
    public class Director:Empleado
    {
        public Director()
        {
            Debug.WriteLine("Constructor DIRECTOR");
            this.salarioMinimo = salarioMinimo + 200;
        }
        public override int getDiasVacaciones()
        {
            return 30;
        }
    }
}
