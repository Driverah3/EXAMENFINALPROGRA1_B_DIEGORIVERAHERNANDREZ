

### 3. MODIFICADORES DE ACCESO

#### Clase `Mascota`

```csharp
public class Mascota          // public - usable desde otras clases
{
    public string Nombre { get; set; }    // public - acceso directo
    public double Peso { get; set; }      // public - propiedades simples
}
```


#### Clase `ClinicaVeterinaria`

```csharp
public class ClinicaVeterinaria
{
    private List<Mascota> mascotas;       // private - encapsulación
    private string rutaArchivo;            // private - implementación interna
    
    public List<Mascota> ListarMascotas() // public - interfaz pública
    public bool RegistrarMascota(...)     // public - operación crítica
    
    private void GuardarEnArchivo()       // private - auxiliar interno
    private void CargarDesdeArchivo()     
}
```

**Justificación:**
- `mascotas` es private para forzar acceso a través de métodos
- Permite validación y control de acceso
- Cambios internos no rompena clientes externos
- Principio: **Encapsulación**

### 4. MÉTODOS DE INSTANCIA (Más de 3)

#### Métodos Públicos (Interfaz)

```csharp
1. RegistrarMascota()          // CREATE - agregar mascota
2. ListarMascotas()            // READ   - obtener todas
3. BuscarPorNombre()           // READ   - búsqueda específica
4. ObtenerMascotasConMayorPeso() // READ - ordenamiento
5. EliminarMascota()           // DELETE - remover mascota
6. ContarPorTipo()             // ANALYTICS - estadísticas
7. ObtenerTotal()              // INFO   - contador
```

#### Métodos Privados (Implementación)

```csharp
1. GuardarEnArchivo()          // Serializar datos
2. CargarDesdeArchivo()        // Deserializar datos
```

**Total: 9 métodos de instancia**

### 5. ESTRUCTURAS DE CONTROL

#### WHILE (Bucle Principal)

```csharp
// Program.cs - Línea ~32
while (continuar)
{
    MostrarMenu();
    // ... obtener opción
    switch (opcion)
    {
        // opciones
    }
}
// Mantiene aplicación activa hasta que usuario seleccione salir
// Permite múltiples operaciones en una sesión
```

#### SWITCH (Selección de Operación)

```csharp
// Program.cs - Línea ~51
switch (opcion)
{
    case 1: RegistrarNuevaMascota(clinica); break;
    case 2: ListarTodasLasMascotas(clinica); break;
    case 3: BuscarMascotaPorNombre(clinica); break;
    // ...
    default: Console.WriteLine("Opción inválida");
}
// Más limpio que múltiples IF-ELSE
// Rápido O(1) con tablas jump
// Fácil de leer y mantener
```

#### IF (Validación)

```csharp
// Validación 1: Entrada válida
if (!int.TryParse(entrada, out int opcion))
{
    Console.WriteLine("Error: número inválido");
    continue;
}

// Validación 2: Datos no nulos
if (string.IsNullOrWhiteSpace(nombre))
{
    return false;
}

// Validación 3: Búsqueda exitosa
if (encontrada != null)
{
    // mostrar resultado
}



```csharp
// Program.cs - ListarTodasLasMascotas()
for (int i = 0; i < mascotas.Count; i++)
{
    Console.WriteLine($"{i + 1}. {mascotas[i].ToString()}");
}
// Necesitamos índice para numeración (1, 2, 3, ...)
// Acceso indexado a List<T>

// ClinicaVeterinaria.cs - GuardarEnArchivo()
for (int i = 0; i < mascotas.Count; i++)
{
    Mascota m = mascotas[i];
    string linea = $"{m.Nombre}|{m.Tipo}|{m.Edad}|{m.Propietario}|{m.Peso}";
    lineas.Add(linea);
}
// Serialización de cada mascota
```

```csharp
// ClinicaVeterinaria.cs - CargarDesdeArchivo()
int indice = 0;
while (indice < lineas.Length)
{
    string linea = lineas[indice];
    
    if (string.IsNullOrWhiteSpace(linea))
    {
        indice++;
        continue;
    }
    
    // procesar línea...
    indice++;
}

// Program.cs - MostrarEstadisticas()
foreach (var tipo in conteo)
{
    Console.WriteLine($"   • {tipo.Key}: {tipo.Value} mascota(s)");
}



#### GuardarEnArchivo()

```csharp
private void GuardarEnArchivo()
{
    List<string> lineas = new List<string>();
    
    // Serializar cada mascota
    for (int i = 0; i < mascotas.Count; i++)
    {
        Mascota m = mascotas[i];
        string linea = $"{m.Nombre}|{m.Tipo}|{m.Edad}|{m.Propietario}|{m.Peso}";
        lineas.Add(linea);
    }
    
    // Escribir archivo (sobrescribe)
    File.WriteAllLines(rutaArchivo, lineas);
}
```



#### CargarDesdeArchivo()

```csharp
private void CargarDesdeArchivo()
{
    if (!File.Exists(rutaArchivo))
        return;
    
    string[] lineas = File.ReadAllLines(rutaArchivo);
    
    int indice = 0;
    while (indice < lineas.Length)
    {
        string linea = lineas[indice];
        
        if (string.IsNullOrWhiteSpace(linea))
        {
            indice++;
            continue;
        }
        
        string[] partes = linea.Split('|');
        
        if (partes.Length == 5)
        {
            try
            {
                // Parsear y crear mascota
                Mascota mascota = new Mascota(...);
                mascotas.Add(mascota);
            }
            catch (FormatException)
            {
                // Saltar línea con formato incorrecto
            }
        }
        
        indice++;
    }
}
```



### Menú Principal


La aplicación utiliza LINQ (Language Integrated Query) para operaciones complejas:

### FirstOrDefault() - Búsqueda

```csharp
// ClinicaVeterinaria.cs - BuscarPorNombre()
return mascotas.FirstOrDefault(m => m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

// Alternativa sin LINQ (más código):
foreach(var m in mascotas)
{
    if (m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
        return m;
}
return null;
```

### OrderByDescending() - Ordenamiento

```csharp
// ClinicaVeterinaria.cs - ObtenerMascotasConMayorPeso()
return mascotas.OrderByDescending(m => m.Peso).ToList();

// Alternativa sin LINQ (algoritmo de ordenamiento, ~20 líneas)
// LINQ es más conciso y legible
```

### GroupBy() - Agrupamiento

```csharp
// ClinicaVeterinaria.cs - ContarPorTipo()
var conteo = mascotas
    .GroupBy(m => m.Tipo)
    .ToDictionary(g => g.Key, g => g.Count());

// Resultado:
// {"Perro": 3, "Gato": 2, "Conejo": 1}
```

### Any() - Verificación

```csharp
// ClinicaVeterinaria.cs - RegistrarMascota()
if (mascotas.Any(m => m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
{
    // Ya existe mascota con este nombre
}
```

---

## CARACTERÍSTICAS ADICIONALES

### 1. Validación Robusta

```csharp
// Nombre no vacío
if (string.IsNullOrWhiteSpace(nombre))
    return false;

// Edad y peso positivos
if (edad <= 0 || peso <= 0)
    return false;

// Entrada numérica válida
if (!int.TryParse(Console.ReadLine(), out int edad))
    return false;

// Mascota no duplicada
if (mascotas.Any(m => m.Nombre.Equals(nombre, ...)))
    return false;
```

### 2. Interfaz Amigable

```csharp
Emojis y símbolos para mejor visualización
Mensajes de error claros
Menú estructurado
Saltos de línea organizados
```

### 3. Manejo de Errores

```csharp
try
{
    // Operación que puede fallar
    File.WriteAllLines(rutaArchivo, lineas);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

### 4. Estadísticas

```csharp
Total de mascotas
Conteo por tipo
Peso promedio
Mascota más pesada
```

---

## CÓMO USAR LA APLICACIÓN

### Compilación

```bash
cd "c:\Users\wtfom\Downloads\HTML\EXAMEN FINAL"
dotnet build
```

### Ejecución

```bash
dotnet run --project Veterinaria.App
```





