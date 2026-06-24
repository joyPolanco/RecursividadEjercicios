#  Cálculo de Interés Compuesto - Capitalización Recursiva - C#

##  Descripción

Programa que calcula el **monto total acumulado de una inversión** después de n años utilizando el método de **interés compuesto anual con recursividad**.

**Fórmula Recursiva:**
```
C(0) = m           [Caso Base: Año 0, capital inicial]
C(n) = C(n-1) * (1 + i)    [Caso Recursivo: Cada año]
```

Donde:
- **m** = Capital inicial depositado
- **X** = Tasa de interés anual (porcentaje)
- **i** = Factor de interés (X/100)
- **n** = Tiempo de inversión en años
- **C(n)** = Monto total acumulado después de n años

---

##  Estructura del Proyecto

```
InteresCompuesto/
├── InteresCompuesto.cs              # Clase con lógica recursiva
├── Program.cs                       # Programa principal
├── InteresCompuestoRecursivo.csproj # Configuración del proyecto
└── README.md                        # Este archivo
```

---

##  Compilación y Ejecución

### Requisitos
- .NET 6.0 o superior
- Terminal o Command Prompt

### Compilar
```bash
dotnet build
```

### Ejecutar
```bash
dotnet run
```

---

##  Uso de la Clase

### Ejemplo Básico
```csharp
// Crear una instancia para $1000 con 5% interés anual
var inversion = new InteresCompuesto(1000, 5);

// Obtener el monto después de 5 años
decimal monto = inversion.CalcularMontoAcumulado(5);  // 1276.28

// Obtener el monto formateado con 2 decimales
string montoFormato = inversion.ObtenerMontoFormateado(5);  // "1276.28"

// Obtener el interés ganado
decimal interes = inversion.ObtenerInteresGanado(5);  // 276.28
```

### Métodos Disponibles

| Método | Descripción | Retorna |
|--------|-------------|---------|
| `CalcularMontoAcumulado(int años)` | Calcula el monto recursivamente | `decimal` |
| `ObtenerMontoFormateado(int años)` | Retorna el monto con 2 decimales | `string` |
| `ObtenerInteresGanado(int años)` | Calcula interés total ganado | `decimal` |
| `ToString()` | Información de la inversión | `string` |

---

##  Ejemplos de Salida

### Ejemplo 1: Inversión de $1,000 al 5%
```
Capital Inicial: $1000.00 | Tasa Interés: 5%

Monto acumulado por año:
  Año 0: $1000.00 | Interés ganado: $0.00
  Año 1: $1050.00 | Interés ganado: $50.00
  Año 2: $1102.50 | Interés ganado: $102.50
  Año 3: $1157.63 | Interés ganado: $157.63
  Año 4: $1215.51 | Interés ganado: $215.51
  Año 5: $1276.28 | Interés ganado: $276.28
```

### Ejemplo 2: Inversión de $5,000 al 8%
```
Capital Inicial: $5000.00 | Tasa Interés: 8%

Monto acumulado (años seleccionados):
  Año 0: $5000.00 | Interés ganado: $0.00
  Año 1: $5400.00 | Interés ganado: $400.00
  Año 2: $5832.00 | Interés ganado: $832.00
  Año 5: $7346.64 | Interés ganado: $2346.64
  Año 10: $10794.62 | Interés ganado: $5794.62
```

### Ejemplo 3: Inversión de $10,000 al 6% (20 años)
```
Capital Inicial: $10000.00 | Tasa Interés: 6%

Monto acumulado (cada 2 años):
  Año 0: $10000.00 | Interés ganado: $0.00
  Año 2: $11236.00 | Interés ganado: $1236.00
  Año 4: $12624.77 | Interés ganado: $2624.77
  Año 6: $14185.19 | Interés ganado: $4185.19
  Año 8: $15938.48 | Interés ganado: $5938.48
  Año 10: $17908.48 | Interés ganado: $7908.48
  Año 20: $32071.36 | Interés ganado: $22071.36
```

---

## Cómo Funciona la Recursividad

La función se llama a sí misma reduciendo los años en 1 hasta llegar al caso base:

```
C(5) con m=$1000, X=5%
  ↓ (factor = 1.05)
C(4) * 1.05
  ↓ (factor = 1.05)
C(3) * 1.05
  ↓ (factor = 1.05)
C(2) * 1.05
  ↓ (factor = 1.05)
C(1) * 1.05
  ↓ (factor = 1.05)
C(0) * 1.05 = 1000 * 1.05 = 1050
  ↓ Retorna hacia arriba
↓
C(1) = 1050
C(2) = 1050 * 1.05 = 1102.50
C(3) = 1102.50 * 1.05 = 1157.63
C(4) = 1157.63 * 1.05 = 1215.51
C(5) = 1215.51 * 1.05 = 1276.28
```

---

##  Validaciones Implementadas

✓ Capital inicial debe ser mayor a 0  
✓ Tasa de interés entre 0 y 100  
✓ Años no pueden ser negativos  
✓ Formato de salida con 2 decimales para valores monetarios  
✓ Manejo de excepciones  
✓ Cálculo de interés ganado

---

##  Criterios de Aceptación (Cumplidos)

- ✅ Programa maneja correctamente n=0 devolviendo el capital inicial
- ✅ La tasa se convierte internamente a decimal (X/100)
- ✅ Sistema soporta valores decimales para capital y tasa
- ✅ Código bien estructurado y documentado
- ✅ Ejemplos funcionales incluidos
- ✅ Cálculo recursivo puro sin bucles

---

##  Comparación: Interés Simple vs Compuesto

### Interés Simple (para referencia)
```
I = m * X * n / 100
```

### Interés Compuesto (este programa)
```
C(n) = m * (1 + X/100)^n
```

**Ejemplo con $1000 al 5% por 5 años:**
- Interés Simple: $250 → Total: $1250
- Interés Compuesto: $276.28 → Total: $1276.28
- **Diferencia: $26.28** (favor del compuesto)
