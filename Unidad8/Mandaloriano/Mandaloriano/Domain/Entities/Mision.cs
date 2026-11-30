namespace Domain.Entities;

public sealed class Mision
{
    public int Id { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public int Recompensa { get; init; }
}
