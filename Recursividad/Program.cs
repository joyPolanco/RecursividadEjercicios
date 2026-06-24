using System;

namespace Depreciacion
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║   CÁLCULO DE DEPRECIACIÓN POR SALDO DECRECIENTE          ║");
            Console.WriteLine("║   Usando Recursividad                                    ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════╝\n");

            try
            {
                // EJEMPLO 1: Laptop del enunciado
                Console.WriteLine("EJEMPLO 1: Laptop");
                Console.WriteLine("─────────────────────────────────────────────────────────");
                decimal valorLaptop = 1000;
                decimal tasaDepreciacion = 20;

                Depreciacion laptop = new Depreciacion(valorLaptop, tasaDepreciacion);
                Console.WriteLine($"Información: {laptop}\n");

                Console.WriteLine("Depreciación anual:");
                for (int año = 0; año <= 3; año++)
                {
                    string valor = laptop.ObtenerValorFormateado(año);
                    Console.WriteLine($"  Año {año}: ${valor}");
                }

                // EJEMPLO 2: Vehículo
                Console.WriteLine("\nEJEMPLO 2: Vehículo");
                Console.WriteLine("─────────────────────────────────────────────────────────");
                decimal valorVehiculo = 25000;
                decimal tasaVehiculo = 15;

                Depreciacion vehiculo = new Depreciacion(valorVehiculo, tasaVehiculo);
                Console.WriteLine($"Información: {vehiculo}\n");

                Console.WriteLine("Depreciación anual:");
                for (int año = 0; año <= 5; año++)
                {
                    string valor = vehiculo.ObtenerValorFormateado(año);
                    Console.WriteLine($"  Año {año}: ${valor}");
                }

                // EJEMPLO 3: Computadora de escritorio
                Console.WriteLine("\nEJEMPLO 3: Computadora de Escritorio");
                Console.WriteLine("─────────────────────────────────────────────────────────");
                decimal valorPC = 1500;
                decimal tasaPC = 25;

                Depreciacion pc = new Depreciacion(valorPC, tasaPC);
                Console.WriteLine($"Información: {pc}\n");

                Console.WriteLine("Depreciación anual:");
                for (int año = 0; año <= 4; año++)
                {
                    string valor = pc.ObtenerValorFormateado(año);
                    Console.WriteLine($"  Año {año}: ${valor}");
                }

                // SECCIÓN INTERACTIVA
                Console.WriteLine("\n\n═══════════════════════════════════════════════════════════");
                Console.WriteLine("SECCIÓN INTERACTIVA");
                Console.WriteLine("═══════════════════════════════════════════════════════════\n");

                Console.Write("Ingrese el valor inicial del activo ($): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal valorIngresado) || valorIngresado <= 0)
                {
                    Console.WriteLine("Valor inválido.");
                    return;
                }

                Console.Write("Ingrese la tasa de depreciación anual (%): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal tasaIngresada) || tasaIngresada < 0 || tasaIngresada > 100)
                {
                    Console.WriteLine("Tasa inválida (debe estar entre 0 y 100).");
                    return;
                }

                Console.Write("Ingrese el número de años a calcular: ");
                if (!int.TryParse(Console.ReadLine(), out int añosIngresados) || añosIngresados < 0)
                {
                    Console.WriteLine("Años inválidos.");
                    return;
                }

                Depreciacion activoUsuario = new Depreciacion(valorIngresado, tasaIngresada);
                Console.WriteLine($"\n{activoUsuario}\n");
                Console.WriteLine("Depreciación por año:");

                for (int año = 0; año <= añosIngresados; año++)
                {
                    string valor = activoUsuario.ObtenerValorFormateado(año);
                    Console.WriteLine($"  Año {año}: ${valor}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }
}