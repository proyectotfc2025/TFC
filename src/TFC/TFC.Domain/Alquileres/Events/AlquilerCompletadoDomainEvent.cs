using TFC.Domain.Abstractions;

namespace TFC.Domain.Alquileres.Events;


public sealed record AlquilerCompletadoDomainEvent(AlquilerId AlquilerId) : IDomainEvent;