namespace Application.DTOs
{
    public class ConfirmacionReservaDTO
    {
        public string NombreSocio { get; set; } = string.Empty;
        public string NombreDeporte { get; set; } = string.Empty;
        public string NombrePista { get; set; } = string.Empty;
        public string DescripcionPista { get; set; } = string.Empty;
        public int Horas { get; set; }
        public double PrecioTotal { get; set; }
    }
}