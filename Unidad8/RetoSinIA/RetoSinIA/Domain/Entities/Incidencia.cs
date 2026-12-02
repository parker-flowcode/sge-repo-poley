using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Incidencia
    {
        public int IdIncidencia { get; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }

        public int IdUsuario { get; set; }

        public Incidencia(int idIncidencia, string descripcion, DateTime fecha, int idUsuario)
        {
            IdIncidencia = idIncidencia;
            Descripcion = descripcion;
            IdUsuario = idUsuario;
            Fecha = fecha;
        }
    }
}
