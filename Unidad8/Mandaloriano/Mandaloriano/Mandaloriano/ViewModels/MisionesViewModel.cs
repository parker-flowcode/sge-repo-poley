using Application.DTOs;

namespace Mandaloriano.ViewModels;

public sealed class MisionesViewModel
{
    public IReadOnlyList<MisionDto> ListaMisiones { get; set; } = [];
    public int? MisionSeleccionadaId { get; set; }
    public MisionDto? MisionSeleccionada { get; set; }
    public bool EsHorarioPermitido { get; set; }
    public string? MensajeRestriccion { get; set; }
}
