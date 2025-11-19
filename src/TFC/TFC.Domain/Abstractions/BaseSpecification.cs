using System.Linq.Expressions;

namespace TFC.Domain.Abstractions;


public abstract class BaseSpecification<TEntity, TEntityId>
: ISpecification<TEntity, TEntityId>
where TEntity : Entity<TEntityId>
where TEntityId : class
{
    
    
    protected BaseSpecification()
    {}

    public BaseSpecification(Expression<Func<TEntity, bool>>? criteria)
    {
        Criterria = criteria;
    }
    
    public Expression<Func<TEntity, bool>>? Criterria {get;}

    public List<Expression<Func<TEntity, object>>> Includes {get;} 
    = new List<Expression<Func<TEntity, object>>>();

    public Expression<Func<TEntity, object>>? OrderBy {get; private set;}

    public Expression<Func<TEntity, object>>? OrderByDescending {get; private set;}

    public int Take {get; private set;}

    public int Skip {get; private set;}

    public bool IspagingEnable {get; private set;}


    protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression)
    {
        OrderBy = orderByExpression;
    }

    protected void AddOrderByDescending(
        Expression<Func<TEntity, object>> orderByDecendingExpression)
    {
        OrderByDescending = orderByDecendingExpression;
    }

    protected void ApplyPaging(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IspagingEnable = true;
    }

    protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
    {

        Includes.Add(includeExpression);
    }


}