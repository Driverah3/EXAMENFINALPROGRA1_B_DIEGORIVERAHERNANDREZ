using System;
using System.Collections.Generic;
using Veterinaria.Modelos;

namespace Veterinaria.App
{
    /// <summary>
    /// APLICACIÓN DE CONSOLA - CLINICA VETERINARIA
    /// 
    /// PROPÓSITO:
    /// Interfaz de usuario interactiva para gestionar mascotas en una clínica veterinaria.
    /// 
    /// CARACTERÍSTICAS PRINCIPALES:
    /// 1. Menú principal con SWITCH para seleccionar operaciones
    /// 2. Validación de entrada del usuario (IF)
    /// 3. Bucle infinito WHILE para persistencia de sesión
    /// 4. Operaciones CRUD sobre mascotas
    /// 5. Persistencia automática en archivo de texto
    /// 
    /// DECISIONES DE DISEÑO:
    /// 
    /// ITERACIÓN PRINCIPAL:
    /// - WHILE(true): Permite que la aplicación continúe hasta que usuario seleccione salir
    /// - Men se redibuja en cada iteración para mejor UX
    /// 
    /// SELECCIÓN DE OPCIÓN:
    /// - SWITCH: Elegante para múltiples opciones (mejor que IF-ELSE encadenados)
    /// - Alternativa a: IF (opción == 1) { } ELSE IF (opción == 2) { }
    /// 
    /// VALIDACIÓN:
    /// - IF para verificar entrada válida
    /// - TRY-CATCH para manejo de errores en parsing de números
    /// 
    /// ITERACIÓN SOBRE DATOS:
    /// - FOR: Recorre lista de mascotas para mostrarlas con índices
    /// - FOREACH: Alternativa más limpia cuando no se necesita índice
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // Instancia única de la clínica (singleton de facto)
            ClinicaVeterinaria clinica = new ClinicaVeterinaria();

            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     SISTEMA DE GESTIÓN - CLÍNICA VETERINARIA 🐾            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            // ESTRUCTURA DE CONTROL: WHILE PRINCIPAL
            // Mantiene la aplicación corriendo hasta que usuario seleccione salir
            bool continuar = true;
            while (continuar)
            {
                MostrarMenu();

                // Solicitar opción al usuario
                Console.Write("\n👉 Selecciona una opción (1-7): ");
                string entrada = Console.ReadLine();

                // Validación IF: Verificar entrada válida (tryparse)
                if (!int.TryParse(entrada, out int opcion))
                {
                    Console.WriteLine("❌ Error: Debes ingresar un número válido.\n");
                    continue;
                }

                // ESTRUCTURA DE CONTROL: SWITCH
                // Más limpio y eficiente que múltiples IF-ELSE
                // Cada CASE representa una operación diferente
                switch (opcion)
                {
                    case 1:
                        RegistrarNuevaMascota(clinica);
                        break;

                    case 2:
                        ListarTodasLasMascotas(clinica);
                        break;

                    case 3:
                        BuscarMascotaPorNombre(clinica);
                        break;

                    case 4:
                        MostrarMascotasConMayorPeso(clinica);
                        break;

                    case 5:
                        EliminarMascota(clinica);
                        break;

                    case 6:
                        MostrarEstadisticas(clinica);
                        break;

                    case 7:
                        Console.WriteLine("\n👋 ¡Gracias por usar Clínica Veterinaria! Datos guardados automáticamente.");
                        continuar = false;
                        break;

                    default:
                        Console.WriteLine("❌ Opción inválida. Por favor, selecciona entre 1 y 7.\n");
                        break;
                }
            }
        }

        /// <summary>
        /// Muestra el menú principal de opciones
        /// </summary>
        static void MostrarMenu()
        {
            Console.WriteLine("\n┌────────────────────── MENÚ PRINCIPAL ──────────────────────┐");
            Console.WriteLine("│ 1. 📝 Registrar nueva mascota                               │");
            Console.WriteLine("│ 2. 📋 Listar todas las mascotas                             │");
            Console.WriteLine("│ 3. 🔍 Buscar mascota por nombre                             │");
            Console.WriteLine("│ 4. ⚖️  Mascotas con mayor peso                              │");
            Console.WriteLine("│ 5. ❌ Eliminar mascota                                      │");
            Console.WriteLine("│ 6. 📊 Mostrar estadísticas                                  │");
            Console.WriteLine("│ 7. 🚪 Salir                                                 │");
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        }

        /// <summary>
        /// OPERACIÓN 1: REGISTRAR NUEVA MASCOTA
        /// Solicita datos del usuario y registra la mascota
        /// 
        /// VALIDACIÓN: IF para verificar entrada válida
        /// </summary>
        static void RegistrarNuevaMascota(ClinicaVeterinaria clinica)
        {
            Console.WriteLine("\n╔═══════════════════════ REGISTRAR MASCOTA ═══════════════════╗");

            // Solicitar nombre
            Console.Write("Nombre de la mascota: ");
            string nombre = Console.ReadLine();

            // Solicitar tipo
            Console.Write("Tipo (perro, gato, conejo, etc.): ");
            string tipo = Console.ReadLine();

            // Solicitar edad con validación
            Console.Write("Edad (años): ");
            if (!int.TryParse(Console.ReadLine(), out int edad) || edad <= 0)
            {
                Console.WriteLine("❌ Error: La edad debe ser un número positivo.");
                return;
            }

            // Solicitar propietario
            Console.Write("Nombre del propietario: ");
            string propietario = Console.ReadLine();

            // Solicitar peso con validación
            Console.Write("Peso (kg): ");
            if (!double.TryParse(Console.ReadLine(), out double peso) || peso <= 0)
            {
                Console.WriteLine("❌ Error: El peso debe ser un número positivo.");
                return;
            }

            // Llamar método de registro
            clinica.RegistrarMascota(nombre, tipo, edad, propietario, peso);
        }

        /// <summary>
        /// OPERACIÓN 2: LISTAR TODAS LAS MASCOTAS
        /// Muestra todas las mascotas registradas
        /// 
        /// ITERACIÓN: FOR para mostrar con numeración
        /// Alternativa: FOREACH m in mascotas { }
        /// </summary>
        static void ListarTodasLasMascotas(ClinicaVeterinaria clinica)
        {
            Console.WriteLine("\n╔═══════════════════════ LISTAR MASCOTAS ═══════════════════╗");

            List<Mascota> mascotas = clinica.ListarMascotas();

            // IF: Validar que haya mascotas
            if (mascotas.Count == 0)
            {
                Console.WriteLine("⚠️  No hay mascotas registradas aún.");
                return;
            }

            Console.WriteLine($"\n📊 Total de mascotas: {mascotas.Count}\n");

            // FOR: Iterar y mostrar cada mascota con índice
            for (int i = 0; i < mascotas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {mascotas[i].ToString()}");
            }
        }

        /// <summary>
        /// OPERACIÓN 3: BUSCAR MASCOTA POR NOMBRE
        /// Realiza búsqueda y muestra resultados
        /// 
        /// IF: Valida resultado de búsqueda
        /// </summary>
        static void BuscarMascotaPorNombre(ClinicaVeterinaria clinica)
        {
            Console.WriteLine("\n╔═══════════════════════ BUSCAR MASCOTA ═══════════════════╗");
            Console.Write("Ingresa el nombre de la mascota a buscar: ");
            string nombre = Console.ReadLine();

            Mascota encontrada = clinica.BuscarPorNombre(nombre);

            // IF: Verificar si se encontró
            if (encontrada != null)
            {
                Console.WriteLine($"\n✅ Mascota encontrada:\n{encontrada.ToString()}");
            }
            else
            {
                Console.WriteLine($"\n❌ No se encontró mascota con el nombre '{nombre}'.");
            }
        }

        /// <summary>
        /// OPERACIÓN 4: MOSTRAR MASCOTAS CON MAYOR PESO
        /// Ordena mascotas por peso descendente
        /// 
        /// ITERACIÓN: FOR para mostrar orden descendente
        /// </summary>
        static void MostrarMascotasConMayorPeso(ClinicaVeterinaria clinica)
        {
            Console.WriteLine("\n╔═══════════════════ MASCOTAS POR PESO (Mayor a Menor) ═══════════╗");

            List<Mascota> ordenadas = clinica.ObtenerMascotasConMayorPeso();

            // IF: Validar que haya mascotas
            if (ordenadas.Count == 0)
            {
                Console.WriteLine("⚠️  No hay mascotas registradas aún.");
                return;
            }

            Console.WriteLine($"\n📊 Total de mascotas: {ordenadas.Count}\n");

            // FOR: Mostrar mascotas ordenadas por peso
            for (int i = 0; i < ordenadas.Count; i++)
            {
                Mascota m = ordenadas[i];
                Console.WriteLine($"{i + 1}. {m.Nombre} ({m.Tipo}) - Peso: {m.Peso} kg");
            }

            // Mostrar mascota más pesada
            if (ordenadas.Count > 0)
            {
                Console.WriteLine($"\n🏆 Mascota más pesada: {ordenadas[0].Nombre} con {ordenadas[0].Peso} kg");
            }
        }

        /// <summary>
        /// OPERACIÓN 5: ELIMINAR MASCOTA
        /// Permite borrar una mascota del registro
        /// </summary>
        static void EliminarMascota(ClinicaVeterinaria clinica)
        {
            Console.WriteLine("\n╔═══════════════════════ ELIMINAR MASCOTA ═══════════════════╗");
            Console.Write("Ingresa el nombre de la mascota a eliminar: ");
            string nombre = Console.ReadLine();

            clinica.EliminarMascota(nombre);
        }

        /// <summary>
        /// OPERACIÓN 6: MOSTRAR ESTADÍSTICAS
        /// Muestra información estadística sobre las mascotas
        /// 
        /// ITERACIÓN: FOREACH para recorrer diccionario
        /// </summary>
        static void MostrarEstadisticas(ClinicaVeterinaria clinica)
        {
            Console.WriteLine("\n╔═══════════════════════ ESTADÍSTICAS ═══════════════════╗");

            int total = clinica.ObtenerTotal();

            // IF: Validar datos
            if (total == 0)
            {
                Console.WriteLine("⚠️  No hay mascotas registradas para mostrar estadísticas.");
                return;
            }

            Console.WriteLine($"\n📈 Total de mascotas: {total}");

            // Obtener conteo por tipo
            Dictionary<string, int> conteo = clinica.ContarPorTipo();

            Console.WriteLine("\n🐾 Mascotas por tipo:");

            // FOREACH: Iterar sobre el diccionario de estadísticas
            foreach (var tipo in conteo)
            {
                Console.WriteLine($"   • {tipo.Key}: {tipo.Value} mascota(s)");
            }

            // Mostrar promedio de peso
            List<Mascota> todas = clinica.ListarMascotas();
            double pesoPromedio = 0;

            // FOR: Calcular suma de pesos
            for (int i = 0; i < todas.Count; i++)
            {
                pesoPromedio += todas[i].Peso;
            }
            pesoPromedio /= todas.Count;

            Console.WriteLine($"\n⚖️  Peso promedio: {pesoPromedio:F2} kg");
        }
    }
}

