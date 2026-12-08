namespace Application.DTOs
{
    // DTO de salida para la vista Confirmacion
    public class ConfirmacionReservaDTO
    {
        public string NombreSocio { get; }
        public string NombreDeporte { get; }
        public string NombrePista { get; }
        public string DescripcionPista { get; }
        public int Horas { get; }
        public double PrecioTotal { get; }

        public ConfirmacionReservaDTO(
            string nombreSocio,
            string nombreDeporte,
            string nombrePista,
            string descripcionPista,
            int horas,
            double precioTotal)
        {
            NombreSocio = nombreSocio;
            NombreDeporte = nombreDeporte;
            NombrePista = nombrePista;
            DescripcionPista = descripcionPista;
            Horas = horas;
            PrecioTotal = precioTotal;
        }
    }
}