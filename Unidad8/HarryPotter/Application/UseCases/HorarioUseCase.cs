using Application.Interfaces;

namespace Application.UseCases
{
    /// <summary>
    /// Caso de uso encargado de comprobar si la Academia Hogwarts está abierta.
    /// </summary>
    public class HorarioUseCase : IHorarioUseCase
    {
        public bool EstaEnHorarioPermitido()
        {
            // REGLA DE NEGOCIO: La Academia Hogwarts solamente permite consultar cursos entre las 08:00 y las 22:00.
            // Para probar el mensaje de academia cerrada fuera de horario, puedes cambiar temporalmente horaActual (p. ej. int horaActual = 23;).
            int horaActual = DateTime.Now.Hour;
            return horaActual >= 8 && horaActual < 22;
        }
    }
}
