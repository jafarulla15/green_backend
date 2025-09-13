using Common.Models;
using Common.Repository;
using DeviceIntegration.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DeviceIntegration.Repository
{
    #region
    #region
    public class Repository<EntityName> : IRepository<EntityName> where EntityName : PrimaryKeyModel
    {
        private readonly DeviceIntegrationDbContext dbContext;
        public Repository(DeviceIntegrationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<EntityName> AddAsync(EntityName model)
        {
            await dbContext.Set<EntityName>().AddAsync(model);
            await dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<List<EntityName>> AddRangeAsync(List<EntityName> model)
        {
            await dbContext.AddRangeAsync(model);
            await dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<EntityName> DeleteAsync(Object id)
        {
            EntityName entity = await dbContext.Set<EntityName>().FindAsync(id);
            dbContext.Set<EntityName>().Remove(entity);
            await dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<EntityName> DeleteAsync(EntityName model)
        {
            dbContext.Set<EntityName>().Remove(model);
            await dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<List<EntityName>> DeleteRangeAsync(List<EntityName> models)
        {
            dbContext.Set<EntityName>().RemoveRange(models);
            await dbContext.SaveChangesAsync();
            return models;
        }

        public async Task<List<EntityName>> FilterListAsync(Expression<Func<EntityName, bool>> expression)
        {
            return await dbContext.Set<EntityName>().Where(expression).ToListAsync();
        }

        public async Task<EntityName> FilterOneAsync(Expression<Func<EntityName, bool>> expression)
        {
            return await dbContext.Set<EntityName>().Where(expression).FirstOrDefaultAsync();
        }

        public EntityName Get(object id)
        {
            return dbContext.Set<EntityName>().Find(id);
        }

        public async Task<List<EntityName>> GetAsync()
        {
            return await dbContext.Set<EntityName>().AsNoTracking().ToListAsync();
        }

        public async Task<EntityName> GetAsync(Object id)
        {
            return await dbContext.Set<EntityName>().FindAsync(id);
        }

        public async Task<EntityName> GetReferenceData(string referenceColumnName, long id, Type type)
        {
            return await dbContext.Set<EntityName>().FirstOrDefaultAsync(x => type == typeof(string) ?
                (string)x[referenceColumnName] == id.ToString() : (long)x[referenceColumnName] == id);
        }
        public async Task<EntityName> UpdateAsync(EntityName model)
        {
            dbContext.Set<EntityName>().Update(model);
            await dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<List<EntityName>> UpdateRangeAsync(List<EntityName> model)
        {
            dbContext.Set<EntityName>().UpdateRange(model);
            await dbContext.SaveChangesAsync();
            return model;

        }
    }
    #endregion
    #endregion
}
