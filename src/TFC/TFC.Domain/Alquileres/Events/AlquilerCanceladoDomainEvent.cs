using TFC.Domain.Abstractions;

namespace TFC.Domain.Alquileres.Events;

public sealed record AlquilerCanceladoDomainEvent(AlquilerId AlquilerId) : IDomainEvent;