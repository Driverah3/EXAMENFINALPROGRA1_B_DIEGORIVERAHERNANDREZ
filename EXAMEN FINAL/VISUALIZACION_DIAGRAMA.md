# VISUALIZACION DEL PROYECTO - DIAGRAMA COMPLETO

## 1 ARQUITECTURA GENERAL

```
┌───────────────────────────────────────────────────────────────────────┐
│                                                                       │
│                   CLÍNICA VETERINARIA - ARQUITECTURA                 │
│                                                                       │
└───────────────────────────────────────────────────────────────────────┘

                         ┏━━━━━━━━━━━━━━━━━━━━┓
                         ┃  USUARIO (Consola)  ┃
                         ┗━━━━━━━┳━━━━━━━━━━━━┛
                                 │
                     ╔═══════════╩═══════════╗
                     ▼                       ▼
          ┌──────────────────┐     ┌──────────────────┐
          │  MENU PRINCIPAL  │     │  INPUT VALIDADO  │
          │   (WHILE loop)   │     │  (IF/TryParse)   │
          │   (SWITCH case)  │     │  (Error handling)│
          └────────┬─────────┘     └──────────────────┘
                   │
        ┌──────────┼──────────┐
        │          │          │
        ▼          ▼          ▼
    Registrar  Listar     Buscar
    Eliminar   Ordenar    Stats
         │      │         │
         └──────┴─────────┘
                │
      ┌─────────▼─────────┐
      │CLINICAVETERINARIA │
      │  (Negocio Logic)  │
      │  - Validación     │
      │  - LINQ Query     │
      │  - Try-Catch      │
      └────────┬──────────┘
               │
    ┌──────────┼──────────┐
    ▼          ▼          ▼
┌────────┐ ┌─────────┐ ┌──────┐
│ List   │ │ LINQ    │ │ File │
│Mascota │ │ Queries │ │ I/O  │
└───┬────┘ └────┬────┘ └──┬───┘
    │           │         │
    └───────────┼─────────┘
                ▼
          ┌──────────────┐
          │ mascotas.txt │
          │ (Persistencia)
          └──────────────┘
```

---

## 2 CAPAS DE LA APLICACIÓN

```
╔════════════════════════════════════════════════════════════════╗
║                  CAPA DE PRESENTACIÓN                          ║
║               (Veterinaria.App - Program.cs)                   ║
║                                                                ║
║  • Menu interactivo (WHILE)                                    ║
║  • SWITCH para opciones                                        ║
║  • IF para validaciones                                        ║
║  • FOR/FOREACH para iterar                                     ║
║  • Input/Output console                                        ║
╚════════════════════╤═══════════════════════════════════════════╝
                     │ Instancia
                     ▼
╔════════════════════════════════════════════════════════════════╗
║               CAPA DE LÓGICA DE NEGOCIO                        ║
║           (Veterinaria.Modelos - ClinicaVeterinaria.cs)       ║
║                                                                ║
║  • Validaciones (IF)                                           ║
║  • CRUD operations                                             ║
║  • List<Mascota> en memoria                                    ║
║  • LINQ queries (Any, FirstOrDefault, OrderBy, GroupBy)       ║
║  • Persistencia (GuardarEnArchivo, CargarDesdeArchivo)        ║
║  • Try-Catch para errores I/O                                  ║
╚════════════════════╤═══════════════════════════════════════════╝
                     │ Serializa
                     ▼
╔════════════════════════════════════════════════════════════════╗
║                  CAPA DE PERSISTENCIA                          ║
║                 (mascotas.txt - Archivo)                       ║
║                                                                ║
║  • Formato: Nombre|Tipo|Edad|Propietario|Peso                 ║
║  • UTF-8 text file                                             ║
║  • Sincronizado con List<Mascota>                              ║
║  • Carga automática al inicio                                  ║
║  • Guardado automático en cambios                              ║
╚════════════════════════════════════════════════════════════════╝
```

---

## 3 FLUJO DE EJECUCIÓN - REGISTRAR MASCOTA

```
USUARIO SELECCIONA OPCIÓN 1
    │
    ▼
┌─────────────────────────────────────────┐
│ Program.cs: RegistrarNuevaMascota()     │
├─────────────────────────────────────────┤
│ Console.Write("Nombre: ")               │
│ string nombre = Console.ReadLine()      │
│ Console.Write("Tipo: ")                 │
│ string tipo = Console.ReadLine()        │
│ Console.Write("Edad: ")                 │
│ int.TryParse(..., out int edad)  ◄─ IF │
│ // ... más inputs                       │
└────────────────────┬────────────────────┘
                     │
                     ▼
        ┌──────────────────────────┐
        │ clinica.RegistrarMascota │
        │ (nombre, tipo, edad, ..)  │
        └────────────┬─────────────┘
                     │
              ┌──────┴──────┐
              ▼             ▼
        ┌────────────┐ ┌──────────┐
        │ VALIDAR    │ │ SI TODO   │
        │            │ │ OK        │
        │ • ¿Vacío?  │ │ ────────  │
        │ • ¿Existe? │ │ new Mascota
        │ • ¿Válido? │ │ add List
        └─────┬──────┘ │ save file
              │        └──────────┘
              │           │
        ERROR           OK
              │           │
              └─────┬─────┘
                    ▼
          Console.WriteLine()
                    │
                    ▼
              VOLVER AL MENÚ
```

---

## 4️⃣ FLUJO DE DATOS - LISTAR MASCOTAS

```
USUARIO SELECCIONA OPCIÓN 2
    │
    ▼
Program.cs: ListarTodasLasMascotas()
    │
    ├─ List<Mascota> mascotas = clinica.ListarMascotas()
    │
    ├─ IF (mascotas.Count == 0)  ─────┐
    │                                 │
    │     ┌───────────────────────────┘
    │     │
    │     ├─ SI (vacío)
    │     │   └─‾ "No hay mascotas"
    │     │
    │     └─ NO (tiene datos)
    │         │
    │         ▼
    │     FOR (int i=0; i<mascotas.Count; i++)
    │     {
    │       m = mascotas[i]
    │       Console.WriteLine($"{i+1}. {m}")
    │     }
    │     
    │     Salida:
    │     1. Firulais | Perro | 5 años | Juan Pérez | 25.5 kg
    │     2. Misu | Gato | 3 años | María López | 4.2 kg
    │     3. Rex | Perro | 7 años | Carlos López | 30.0 kg
    │
    ▼
VOLVER AL MENÚ
```

---

## 5️⃣ FLUJO DE PERSISTENCIA

```
           APLICACIÓN INICIA
                  │
                  ▼
        ┌─────────────────────┐
        │ new ClinicaVeterinaria()
        │     Constructor      │
        └────────┬────────────┘
                 │
                 ▼
        CargarDesdeArchivo()
        (Privado)
        │
        ├─ ¿mascotas.txt existe?
        │   │
        │   ├─ NO ──► List<Mascota> vacía
        │   │
        │   └─ SÍ ──► Leer líneas
        │            │
        │            └─ FOR/WHILE
        │               ├─ Validar formato
        │               ├─ Parsear campos
        │               ├─ Crear Mascota
        │               └─ Agregar a List
        │
        ▼
   SESIÓN ACTIVA
        │
        ├─ Usuario registra mascota
        │   │
        │   └─► GuardarEnArchivo()
        │
        ├─ Usuario elimina mascota
        │   │
        │   └─► GuardarEnArchivo()
        │
        ├─ Usuario modifica (búsqueda + nueva)
        │   │
        │   └─► GuardarEnArchivo()
        │
        ▼
   Usuario selecciona SALIR
        │
        ▼
   APLICACIÓN TERMINA
        │
        ▼
   (mascotas.txt persiste)
        │
        ▼
   PRÓXIMA EJECUCIÓN
   Carga datos guardados
```

---

## 6️⃣ ESTRUCTURA DE CLASES

```
┌─────────────────────────────────────────────────────────┐
│                    MASCOTA                              │
├─────────────────────────────────────────────────────────┤
│ (public class - DTO)                                    │
│                                                         │
│ PROPIEDADES (Public):                                   │
│ ├─ Nombre: string                                       │
│ ├─ Tipo: string                                         │
│ ├─ Edad: int                                            │
│ ├─ Propietario: string                                  │
│ └─ Peso: double                                         │
│                                                         │
│ MÉTODOS:                                                │
│ ├─ Mascota()              [Constructor default]         │
│ ├─ Mascota(...)           [Constructor full]            │
│ └─ ToString()             [Override]                    │
│                                                         │
│ RESPONSABILIDAD: Representar datos de mascota          │
│ PATRÓN: Plain Old C# Object (POCO)                      │
└─────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────┐
│               CLINICAVETERINARIA                         │
├─────────────────────────────────────────────────────────┤
│ (public class - Service)                                │
│                                                         │
│ ATRIBUTOS PRIVADOS:                                     │
│ ├─ mascotas: List<Mascota>        [Encapsulado]        │
│ └─ rutaArchivo: string             [Interno]            │
│                                                         │
│ MÉTODOS PÚBLICOS:                                       │
│ ├─ RegistrarMascota()              [CREATE + Validar]   │
│ ├─ ListarMascotas()                [READ All]           │
│ ├─ BuscarPorNombre()               [READ Specific]      │
│ ├─ ObtenerMascotasConMayorPeso()  [READ Ordenado]      │
│ ├─ EliminarMascota()               [DELETE]             │
│ ├─ ContarPorTipo()                 [ANALYTICS]          │
│ └─ ObtenerTotal()                  [INFO]               │
│                                                         │
│ MÉTODOS PRIVADOS:                                       │
│ ├─ GuardarEnArchivo()              [Serializar]         │
│ └─ CargarDesdeArchivo()            [Deserializar]       │
│                                                         │
│ RESPONSABILIDAD: Gestionar colección de mascotas       │
│ PATRÓN: Service/Repository Pattern                      │
└─────────────────────────────────────────────────────────┘
```

---

## 7️⃣ OPERACIONES CRUD

```
        ┌─────────────────────┐
        │    OPERACIONES      │
        │    CRUD + SEARCH    │
        └────────┬────────────┘
                 │
    ┌────────────┼────────────┬──────────┐
    │            │            │          │
    ▼            ▼            ▼          ▼
  CREATE        READ         SEARCH    DELETE
    │            │            │          │
  Registrar    Listar      Buscar     Eliminar
  (opción 1)   (opción 2)  (opción 3) (opción 5)
    │            │            │          │
    ├─ IF        ├─ FOR       ├─ LINQ   ├─ LINQ
    ├─ Validar   ├─ Mostrar   │ First   ├─ Remove
    ├─ new       ├─ índice    └─ Case   └─ Save
    ├─ Add       └─ formato      insensitive
    └─ Save
    
    BONUS:
    ┌─────────────┬──────────────┐
    ▼             ▼              ▼
  STATISTICS    ORDER        COUNT
  (opción 6)    (opción 4)  (interno)
    │             │          │
  GroupBy      OrderBy      Count()
  GroupBy      Descending   LINQ
  Count()      LINQ         │
    │             │         └─ Totales
    │             │
    └─ Agrupado   └─ Ordenado
       por tipo       por peso
```

---

## 8️⃣ MENÚ INTERACTIVO (WHILE + SWITCH)

```
START
    │
    ▼
┌─────────────────────────────────────────┐
│  while (continuar == true)              │
├─────────────────────────────────────────┤
│                                         │
│  ┌───────────────────────────────┐      │
│  │  MOSTRAR MENÚ                 │      │
│  │  1. Registrar                 │      │
│  │  2. Listar                    │      │
│  │  3. Buscar                    │      │
│  │  4. Ordenar                   │      │
│  │  5. Eliminar                  │      │
│  │  6. Estadísticas              │      │
│  │  7. Salir                     │      │
│  └──────────┬────────────────────┘      │
│             │                           │
│   ┌─────────▼─────────┐                │
│   │ Leer entrada      │                │
│   │ int.TryParse()    │                │
│   └─────────┬─────────┘                │
│             │                           │
│   ┌─────────▼────────────────────────┐ │
│   │ switch (opcion)                  │ │
│   │ {                                │ │
│   │   case 1: ... break;             │ │
│   │   case 2: ... break;             │ │
│   │   case 3: ... break;             │ │
│   │   case 4: ... break;             │ │
│   │   case 5: ... break;             │ │
│   │   case 6: ... break;             │ │
│   │   case 7: continuar=false;break; │ │
│   │   default: Error;                │ │
│   │ }                                │ │
│   └────────────────────────────────┘ │
│             │                         │
│             └────────┬────────────────┤
│                      ▼                │
│                   VOLVER AL WHILE     │
│                                       │
└─────────────────────────────────────┬─┘
                                      │
                           continuar==false
                                      │
                                      ▼
                                    END
```

---

## 9️⃣ FLUJO DE VALIDACIÓN

```
RegistrarMascota(nombre, tipo, edad, propietario, peso)
    │
    ├─ IF 1: ¿Nombre no nulo?
    │   │
    │   ├─ SÍ ──► Continuar
    │   └─ NO  ──► ❌ "Nombre vacío" → return false
    │
    ├─ IF 2: ¿Edad > 0 Y Peso > 0?
    │   │
    │   ├─ SÍ ──► Continuar
    │   └─ NO  ──► ❌ "Valores inválidos" → return false
    │
    ├─ IF 3: ¿Mascota no existe? (LINQ Any)
    │   │
    │   ├─ SÍ ──► Continuar
    │   └─ NO  ──► ❌ "Ya existe" → return false
    │
    ├─ TODO OK ──► Crear nueva mascota
    │              │
    │              ├─ new Mascota(...)
    │              ├─ mascotas.Add()
    │              ├─ GuardarEnArchivo()
    │              └─ "Registrada exitosamente"
    │
    └─ return true
```

---

## 🔟 USO DE LINQ EN EL PROYECTO

```
┌────────────────────────────────────────────────────────┐
│ LINQ UTILIZADO EN CLINICAVETERINARIA                   │
└────────────────────────────────────────────────────────┘

1. FirstOrDefault() - BÚSQUEDA
   ├─ Ubicación: BuscarPorNombre()
   ├─ Código: mascotas.FirstOrDefault(m => m.Nombre == "...")
   └─ Resultado: Mascota encontrada o null

2. OrderByDescending() - ORDENAMIENTO
   ├─ Ubicación: ObtenerMascotasConMayorPeso()
   ├─ Código: mascotas.OrderByDescending(m => m.Peso)
   └─ Resultado: List<Mascota> ordenada peso ↓

3. GroupBy() - AGRUPAMIENTO
   ├─ Ubicación: ContarPorTipo()
   ├─ Código: mascotas.GroupBy(m => m.Tipo)
   └─ Resultado: Dictionary<tipo, count>

4. Any() - VERIFICACIÓN
   ├─ Ubicación: RegistrarMascota()
   ├─ Código: mascotas.Any(m => m.Nombre == "...")
   └─ Resultado: bool (existe o no)
```

---

## 1️⃣1️⃣ COMPARATIVA: CON Y SIN LINQ

```
SIN LINQ (Código largo y error-prone):
────────────────────────────────────
public Mascota BuscarPorNombre(string nombre)
{
    for (int i = 0; i < mascotas.Count; i++)
    {
        if (mascotas[i].Nombre.Equals(nombre, 
            StringComparison.OrdinalIgnoreCase))
        {
            return mascotas[i];
        }
    }
    return null;
}


CON LINQ (Código conciso y seguro):
────────────────────────────────────
public Mascota BuscarPorNombre(string nombre)
{
    return mascotas.FirstOrDefault(m => 
        m.Nombre.Equals(nombre, 
            StringComparison.OrdinalIgnoreCase)
    );
}

1 línea vs 10 líneas
Más legible
Menos propenso a errores
```

---

## 1️⃣2️⃣ CICLO DE VIDA COMPLETO

```
    INICIO APLICACIÓN
          │
          ▼
    ┌──────────────────────┐
    │ Program.Main()       │
    │                      │
    │ clinica =            │
    │ new ClinicaVeterinaria()
    │                      │
    │ Llamadas:            │
    │ • Constructor        │
    │ • CargarDesdeArchivo │
    │   (Privado)          │
    └────────────┬─────────┘
                 │
                 ▼
    ┌──────────────────────┐
    │ WHILE (continuar)    │
    │ {                    │
    │   MostrarMenu()      │
    │   Leer entrada       │
    │   SWITCH (opción)    │
    │   {                  │
    │     case 1: ...      │
    │     case 2: ...      │
    │     // ...           │
    │   }                  │
    │ }                    │
    └────────────┬─────────┘
                 │
    ┌────────────┴─────────────┐
    │ EN CADA OPERACIÓN:       │
    │ • Validar entrada (IF)   │
    │ • Llamar método público  │
    │ • LINQ si es búsqueda    │
    │ • GuardarEnArchivo()     │
    │   (Privado)              │
    └────────────┬─────────────┘
                 │
                 ▼
    Usuario selecciona SALIR
    continuar = false
                 │
                 ▼
    Salir del WHILE
                 │
                 ▼
    FIN DE MAIN
    (Automáticamente se destruye ClinicaVeterinaria)
                 │
                 ▼
    PROGRAMA TERMINA
    [mascotas.txt guardado]
```

---

## 1️⃣3️⃣ ESTRUCTURA DE CARPETAS

```
Veterinaria/
│
├─── Veterinaria.Modelos/
│    │
│    ├─── Mascota.cs
│    │    └─ class Mascota
│    │       └─ 5 propiedades public
│    │       └─ 3 métodos
│    │
│    ├─── ClinicaVeterinaria.cs
│    │    └─ class ClinicaVeterinaria
│    │       └─ 2 atributos private
│    │       └─ 9 métodos
│    │       └─ LINQ queries
│    │       └─ File I/O
│    │
│    └─── Veterinaria.Modelos.csproj
│
├─── Veterinaria.App/
│    │
│    ├─── Program.cs
│    │    └─ class Program
│    │       └─ Main() method
│    │       └─ 7 métodos estáticos UI
│    │       └─ WHILE + SWITCH
│    │       └─ Validación IF
│    │
│    └─── Veterinaria.App.csproj
│        └─ ProjectReference → Veterinaria.Modelos
│
├─── mascotas.txt
│    └─ Mascota 1 | Mascota 2 | ...
│
└─── Documentación/
     ├─── README.md (Índice)
     ├─── RESUMEN_EJECUTIVO.md
     ├─── MAPA_MENTAL_COMPLETO.md
     ├─── ARQUITECTURA_Y_DECISIONES.md
     ├─── GUIA_USO_Y_EJEMPLOS.md
     └─── VISUALIZACION_DIAGRAMA.md (este archivo)
```

---

## 🎓 RESUMEN DE FLUJO

```
                    USUARIO (Consola)
                          │
                          ▼
                    ┌─────────────┐
                    │ WHILE LOOP  │ ←─┐
                    │ Menu        │   │
                    └─────┬───────┘   │
                          │           │
                    ┌─────▼────────┐  │
                    │ SWITCH CASE  │  │
                    │ (opción)     │  │
                    └─────┬────────┘  │
                          │           │
          ┌───────────────┼───────────────┐
          │               │               │
          ▼               ▼               ▼
      Registrar        Listar          Buscar
      Eliminar        Ordenar         Stats
          │               │               │
          ▼               ▼               ▼
    ┌──────────────────────────────────────────┐
    │ ClinicaVeterinaria MÉTODOS               │
    │ ├─ Validación (IF)                       │
    │ ├─ LINQ Queries (si aplica)              │
    │ ├─ Try-Catch (si I/O)                    │
    │ └─ GuardarEnArchivo()                    │
    └──────────────────┬───────────────────────┘
                       │
                       ▼
              ┌────────────────┐
              │ mascotas.txt   │
              │ (Persistencia) │
              └────────────────┘
                       │
                       ▼
              Volver al WHILE loop
              (o salir si opción 7)
```

---

**Creado:** Junio 2026  
**Versión:** 1.0  
**Propósito:** Visualización completa del proyecto  
**Estado:** Completo
