using TFC.Application.Abstractions.Messaging;
using TFC.Domain.Abstractions;
using TFC.Domain.Shared;
using TFC.Domain.Vehiculos;

namespace TFC.Application.Vehiculos.GetVehiculosByPagination;



public sealed record GetVehiculosByPaginationQuery 
: SpecificationEntry, IQuery<PaginationResult<Vehiculo, VehiculoId>>
{
    public string? Modelo {get; init;}
    
}
