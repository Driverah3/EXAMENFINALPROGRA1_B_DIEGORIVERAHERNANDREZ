using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Veterinaria.Modelos
{
    /// <summary>
    /// CLASE CLINICAVETERINARIA
    /// Gestiona el registro y operaciones con mascotas en la clínica.
    /// 
    /// DECISIONES DE DISEÑO:
    /// 
    /// 1. ESTRUCTURA DE DATOS:
    ///    - List<Mascota>: Colección dinámica en memoria para acceso rápido
    ///    - Permite operaciones CRUD eficientes (Create, Read, Update, Delete)
    ///    - Se sincroniza periódicamente con archivo de texto
    /// 
    /// 2. PERSISTENCIA:
    ///    - Archivo mascotas.txt con formato separado por | (tuberías)
    ///    - Método GuardarEnArchivo(): Serializa la lista a texto
    ///    - Método CargarDesdeArchivo(): Deserializa desde texto a List<Mascota>
    ///    - Automatiza carga/guardado en constructor y métodos críticos
    /// 
    /// 3. MODIFICADORES DE ACCESO:
    ///    - Atributo mascotas: private (encapsulación, solo acceso a través de métodos)
    ///    - Métodos públicos: Interfaz de la clase para operaciones externas
    ///    - Métodos privados: Lógica auxiliar no expuesta al exterior
    /// 
    /// 4. MÉTODOS DE INSTANCIA (más de 3):
    ///    - RegistrarMascota(): Agrega nueva mascota a la lista
    ///    - ListarMascotas(): Retorna todas las mascotas registradas
    ///    - BuscarPorNombre(): Busca mascota específica (LINQ)
    ///    - ObtenerMascotasConMayorPeso(): Ordena por peso descendente
    ///    - GuardarEnArchivo(): Persistencia de datos
    ///    - CargarDesdeArchivo(): Recupera datos del archivo
    ///    - EliminarMascota(): Elimina mascota por nombre
    ///    - ConteoPorTipo(): Estadística de mascotas por tipo
    /// </summary>
    public class ClinicaVeterinaria
    {
        // ATRIBUTOS PRIVADOS - Encapsulación de datos
        /// <summary>Ruta del archivo donde se persisten las mascotas</summary>
        private string rutaArchivo = "mascotas.txt";

        /// <summary>Colección de mascotas en memoria (List: permite acceso indexado, búsqueda rápida)</summary>
        private List<Mascota> mascotas;

        /// <summary>
        /// Constructor de la clase
        /// Inicializa la lista de mascotas y carga datos previos del archivo
        /// </summary>
        public ClinicaVeterinaria()
        {
            // Inicializa la lista vacía
            mascotas = new List<Mascota>();

            // Carga datos existentes del archivo si existe
            CargarDesdeArchivo();
        }

        /// <summary>
        /// MÉTODO 1: REGISTRAR MASCOTA
        /// Agrega una nueva mascota a la clínica y guarda en archivo
        /// 
        /// Parámetros:
        ///   - nombre: Identificador único de la mascota
        ///   - tipo: Especie (perro, gato, conejo, etc.)
        ///   - edad: Años de vida
        ///   - propietario: Persona responsable
        ///   - peso: Kilogramos
        /// 
        /// Retorna: true si se registró exitosamente, false si ya existe
        /// 
        /// VALIDACIONES (IF):
        ///   - Verifica que no exista mascota con ese nombre
        ///   - Valida que los datos no sean nulos o vacíos
        /// </summary>
        public bool RegistrarMascota(string nombre, string tipo, int edad, string propietario, double peso)
        {
            // Validación 1: Verificar que el nombre no esté vacío
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("❌ Error: El nombre de la mascota no puede estar vacío.");
                return false;
            }

            // Validación 2: Verificar que no exista una mascota con el mismo nombre
            // LINQ para búsqueda eficiente
            if (mascotas.Any(m => m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine($"❌ Error: Ya existe una mascota con el nombre '{nombre}'.");
                return false;
            }

            // Validación 3: Verificar datos válidos
            if (edad <= 0 || peso <= 0)
            {
                Console.WriteLine("❌ Error: La edad y peso deben ser mayores a 0.");
                return false;
            }

            // Si todas las validaciones pasan, crear nueva mascota
            Mascota nuevaMascota = new Mascota(nombre, tipo, edad, propietario, peso);
            mascotas.Add(nuevaMascota);

            Console.WriteLine($"✅ Mascota '{nombre}' registrada exitosamente.");

            // Guardar cambios en archivo
            GuardarEnArchivo();
            return true;
        }

        /// <summary>
        /// MÉTODO 2: LISTAR TODAS LAS MASCOTAS
        /// Retorna una copia de la lista completa de mascotas
        /// 
        /// Retorna: List<Mascota> con todas las mascotas registradas
        /// 
        /// JUSTIFICACIÓN:
        ///   - Retorna copia para evitar modificaciones externas
        ///   - Si está vacía, retorna lista vacía (no null)
        /// </summary>
        public List<Mascota> ListarMascotas()
        {
            return new List<Mascota>(mascotas);
        }

        /// <summary>
        /// MÉTODO 3: BUSCAR MASCOTA POR NOMBRE
        /// Busca una mascota específica en la colección
        /// 
        /// Parámetros:
        ///   - nombre: Nombre de la mascota a buscar
        /// 
        /// Retorna: Objeto Mascota si existe, null si no se encuentra
        /// 
        /// TÉCNICA: LINQ - Find() (búsqueda O(n) eficiente)
        /// Búsqueda case-insensitive (ignora mayúsculas/minúsculas)
        /// </summary>
        public Mascota BuscarPorNombre(string nombre)
        {
            // LINQ: Find retorna la primera coincidencia o null
            return mascotas.FirstOrDefault(m => m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// MÉTODO 4: OBTENER MASCOTAS CON MAYOR PESO
        /// Retorna lista de mascotas ordenadas por peso (descendente)
        /// 
        /// Retorna: List<Mascota> ordenada de mayor a menor peso
        /// 
        /// TÉCNICA: LINQ OrderByDescending()
        /// Estructura de control: FOR (para iterar en presentación)
        /// </summary>
        public List<Mascota> ObtenerMascotasConMayorPeso()
        {
            // LINQ: Ordena por peso descendente
            return mascotas.OrderByDescending(m => m.Peso).ToList();
        }

        /// <summary>
        /// MÉTODO 5: CONTAR MASCOTAS POR TIPO
        /// Estadística que agrupa mascotas por su tipo
        /// 
        /// Retorna: Dictionary con tipo como clave y cantidad como valor
        /// </summary>
        public Dictionary<string, int> ContarPorTipo()
        {
            // LINQ: GroupBy agrupa por tipo y cuenta
            var conteo = mascotas
                .GroupBy(m => m.Tipo)
                .ToDictionary(g => g.Key, g => g.Count());

            return conteo;
        }

        /// <summary>
        /// MÉTODO 6: ELIMINAR MASCOTA
        /// Elimina una mascota de la clínica por nombre
        /// 
        /// Parámetros:
        ///   - nombre: Nombre de la mascota a eliminar
        /// 
        /// Retorna: true si se eliminó, false si no existe
        /// </summary>
        public bool EliminarMascota(string nombre)
        {
            // Buscar mascota
            Mascota mascota = BuscarPorNombre(nombre);

            if (mascota == null)
            {
                Console.WriteLine($"❌ No se encontró mascota con el nombre '{nombre}'.");
                return false;
            }

            // Eliminar de la lista
            mascotas.Remove(mascota);
            Console.WriteLine($"✅ Mascota '{nombre}' eliminada exitosamente.");

            // Guardar cambios
            GuardarEnArchivo();
            return true;
        }

        /// <summary>
        /// MÉTODO PRIVADO: GUARDAR EN ARCHIVO
        /// Serializa todas las mascotas al archivo mascotas.txt
        /// 
        /// FORMATO:
        /// Nombre|Tipo|Edad|Propietario|Peso
        /// Ejemplo:
        /// Firulais|Perro|5|Juan Pérez|25.5
        /// Misu|Gato|3|María López|4.2
        /// 
        /// TÉCNICA: File.WriteAllLines (escritura completa, sobrescribe archivo)
        /// ITERACIÓN: FOR (recorre lista y serializa cada mascota)
        /// </summary>
        private void GuardarEnArchivo()
        {
            try
            {
                // Lista para almacenar líneas serializadas
                List<string> lineas = new List<string>();

                // FOR: Itera sobre cada mascota en la lista
                for (int i = 0; i < mascotas.Count; i++)
                {
                    Mascota m = mascotas[i];
                    // Formato: Nombre|Tipo|Edad|Propietario|Peso
                    string linea = $"{m.Nombre}|{m.Tipo}|{m.Edad}|{m.Propietario}|{m.Peso}";
                    lineas.Add(linea);
                }

                // Escribe todas las líneas al archivo
                File.WriteAllLines(rutaArchivo, lineas);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al guardar archivo: {ex.Message}");
            }
        }

        /// <summary>
        /// MÉTODO PRIVADO: CARGAR DESDE ARCHIVO
        /// Deserializa mascotas desde el archivo mascotas.txt
        /// 
        /// TÉCNICA: File.ReadAllLines (lectura completa)
        /// ITERACIÓN: FOREACH (recorre líneas del archivo)
        /// CONTROL: IF/Try-Catch (validación de formato)
        /// </summary>
        private void CargarDesdeArchivo()
        {
            try
            {
                // Verificar que el archivo existe
                if (!File.Exists(rutaArchivo))
                {
                    Console.WriteLine($"📝 Archivo '{rutaArchivo}' no encontrado. Se creará al guardar datos.");
                    return;
                }

                // Leer todas las líneas del archivo
                string[] lineas = File.ReadAllLines(rutaArchivo);

                // WHILE con contador manual (alternativa a FOR)
                int indice = 0;
                while (indice < lineas.Length)
                {
                    string linea = lineas[indice];

                    // Validación: Saltar líneas vacías
                    if (string.IsNullOrWhiteSpace(linea))
                    {
                        indice++;
                        continue;
                    }

                    // Dividir la línea por el separador |
                    string[] partes = linea.Split('|');

                    // Validación: Verificar formato correcto
                    if (partes.Length == 5)
                    {
                        try
                        {
                            // Parsear datos
                            string nombre = partes[0];
                            string tipo = partes[1];
                            int edad = int.Parse(partes[2]);
                            string propietario = partes[3];
                            double peso = double.Parse(partes[4]);

                            // Crear mascota y agregar a lista
                            Mascota mascota = new Mascota(nombre, tipo, edad, propietario, peso);
                            mascotas.Add(mascota);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"⚠️  Línea ignorada por formato incorrecto: {linea}");
                        }
                    }

                    indice++;
                }

                Console.WriteLine($"✅ {mascotas.Count} mascota(s) cargada(s) del archivo.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al cargar archivo: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene el total de mascotas registradas
        /// </summary>
        public int ObtenerTotal()
        {
            return mascotas.Count;
        }
    }
}
