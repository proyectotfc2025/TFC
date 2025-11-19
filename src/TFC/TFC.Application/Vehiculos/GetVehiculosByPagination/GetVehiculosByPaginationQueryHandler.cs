using System.Text.RegularExpressions;
using TFC.Application.Abstractions.Messaging;
using TFC.Domain.Abstractions;
using TFC.Domain.Vehiculos;
using TFC.Domain.Vehiculos.Specifications;

namespace TFC.Application.Vehiculos.GetVehiculosByPagination;



internal sealed class GetVehiculosByPaginationQueryHandler
: IQueryHandler<GetVehiculosByPaginationQuery, PaginationResult<Vehiculo, VehiculoId>>
{

    private readonly IVehiculoRepository _vehiculoRepository;

    public GetVehiculosByPaginationQueryHandler(IVehiculoRepository vehiculoRepository)
    {
        _vehiculoRepository = vehiculoRepository;
    }

    public async Task<Result<PaginationResult<Vehiculo, VehiculoId>>> Handle(
        GetVehiculosByPaginationQuery request, 
        CancellationToken cancellationToken)
    {
       var spec = new VehiculoPaginationSpecification(
         request.Sort!,
         request.PageIndex,
         request.PageSize,
         request.Search!
       );

       var records = await _vehiculoRepository.GetAllWithSpec(spec);

       var specCount = new VehiculoPaginationCountingSpecification(request.Modelo!);

       var totalRecords = await _vehiculoRepository.CountAsync(specCount);

       var rounded = Math
       .Ceiling( Convert.ToDecimal(totalRecords) / Convert.ToDecimal(request.PageSize));

       var totalPages = Convert.ToInt32(rounded);

       var recordsByPage = records.Count();

       return new PaginationResult<Vehiculo, VehiculoId>
       {
        Count = totalRecords,
        Data = records.ToList(),
        PageCount = totalPages,
        PageIndex = request.PageIndex,
        PageSize = request.PageSize,
        ResultByPage = recordsByPage
       };
    }
}