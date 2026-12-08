namespace Application.Interfaces
{
    // Contrato para comprobar si la Academia Hogwarts está dentro del horario permitido
    public interface IHorarioUseCase
    {
        bool EstaEnHorarioPermitido();
    }
}
