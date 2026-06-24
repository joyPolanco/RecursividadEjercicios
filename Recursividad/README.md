#  Cálculo de Depreciación por Saldo Decreciente - C#

##  Descripción

Programa que calcula el **valor residual de un activo fijo** (computadora, vehículo, etc.) después de t años de uso, utilizando el método de **saldo decreciente con recursividad**.

**Fórmula Recursiva:**
```
V(0) = V           [Caso Base: Año 0, valor inicial]
V(t) = V(t-1) * (1 - d/100)    [Caso Recursivo: Cada año]
```

Donde:
- **V** = Valor de compra original
- **d** = Tasa de depreciación anual (porcentaje)
- **t** = Años transcurridos
- **V(t)** = Valor contable al final del año t

---

##  Estructura del Proyecto

```
Depreciacion/
├── Depreciacion.cs              # Clase con lógica recursiva
├── Program.cs                   # Programa principal
├── DepreciacionRecursiva.csproj # Configuración del proyecto
└── README.md                    # Este archivo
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
// Crear una instancia para una laptop de $1000 con 20% depreciación anual
var depreciacion = new Depreciacion(1000, 20);

// Obtener el valor después de 3 años
decimal valor = depreciacion.CalcularValorResidual(3);  // 512

// Obtener el valor formateado con 2 decimales
string valorFormato = depreciacion.ObtenerValorFormateado(3);  // "512.00"
```

### Métodos Disponibles

| Método | Descripción | Retorna |
|--------|-------------|---------|
| `CalcularValorResidual(int años)` | Calcula el valor recursivamente | `decimal` |
| `ObtenerValorFormateado(int años)` | Retorna el valor con 2 decimales | `string` |
| `ToString()` | Información del activo | `string` |

---

##  Ejemplos de Salida

### Ejemplo 1: Laptop
```
Valor Inicial: $1000.00 | Tasa Depreciación: 20%

Depreciación anual:
  Año 0: $1000.00
  Año 1: $800.00
  Año 2: $640.00
  Año 3: $512.00
```

### Ejemplo 2: Vehículo
```
Valor Inicial: $25000.00 | Tasa Depreciación: 15%

Depreciación anual:
  Año 0: $25000.00
  Año 1: $21250.00
  Año 2: $18062.50
  Año 3: $15353.13
  Año 4: $13050.16
  Año 5: $11092.63
```

### Ejemplo 3: Computadora
```
Valor Inicial: $1500.00 | Tasa Depreciación: 25%

Depreciación anual:
  Año 0: $1500.00
  Año 1: $1125.00
  Año 2: $843.75
  Año 3: $632.81
  Año 4: $474.61
```

---

##  Cómo Funciona la Recursividad

La función se llama a sí misma reduciendo los años en 1 hasta llegar al caso base:

```
V(3) con V₀=$1000, d=20%
  ↓
V(2) * 0.80
  ↓
V(1) * 0.80
  ↓
V(0) * 0.80 = 1000 * 0.80 = 800
  ↓
↑ Retorna hacia arriba
↓
V(1) = 800
V(2) = 800 * 0.80 = 640
V(3) = 640 * 0.80 = 512
```

---

##  Validaciones Implementadas

✓ Valor inicial debe ser mayor a 0  
✓ Tasa de depreciación entre 0 y 100  
✓ Años no pueden ser negativos  
✓ Formato de salida con 2 decimales para valores monetarios  
✓ Manejo de excepciones

---

## Criterios de Aceptación (Cumplidos)

- ✅ Programa con validación de años negativos
- ✅ Función recursiva que se llama pasando (t - 1)
- ✅ Resultado mostrado con dos decimales
- ✅ Código bien estructurado y documentado
- ✅ Ejemplos funcionales incluidos

