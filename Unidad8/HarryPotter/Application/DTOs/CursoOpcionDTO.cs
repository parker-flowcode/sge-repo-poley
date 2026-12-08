namespace Application.DTOs
{
    /// <summary>
    /// DTO ligero para representar cada opción del desplegable de cursos en la vista Index.
    /// Evita exponer directamente la entidad Curso de Domain a la vista.
    /// </summary>
    public class CursoOpcionDTO
    {
        public int IdCurso { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }
}
