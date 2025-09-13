using System.Linq.Expressions;

namespace GreeenLeaf_IdentityServer.Repository
{
    public interface IRepository<EntityType> where EntityType : class
    {
        Task<EntityType> GetAsync(Object id);
        Task<EntityType> FilterOneAsync(Expression<Func<EntityType, bool>> filterExpression);
    }
}
