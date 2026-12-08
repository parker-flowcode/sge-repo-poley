namespace Application.DTOs
{
    /// <summary>
    /// DTO específico para la segunda vista (Detalles del curso).
    /// Contiene los datos ya formateados y los mensajes listos para renderizar sin lógica de negocio en la vista.
    /// </summary>
    public class CursoDetalleDTO
    {
        public bool AcademiaCerrada { get; set; }
        public bool CursoEncontrado { get; set; }
        public string MensajeHorario { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Duracion { get; set; } = string.Empty;
        public int NivelMinimo { get; set; }
        public string Precio { get; set; } = string.Empty;

        public bool TieneSuficienteDinero { get; set; }
        public string MensajeDinero { get; set; } = string.Empty;

        public bool CumpleNivel { get; set; }
        public string MensajeNivel { get; set; } = string.Empty;

        public bool PuedeRealizarCurso { get; set; }
        public string MensajeFinal { get; set; } = string.Empty;
    }
}
