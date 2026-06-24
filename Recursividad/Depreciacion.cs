using System;

namespace Depreciacion
{
    /// <summary>
    /// Clase que calcula la depreciación de un activo fijo mediante el método
    /// de saldo decreciente usando recursividad.
    /// Fórmula: V(t) = V(t-1) * (1 - d/100)
    /// </summary>
    public class Depreciacion
    {
        private decimal valorInicial;
        private decimal tasaDepreciacion;

        /// <summary>
        /// Constructor que inicializa los parámetros de depreciación
        /// </summary>
        /// <param name="valor">Valor de compra original del activo</param>
        /// <param name="tasa">Tasa de depreciación anual (porcentaje: 0-100)</param>
        public Depreciacion(decimal valor, decimal tasa)
        {
            if (valor <= 0)
                throw new ArgumentException("El valor inicial debe ser mayor a 0");
            if (tasa < 0 || tasa > 100)
                throw new ArgumentException("La tasa debe estar entre 0 y 100");

            valorInicial = valor;
            tasaDepreciacion = tasa;
        }

        /// <summary>
        /// Calcula recursivamente el valor residual del activo después de t años
        /// Caso base: Si t = 0, retorna el valor inicial
        /// Caso recursivo: Si t > 0, retorna V(t-1) * (1 - d/100)
        /// </summary>
        /// <param name="años">Número de años transcurridos (debe ser >= 0)</param>
        /// <returns>Valor del activo después de t años</returns>
        public decimal CalcularValorResidual(int años)
        {
            // Validación: años no pueden ser negativos
            if (años < 0)
                throw new ArgumentException("Los años no pueden ser negativos");

            // CASO BASE: Si no han pasado años, retorna el valor original
            if (años == 0)
                return valorInicial;

            // CASO RECURSIVO: Aplica la depreciación al año anterior
            decimal factorRetencion = 1 - tasaDepreciacion / 100;
            return CalcularValorResidual(años - 1) * factorRetencion;
        }

        /// <summary>
        /// Retorna el valor residual formateado con 2 decimales para representar dinero
        /// </summary>
        /// <param name="años">Número de años</param>
        /// <returns>Valor formateado con 2 decimales</returns>
        public string ObtenerValorFormateado(int años)
        {
            decimal valor = CalcularValorResidual(años);
            return valor.ToString("F2");
        }

        /// <summary>
        /// Obtiene información del activo
        /// </summary>
        public override string ToString()
        {
            return $"Valor Inicial: ${valorInicial:F2} | Tasa Depreciación: {tasaDepreciacion}%";
        }
    }
}