namespace Domain.Entities;

public sealed class Mision
{
    public int IdMision { get; }
    public string Titulo { get; }
    public string Descripcion { get; }
    public int Recompensa { get; }

    public Mision(int idMision, string titulo, string descripcion, int recompensa)
    {
        IdMision = idMision;
        Titulo = titulo;
        Descripcion = descripcion;
        Recompensa = recompensa;
    }
}
