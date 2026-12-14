namespace Application.DTOs
{
    public class CandidatosDetallesDTO
    {
        public int IdCandidato { get; set; }
        public string nombreCandidato { get; set; } = string.Empty;
        public string apellidosCandidato { get; set; } = string.Empty;
        public string direccion { get; set; } = string.Empty;
        public string planeta { get; set; } = string.Empty;
        public string frecuencia { get; set; } = string.Empty;
        public DateTime fechaNac { get; set; }
        public int precio { get; set; }
    }
}
