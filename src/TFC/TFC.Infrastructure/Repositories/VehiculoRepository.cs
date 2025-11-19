using TFC.Domain.Vehiculos;

namespace TFC.Infrastructure.Repositories;


internal sealed class VehiculoRepository : Repository<Vehiculo, VehiculoId>, IVehiculoRepository
{
    public VehiculoRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
