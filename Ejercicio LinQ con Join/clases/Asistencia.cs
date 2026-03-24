using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_LinQ_con_Join.clases
{
    /// <summary>
    /// ARD 23032026
    ///Se creó la clase Asistencia para registrar la entrada y salida de los empleados, calcular horas trabajadas y mostrar la información básica de cada registro.
    /// </summary>
    internal class Asistencia
    {
        public int Id;
        public int IdEmpleado;
        public DateTime Fecha;
        public DateTime HoraEntrada;
        public DateTime? HoraSalida;

        public Asistencia(int id, int idEmpleado, DateTime fecha, DateTime entrada)
        {
            Id = id;
            IdEmpleado = idEmpleado;
            Fecha = fecha;
            HoraEntrada = entrada;
            HoraSalida = null;
        }

        public void RegistrarSalida()
        {
            HoraSalida = DateTime.Now;
        }

        public double CalcularHorasTrabajadas()
        {
            if (HoraSalida == null)
                return 0;

            double horas = (HoraSalida.Value - HoraEntrada).TotalHours;

            int h = (int)horas;
            if (horas > h) h++;

            return h;
        }

        public void MostrarInfoBasica()
        {
            Console.WriteLine("Empleado ID: " + IdEmpleado +
                              " | Fecha: " + Fecha.ToShortDateString() +
                              " | Entrada: " + HoraEntrada.ToShortTimeString() +
                              " | Salida: " + (HoraSalida == null ? "Pendiente" : HoraSalida.Value.ToShortTimeString()));
        }
    }
}
