using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public enum RolUsuario
    {
        Alumno,
        Profesor
    }
    public class Usuario
    {
        public int IdUsuario { get; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public string? grupo { get; set; }
        public string? departamento { get; set; }

        public RolUsuario Rol { get; set; }

        public Usuario(int idUsuario, string nombre, string apellido, RolUsuario rol, string? Grupo, string? Departamento)
        {
            IdUsuario = idUsuario;
            Nombre = nombre;
            Apellido = apellido;
            Rol = rol;
            Grupo = grupo;
            Departamento = departamento;
        }
    }
}
