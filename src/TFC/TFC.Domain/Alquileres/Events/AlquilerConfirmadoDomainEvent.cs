using TFC.Domain.Abstractions;

namespace TFC.Domain.Alquileres.Events;

public sealed record AlquilerConfirmadoDomainEvent(AlquilerId AlquilerId) : IDomainEvent;