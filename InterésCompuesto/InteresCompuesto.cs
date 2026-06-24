using System;

namespace InterésCompuesto
{
    /// <summary>
    /// Clase que calcula el monto final de una inversión con interés compuesto
    /// anual utilizando recursividad.
    /// Fórmula: C(n) = C(n-1) * (1 + i)
    /// </summary>
    public class InteresCompuesto
    {
        private decimal capitalInicial;
        private decimal tasaInteres;

        /// <summary>
        /// Constructor que inicializa los parámetros de la inversión
        /// </summary>
        /// <param name="capital">Capital inicial depositado</param>
        /// <param name="tasa">Tasa de interés anual (porcentaje: 0-100)</param>
        public InteresCompuesto(decimal capital, decimal tasa)
        {
            if (capital <= 0)
                throw new ArgumentException("El capital inicial debe ser mayor a 0");
            if (tasa < 0 || tasa > 100)
                throw new ArgumentException("La tasa debe estar entre 0 y 100");

            capitalInicial = capital;
            tasaInteres = tasa;
        }

        /// <summary>
        /// Calcula recursivamente el monto acumulado después de n años
        /// Caso base: Si n = 0, retorna el capital inicial
        /// Caso recursivo: Si n > 0, retorna C(n-1) * (1 + i)
        /// donde i = tasa/100
        /// </summary>
        /// <param name="años">Número de años de inversión (debe ser >= 0)</param>
        /// <returns>Monto total acumulado después de n años</returns>
        public decimal CalcularMontoAcumulado(int años)
        {
            // Validación: años no pueden ser negativos
            if (años < 0)
                throw new ArgumentException("Los años no pueden ser negativos");

            // CASO BASE: Si no han pasado años, retorna el capital inicial
            if (años == 0)
                return capitalInicial;

            // CASO RECURSIVO: Aplica el crecimiento por interés al año anterior
            decimal factorCrecimiento = 1 + tasaInteres / 100;
            return CalcularMontoAcumulado(años - 1) * factorCrecimiento;
        }

        /// <summary>
        /// Retorna el monto acumulado formateado con 2 decimales para representar dinero
        /// </summary>
        /// <param name="años">Número de años</param>
        /// <returns>Monto formateado con 2 decimales</returns>
        public string ObtenerMontoFormateado(int años)
        {
            decimal monto = CalcularMontoAcumulado(años);
            return monto.ToString("F2");
        }

        /// <summary>
        /// Calcula el interés ganado en un período específico
        /// </summary>
        /// <param name="años">Número de años</param>
        /// <returns>Interés ganado (Monto Final - Capital Inicial)</returns>
        public decimal ObtenerInteresGanado(int años)
        {
            if (años < 0)
                throw new ArgumentException("Los años no pueden ser negativos");

            decimal montoFinal = CalcularMontoAcumulado(años);
            return montoFinal - capitalInicial;
        }

        /// <summary>
        /// Obtiene información de la inversión
        /// </summary>
        public override string ToString()
        {
            return $"Capital Inicial: ${capitalInicial:F2} | Tasa Interés: {tasaInteres}%";
        }
    }
}