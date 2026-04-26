using System;

namespace GestionTareas
{
    public enum TipoTarea { Persona, Trabajo, Ocio }

    public class Tarea
    {
        private static int contadorId = 1;
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public TipoTarea Tipo { get; set; }
        public bool Prioridad { get; set; }

        public Tarea(string nombre, string descripcion, TipoTarea tipo, bool prioridad)
        {
            Id = contadorId++;
            Nombre = nombre;
            Descripcion = descripcion;
            Tipo = tipo;
            Prioridad = prioridad;
        }

        public Tarea(int id, string nombre, string descripcion, TipoTarea tipo, bool prioridad)
        {
            Id = id;
            Nombre = nombre;
            Descripcion = descripcion;
            Tipo = tipo;
            Prioridad = prioridad;
            if (id >= contadorId) contadorId = id + 1;
        }

        public override string ToString()
        {
            return $"ID: {Id} | {Nombre} ({Tipo}) | Prioridad: {(Prioridad ? "Alta" : "Baja")}\n    Desc: {Descripcion}";
        }
    }
}

