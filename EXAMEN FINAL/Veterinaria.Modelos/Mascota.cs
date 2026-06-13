namespace Veterinaria.Modelos
{
    /// <summary>
    /// CLASE MASCOTA
    /// Representa los datos de una mascota en la clínica veterinaria.
    /// 
    /// DECISIONES DE DISEÑO:
    /// - Propiedades públicas con get/set: Permite acceso flexible desde otras clases
    /// - Usa propiedades automáticas: Código más limpio y mantenible
    /// - No requiere validación aquí: La validación ocurre en ClinicaVeterinaria
    /// - Serializable fácilmente: Formato simple para archivos de texto
    /// </summary>
    public class Mascota
    {
        /// <summary>Nombre único identificador de la mascota</summary>
        public string Nombre { get; set; }

        /// <summary>Clasificación de la mascota (perro, gato, conejo, etc.)</summary>
        public string Tipo { get; set; }

        /// <summary>Edad en años de la mascota</summary>
        public int Edad { get; set; }

        /// <summary>Nombre completo del propietario de la mascota</summary>
        public string Propietario { get; set; }

        /// <summary>Peso en kilogramos de la mascota</summary>
        public double Peso { get; set; }

        // Constructor vacío para compatibilidad con serialización
        public Mascota()
        {
        }

        // Constructor con parámetros para crear mascotas rápidamente
        public Mascota(string nombre, string tipo, int edad, string propietario, double peso)
        {
            Nombre = nombre;
            Tipo = tipo;
            Edad = edad;
            Propietario = propietario;
            Peso = peso;
        }

        /// <summary>
        /// Sobrecarga de ToString para visualización clara de datos
        /// Retorna: String con formato legible de la mascota
        /// </summary>
        public override string ToString()
        {
            return $"Nombre: {Nombre} | Tipo: {Tipo} | Edad: {Edad} años | " +
                   $"Propietario: {Propietario} | Peso: {Peso} kg";
        }
    }
}
