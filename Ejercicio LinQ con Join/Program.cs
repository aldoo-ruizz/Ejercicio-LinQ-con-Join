using Ejercicio_LinQ_con_Join.clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_LinQ_con_Join
{
    /// <summary>
    /// ARD 23032026
    ///Se creó la clase principal para manejar listas de empleados y asistencias, implementar un menú y usar LINQ con JOIN para combinar y consultar la información.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Empleado> empleados = new List<Empleado>();
            List<Asistencia> asistencias = new List<Asistencia>();

            try
            {
                empleados.Add(new Empleado(1, "Juan Perez", "Ventas", DateTime.Now.AddYears(-2)));
                empleados.Add(new Empleado(2, "Ana Lopez", "Sistemas", DateTime.Now.AddYears(-1)));
                empleados.Add(new Empleado(3, "Carlos Ruiz", "RH", DateTime.Now.AddYears(-3)));
                empleados.Add(new Empleado(4, "Maria Torres", "Contabilidad", DateTime.Now.AddMonths(-8)));
                empleados.Add(new Empleado(5, "Luis Garcia", "Soporte", DateTime.Now.AddYears(-4)));
                empleados.Add(new Empleado(6, "Sofia Martinez", "Gerente", DateTime.Now.AddYears(-5)));

                asistencias.Add(new Asistencia(1, 1, DateTime.Today, DateTime.Now.AddHours(-8)));
                asistencias.Add(new Asistencia(2, 2, DateTime.Today, DateTime.Now.AddHours(-7)));
                asistencias.Add(new Asistencia(3, 3, DateTime.Today.AddDays(-1), DateTime.Now.AddHours(-9)));
                asistencias.Add(new Asistencia(4, 4, DateTime.Today.AddDays(-2), DateTime.Now.AddHours(-6)));
                asistencias.Add(new Asistencia(5, 5, DateTime.Today.AddDays(-3), DateTime.Now.AddHours(-8)));
                asistencias.Add(new Asistencia(6, 6, DateTime.Today.AddDays(-1), DateTime.Now.AddHours(-5)));
                asistencias.Add(new Asistencia(7, 1, DateTime.Today.AddDays(-4), DateTime.Now.AddHours(-8)));
                asistencias.Add(new Asistencia(8, 2, DateTime.Today.AddDays(-5), DateTime.Now.AddHours(-7)));

                asistencias[0].RegistrarSalida();
                asistencias[2].RegistrarSalida();
                asistencias[4].RegistrarSalida();
            }
            catch
            {
                Console.WriteLine("Error al cargar datos.");
            }

            int opcion;

            do
            {
                Console.WriteLine("\n=== SISTEMA DE CONTROL DE ASISTENCIA ===");
                Console.WriteLine("1. Ver catalogo de empleados");
                Console.WriteLine("2. Ver todos los registros");
                Console.WriteLine("3. Ver asistencias completas (JOIN)");
                Console.WriteLine("4. Buscar asistencias por empleado");
                Console.WriteLine("5. Buscar asistencias por fecha");
                Console.WriteLine("6. Ver empleados sin salida");
                Console.WriteLine("7. Registrar salida");
                Console.WriteLine("8. Salir");

                try
                {
                    opcion = int.Parse(Console.ReadLine());
                }
                catch
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        foreach (var e in empleados)
                            e.MostrarInfo();
                        break;

                    case 2:
                        foreach (var a in asistencias)
                            a.MostrarInfoBasica();
                        break;

                    case 3:
                        var join = from a in asistencias
                                   join e in empleados
                                   on a.IdEmpleado equals e.Id
                                   select new
                                   {
                                       e.NombreCompleto,
                                       e.Puesto,
                                       a.Fecha,
                                       a.HoraEntrada,
                                       a.HoraSalida,
                                       Horas = a.CalcularHorasTrabajadas()
                                   };

                        foreach (var x in join)
                        {
                            Console.WriteLine(x.NombreCompleto + " | " +
                                              x.Puesto + " | " +
                                              x.Fecha.ToShortDateString() + " | " +
                                              x.HoraEntrada.ToShortTimeString() + " | " +
                                              (x.HoraSalida == null ? "Pendiente" : x.HoraSalida.Value.ToShortTimeString()) + " | " +
                                              (x.HoraSalida == null ? "En curso" : x.Horas.ToString()));
                        }
                        break;

                    case 4:
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();

                        var porEmpleado = from a in asistencias
                                          join e in empleados on a.IdEmpleado equals e.Id
                                          where e.NombreCompleto.ToLower().Contains(nombre.ToLower())
                                          select new { e.NombreCompleto, a.Fecha, a.HoraEntrada };

                        foreach (var x in porEmpleado)
                            Console.WriteLine(x.NombreCompleto + " | " + x.Fecha);
                        break;

                    case 5:
                        Console.Write("Fecha (yyyy-mm-dd): ");
                        DateTime fecha;

                        if (DateTime.TryParse(Console.ReadLine(), out fecha))
                        {
                            var porFecha = asistencias.Where(a => a.Fecha.Date == fecha.Date);

                            foreach (var a in porFecha)
                                a.MostrarInfoBasica();
                        }
                        break;

                    case 6:
                        var sinSalida = asistencias.Where(a => a.HoraSalida == null);

                        foreach (var a in sinSalida)
                            a.MostrarInfoBasica();
                        break;

                    case 7:
                        Console.Write("ID asistencia: ");
                        int id;

                        if (int.TryParse(Console.ReadLine(), out id))
                        {
                            var asistencia = asistencias.FirstOrDefault(a => a.Id == id);

                            if (asistencia != null)
                            {
                                asistencia.RegistrarSalida();
                                Console.WriteLine("Salida registrada.");
                            }
                            else
                            {
                                Console.WriteLine("No encontrado.");
                            }
                        }
                        break;

                }

            } while (opcion != 8);
        }
    }
    }

