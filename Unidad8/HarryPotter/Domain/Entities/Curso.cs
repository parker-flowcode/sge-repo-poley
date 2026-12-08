namespace Domain.Entities
{
    /// <summary>
    /// Entidad que representa un curso disponible en la Academia de Magia Hogwarts.
    /// </summary>
    public class Curso
    {
        // Propiedades de solo lectura (get) porque los cursos vienen del DataSource y no se modifican
        public int IdCurso { get; }
        public string Nombre { get; }
        public string Descripcion { get; }
        public int Duracion { get; } // Duración en horas
        public int NivelMinimo { get; } // Nivel mágico mínimo requerido
        public int Precio { get; } // Precio en galeones

        public Curso(int idCurso, string nombre, string descripcion, int duracion, int nivelMinimo, int precio)
        {
            IdCurso = idCurso;
            Nombre = nombre;
            Descripcion = descripcion;
            Duracion = duracion;
            NivelMinimo = nivelMinimo;
            Precio = precio;
        }
    }
}
