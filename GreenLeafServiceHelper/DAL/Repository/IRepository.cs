using System.Linq.Expressions;

namespace GreenLeafServiceHelper.Repository
{
    public interface IRepository<EntityType> where EntityType : class
    {
        Task<List<EntityType>> GetAsync();
        Task<EntityType> GetAsync(Object id);
        EntityType Get(Object id);
        Task<EntityType> AddAsync(EntityType model);
        Task<List<EntityType>> AddRangeAsync(List<EntityType> model);
        Task<EntityType> UpdateAsync(EntityType model);
        Task<List<EntityType>> UpdateRangeAsync(List<EntityType> model);
        Task<EntityType> DeleteAsync(Object id);
        Task<List<EntityType>> FilterListAsync(Expression<Func<EntityType, bool>> expression);
        Task<EntityType> FilterOneAsync(Expression<Func<EntityType, bool>> filterExpression);
        Task<List<EntityType>> DeleteRangeAsync(List<EntityType> models);
        Task<EntityType> DeleteAsync(EntityType model);
        Task<EntityType> GetReferenceData(string referenceColumnName, long id, Type type);
    }
}
