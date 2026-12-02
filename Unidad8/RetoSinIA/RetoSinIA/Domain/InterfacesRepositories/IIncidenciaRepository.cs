using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.InterfacesRepositories
{
    public interface IIncidenciaRepository
    {
        public List<Incidencia> GetAllIncidencias();
    }
}
