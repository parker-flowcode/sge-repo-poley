namespace Application.DTOs
{
    /// <summary>
    /// DTO específico para la primera vista (Listado de cursos).
    /// </summary>
    public class CursoListadoDTO
    {
        public string TituloAcademia { get; set; } = "Academia de Magia Hogwarts";
        public List<CursoOpcionDTO> Cursos { get; set; } = new List<CursoOpcionDTO>();
        public int IdCursoSeleccionado { get; set; }
    }
}
