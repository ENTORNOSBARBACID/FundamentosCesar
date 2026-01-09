using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoClases
{
    public interface IFactura
    {
        //Solo tiene estructura de declaracion de elementos, no tiene codigo
        int PrecioBase { get; set; }
        int PrecioTotal { get; set; }
        void calcularIVA();
        void odioHacienda(int mucho);

    }
}
