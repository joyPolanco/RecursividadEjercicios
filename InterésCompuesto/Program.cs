using InterésCompuesto;
using System;

namespace InteresCompuestoRecursivo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║   CÁLCULO DE INTERÉS COMPUESTO - CAPITALIZACIÓN RECURSIVA ║");
            Console.WriteLine("║   Monto Total Acumulado de una Inversión                  ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════╝\n");

            try
            {
                // EJEMPLO 1: Inversión básica
                Console.WriteLine("EJEMPLO 1: Inversión Inicial de $1,000 al 5% Anual");
                Console.WriteLine("─────────────────────────────────────────────────────────");
                decimal capitalEjemplo1 = 1000;
                decimal tasaEjemplo1 = 5;

                InteresCompuesto inversion1 = new InteresCompuesto(capitalEjemplo1, tasaEjemplo1);
                Console.WriteLine($"Información: {inversion1}\n");

                Console.WriteLine("Monto acumulado por año:");
                for (int año = 0; año <= 5; año++)
                {
                    string monto = inversion1.ObtenerMontoFormateado(año);
                    decimal interes = inversion1.ObtenerInteresGanado(año);
                    Console.WriteLine($"  Año {año}: ${monto} | Interés ganado: ${interes:F2}");
                }

                // EJEMPLO 2: Inversión mayor con tasa más alta
                Console.WriteLine("\nEJEMPLO 2: Inversión de $5,000 al 8% Anual");
                Console.WriteLine("─────────────────────────────────────────────────────────");
                decimal capitalEjemplo2 = 5000;
                decimal tasaEjemplo2 = 8;

                InteresCompuesto inversion2 = new InteresCompuesto(capitalEjemplo2, tasaEjemplo2);
                Console.WriteLine($"Información: {inversion2}\n");

                Console.WriteLine("Monto acumulado por año:");
                for (int año = 0; año <= 10; año++)
                {
                    string monto = inversion2.ObtenerMontoFormateado(año);
                    decimal interes = inversion2.ObtenerInteresGanado(año);
                    Console.WriteLine($"  Año {año}: ${monto} | Interés ganado: ${interes:F2}");
                }

                // EJEMPLO 3: Inversión a largo plazo
                Console.WriteLine("\nEJEMPLO 3: Inversión de $10,000 al 6% Anual (20 años)");
                Console.WriteLine("─────────────────────────────────────────────────────────");
                decimal capitalEjemplo3 = 10000;
                decimal tasaEjemplo3 = 6;

                InteresCompuesto inversion3 = new InteresCompuesto(capitalEjemplo3, tasaEjemplo3);
                Console.WriteLine($"Información: {inversion3}\n");

                Console.WriteLine("Monto acumulado (cada 2 años):");
                for (int año = 0; año <= 20; año += 2)
                {
                    string monto = inversion3.ObtenerMontoFormateado(año);
                    decimal interes = inversion3.ObtenerInteresGanado(año);
                    Console.WriteLine($"  Año {año}: ${monto} | Interés ganado: ${interes:F2}");
                }

                // SECCIÓN INTERACTIVA
                Console.WriteLine("\n\n═══════════════════════════════════════════════════════════");
                Console.WriteLine("SECCIÓN INTERACTIVA");
                Console.WriteLine("═══════════════════════════════════════════════════════════\n");

                Console.Write("Ingrese el capital inicial ($): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal capitalIngresado) || capitalIngresado <= 0)
                {
                    Console.WriteLine("Capital inválido.");
                    return;
                }

                Console.Write("Ingrese la tasa de interés anual (%): ");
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

                InteresCompuesto inversionUsuario = new InteresCompuesto(capitalIngresado, tasaIngresada);
                Console.WriteLine($"\n{inversionUsuario}\n");
                Console.WriteLine("Monto acumulado por año:");

                for (int año = 0; año <= añosIngresados; año++)
                {
                    string monto = inversionUsuario.ObtenerMontoFormateado(año);
                    decimal interes = inversionUsuario.ObtenerInteresGanado(año);
                    Console.WriteLine($"  Año {año}: ${monto} | Interés ganado: ${interes:F2}");
                }

                // Resumen final
                Console.WriteLine("\n" + new string('─', 59));
                Console.WriteLine("RESUMEN FINAL");
                Console.WriteLine(new string('─', 59));

                decimal montoFinal = inversionUsuario.CalcularMontoAcumulado(añosIngresados);
                decimal interesFinal = inversionUsuario.ObtenerInteresGanado(añosIngresados);
                decimal porcentajeGanancia = (interesFinal / capitalIngresado) * 100;

                Console.WriteLine($"Capital Inicial:        ${capitalIngresado:F2}");
                Console.WriteLine($"Monto Final:            ${montoFinal:F2}");
                Console.WriteLine($"Interés Total Ganado:   ${interesFinal:F2}");
                Console.WriteLine($"Porcentaje de Ganancia: {porcentajeGanancia:F2}%");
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