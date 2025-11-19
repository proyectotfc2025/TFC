using TFC.Domain.Abstractions;

namespace TFC.Domain.Alquileres.Events;


public sealed record AlquilerReservadoDomainEvent(AlquilerId AlquilerId) : IDomainEvent;