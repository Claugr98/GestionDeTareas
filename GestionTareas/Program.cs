using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GestionTareas
{
    class Program
    {
        static List<Tarea> listaTareas = new List<Tarea>();
        static string rutaArchivo = "tareas.txt";

        static void Main(string[] args)
        {
            int opcion = -1;
            while (opcion != 0)
            {
                Console.WriteLine("\n--- GESTOR DE TAREAS ---");
                Console.WriteLine("1. Crear Tarea");
                Console.WriteLine("2. Buscar por Tipo");
                Console.WriteLine("3. Eliminar Tarea");
                Console.WriteLine("4. Exportar Tareas (TXT)");
                Console.WriteLine("5. Importar Tareas (TXT)");
                Console.WriteLine("0. Salir");
                Console.Write("Selecciona una opción: ");
                
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1: CrearTarea(); break;
                        case 2: BuscarPorTipo(); break;
                        case 3: EliminarTarea(); break;
                        case 4: ExportarTareas(); break;
                        case 5: ImportarTareas(); break;
                        case 0: Console.WriteLine("Saliendo del programa..."); break;
                        default: Console.WriteLine("Opción no válida."); break;
                    }
                }
            }
        }

        static void CrearTarea()
        {
            try {
                Console.Write("Nombre: "); string n = Console.ReadLine();
                Console.Write("Descripción: "); string d = Console.ReadLine();
                Console.Write("Tipo (0: Persona, 1: Trabajo, 2: Ocio): ");
                int tInt = int.Parse(Console.ReadLine());
                TipoTarea t = (TipoTarea)tInt;
                Console.Write("¿Es prioritaria? (escribe 'true' o 'false'): ");
                bool p = bool.Parse(Console.ReadLine());

                listaTareas.Add(new Tarea(n, d, t, p));
                Console.WriteLine("\n[OK] Tarea guardada con éxito.");
            } catch {
                Console.WriteLine("\n[ERROR] Datos incorrectos. La tarea no se creó.");
            }
        }

        static void BuscarPorTipo()
        {
            Console.Write("Tipo a buscar (Persona, Trabajo, Ocio): ");
            string busca = Console.ReadLine();
            
            var filtradas = listaTareas.Where(x => x.Tipo.ToString().ToLower() == busca.ToLower()).ToList();

            if (filtradas.Count == 0) {
                Console.WriteLine($"\n--> No se encontraron tareas de tipo '{busca}'.");
            } else {
                Console.WriteLine($"\n--- Resultados para '{busca}' ---");
                foreach (var t in filtradas) Console.WriteLine(t);
            }
        }

        static void EliminarTarea()
        {
            Console.Write("Introduce el ID de la tarea a borrar: ");
            if (int.TryParse(Console.ReadLine(), out int id)) {
                int eliminados = listaTareas.RemoveAll(x => x.Id == id);
                if (eliminados > 0) {
                    Console.WriteLine($"\n[OK] Tarea con ID {id} eliminada.");
                } else {
                    Console.WriteLine($"\n[!] No se encontró ninguna tarea con el ID {id}.");
                }
            }
        }

        static void ExportarTareas()
        {
            try {
                using (StreamWriter sw = new StreamWriter(rutaArchivo)) {
                    foreach (var t in listaTareas) {
                        sw.WriteLine($"{t.Id};{t.Nombre};{t.Descripcion};{t.Tipo};{t.Prioridad}");
                    }
                }
                Console.WriteLine("\n[OK] Datos exportados a 'tareas.txt'.");
            } catch (Exception ex) {
                Console.WriteLine("\n[ERROR] No se pudo exportar: " + ex.Message);
            }
        }

        static void ImportarTareas()
        {
            if (File.Exists(rutaArchivo)) {
                try {
                    listaTareas.Clear();
                    string[] lineas = File.ReadAllLines(rutaArchivo);
                    foreach (var l in lineas) {
                        string[] datos = l.Split(';');
                        // Cargamos: 0:ID, 1:Nombre, 2:Desc, 3:Tipo, 4:Prioridad
                        listaTareas.Add(new Tarea(
                            int.Parse(datos[0]), 
                            datos[1], 
                            datos[2], 
                            (TipoTarea)Enum.Parse(typeof(TipoTarea), datos[3]), 
                            bool.Parse(datos[4])
                        ));
                    }
                    Console.WriteLine("\n[OK] Tareas cargadas desde el archivo.");
                } catch {
                    Console.WriteLine("\n[ERROR] El archivo 'tareas.txt' tiene un formato incorrecto.");
                }
            } else {
                Console.WriteLine("\n[!] No existe el archivo 'tareas.txt'.");
            }
        }
    }
}
