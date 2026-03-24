using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_LinQ_con_Join.clases
{
    /// <summary>
    /// ARD 23032026
    ///Se creó la clase Empleado para almacenar el catálogo de empleados con Id, nombre, puesto y fecha de ingreso, incluyendo un método para mostrar su información.
    /// </summary>
    internal class Empleado
    {
        public int Id;
        public string NombreCompleto;
        public string Puesto;
        public DateTime FechaIngreso;

        public Empleado(int id, string nombre, string puesto, DateTime fecha)
        {
            Id = id;
            NombreCompleto = nombre;
            Puesto = puesto;
            FechaIngreso = fecha;
        }

        public void MostrarInfo()
        {
            Console.WriteLine("ID: " + Id +
                              " | Nombre: " + NombreCompleto +
                              " | Puesto: " + Puesto +
                              " | Ingreso: " + FechaIngreso.ToShortDateString());
        }
    }
}
