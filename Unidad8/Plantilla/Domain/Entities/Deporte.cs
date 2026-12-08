using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Deporte
    {
        // Propiedades de solo lectura (get) porque los datos vienen del DataSource y no se editan
        public int IdDeporte { get; }
        public string Nombre { get; }

        public Deporte(int idDeporte, string nombre)
        {
            IdDeporte = idDeporte;
            Nombre = nombre;
        }
    }
}