namespace Domain.Entities
{
    public class Candidato
    {
        public int IdCandidato { get; }
        public string nombreCandidato { get; set; }
        public string apellidosCandidato { get; set; }
        public string direccion { get; set; }
        public string planeta { get; set; }
        public string frecuencia { get; set; }
        public DateTime fechaNac { get; set; }
        public int precio { get; set; }

        public Candidato(
            int idCandidato,
            string nombreCandidato,
            string apellidosCandidato,
            string direccion,
            string planeta,
            string frecuencia,
            DateTime fechaNac,
            int precio)
        {
            IdCandidato = idCandidato;
            this.nombreCandidato = nombreCandidato;
            this.apellidosCandidato = apellidosCandidato;
            this.direccion = direccion;
            this.planeta = planeta;
            this.frecuencia = frecuencia;
            this.fechaNac = fechaNac;
            this.precio = precio;
        }
    }
}
