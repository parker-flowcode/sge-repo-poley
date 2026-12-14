namespace Application.DTOs
{
    public class MisionConCandidatoDTO
    {
        public int idMisionSeleccionada { get; set; }
        public int IdCandidato { get; set; }
        public string nombreCandidato { get; set; } = string.Empty;
        public string apellidosCandidato { get; set; } = string.Empty;
        public int edad { get; set; }
    }
}
