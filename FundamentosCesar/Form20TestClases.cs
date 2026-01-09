using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ProyectoClases;

namespace FundamentosCesar
{
    public partial class Form20TestClases : Form
    {
        public Form20TestClases()
        {
            InitializeComponent();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {

            Persona person = new Persona();
            person.Nombre = "Joseto";
            person.Apellidos = "Reyes";
            person.Edad = 20;
            person.Genero = TipoGenero.Masculino;
            person.Nacionalidad = Paises.España;
            person.Domicilio.Calle = "Avenida Enero";
            person.Domicilio.Ciudad = "Madrid";
            person.Domicilio.CodigoPostal = 28027;
            person[0] = "Vamos 1";
            person[1] = "Vamos 2";
            person[2] = "Vamos 3";
            this.lstClases.Items.Add(person[0]);
            this.lstClases.Items.Add(person[1]);

            this.lstClases.Items.Add("Nombre: " + person.Nombre + ", Apellido: " + person.Apellidos + ", Edad: "
                + person.Edad + ", Genero: " + person.Genero + ", Nacionalidad: " + person.Nacionalidad);

            this.lstClases.Items.Add(
                    person.GetNombreCompleto(true)
                );

            this.lstClases.Items.Add("Direccion: " +
                person.Domicilio.Calle + ", " +
                person.Domicilio.Ciudad + ", " +
                person.Domicilio.CodigoPostal);

        }

        private void btnEmpleado_Click(object sender, EventArgs e)
        {
            Empleado emp = new Empleado();
            emp.Nombre = "Camaron";
            emp.Apellidos = "De la Isla";
            this.lstClases.Items.Add(emp.Nombre + " " + emp.Apellidos + " | "+emp.getSalarioMinimo()+" $" + " | " +
                emp.getDiasVacaciones());
            Director dir = new Director();
            dir.Nombre = "Alejandro";
            dir.Apellidos = "Cordoves";
            this.lstClases.Items.Add(dir.Nombre + " " + dir.Apellidos + " | " + dir.getSalarioMinimo() + " $"+ " | "+
                dir.getDiasVacaciones());

        }
    }
}
