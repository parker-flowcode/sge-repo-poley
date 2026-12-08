using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Pista
    {
        public int IdPista { get; }
        public string Nombre { get; }
        public string Descripcion { get; }
        public double PrecioHora { get; }
        public int IdDeporte { get; } // Clave foránea para relacionarla con Deporte

        public Pista(int idPista, string nombre, string descripcion, double precioHora, int idDeporte)
        {
            IdPista = idPista;
            Nombre = nombre;
            Descripcion = descripcion;
            PrecioHora = precioHora;
            IdDeporte = idDeporte;
        }
    }
}