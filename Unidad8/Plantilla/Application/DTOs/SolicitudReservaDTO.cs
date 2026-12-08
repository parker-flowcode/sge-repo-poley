namespace Application.DTOs
{
    // IMPORTANTE: Para que funcione el Model Binding de ASP.NET MVC,
    // las propiedades DEBEN tener { get; set; } y un constructor vacío (por defecto)
    public class SolicitudReservaDTO
    {
        public int IdPista { get; set; }
        public string NombreSocio { get; set; } = string.Empty;
        public int Horas { get; set; }
    }
}