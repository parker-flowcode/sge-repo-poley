namespace Domain.Entities
{
    public class Mision
    {
        public int IdMision { get; }
        public string nombreMision { get; set; }
        public int dificultad { get; set; }

        public Mision(int idMision, string nombreMision, int dificultad)
        {
            IdMision = idMision;
            this.nombreMision = nombreMision;
            this.dificultad = dificultad;
        }
    }
}
