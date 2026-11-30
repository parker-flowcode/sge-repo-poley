namespace Application.DTOs;

public sealed record MisionDto(
    int Id,
    string Titulo,
    string Descripcion,
    int Recompensa);
