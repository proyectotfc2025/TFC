using TFC.Application.Abstractions.Messaging;

namespace TFC.Application.Alquileres.GetAlquiler;


public sealed record GetAlquilerQuery(Guid AlquilerId) : IQuery<AlquilerResponse>;
