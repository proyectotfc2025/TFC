using TFC.Application.Abstractions.Messaging;

namespace TFC.Application.Alquileres.ReservarAlquiler;

public record ReservarAlquilerCommand(
    Guid VehiculoId,
    Guid UserId,
    DateOnly FechaInicio,
    DateOnly FechaFin

) : ICommand<Guid>;