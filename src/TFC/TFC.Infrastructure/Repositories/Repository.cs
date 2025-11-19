using System.Linq.Expressions;
using TFC.Domain.Abstractions;
using TFC.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace TFC.Infrastructure.Repositories;


internal abstract class Repository<TEntity, TEntityId>
where TEntity : Entity<TEntityId>
where TEntityId: class
{
    protected readonly ApplicationDbContext DbContext;

    protected Repository(ApplicationDbContext dbContext)
    {
        DbContext = dbContext;
    }

    public async Task<TEntity?> GetByIdAsync(
        TEntityId id,
        CancellationToken cancellationToken = default
    )
    {
        return await DbContext.Set<TEntity>()
        .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public void Add(TEntity entity)
    {
        DbContext.Add(entity);
    }


    public IQueryable<TEntity> ApplySpecification(
        ISpecification<TEntity, TEntityId> spec
    )
    {
        return SpecificationEvaluator<TEntity, TEntityId>
              .GetQuery(DbContext.Set<TEntity>().AsQueryable(), spec);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllWithSpec(
        ISpecification<TEntity, TEntityId> spec
    )
    {
        return await ApplySpecification(spec).ToListAsync();
    }

    public async Task<int> CountAsync(
        ISpecification<TEntity, TEntityId> spec
    )
    {
        return await ApplySpecification(spec).CountAsync();
    }

    //GetPaginationAsync
    //PagedResults -> esto es lo que devuelve al cliente un objeto
    // --> Expresions --> 

    public async Task<PagedResults<TEntity, TEntityId>> GetPaginationAsync
    (
        Expression<Func<TEntity, bool>>? predicate,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes,
        int page,
        int pageSize,
        string orderBy,
        bool ascending,
        bool disabledTracking = true
    )
    {
        IQueryable<TEntity> queryble = DbContext.Set<TEntity>();

        if(disabledTracking) queryble = queryble.AsNoTracking();

        if(predicate is not null)
        {
            queryble = queryble.Where(predicate);

        }

        if(includes is not null)
        {
            queryble = includes(queryble);
        }

        
    }

}
