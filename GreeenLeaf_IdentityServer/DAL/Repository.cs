using Common.Models;
using GreeenLeaf_IdentityServer.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GreeenLeaf_IdentityServer.Repository
{
    public class Repository<EntityName> : IRepository<EntityName> where EntityName : PrimaryKeyModel
    {
        private readonly UserDbContext dbContext;
        public Repository(UserDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<EntityName> FilterOneAsync(Expression<Func<EntityName, bool>> expression)
        {
            return await dbContext.Set<EntityName>().Where(expression).FirstOrDefaultAsync();
        }
        public async Task<EntityName> GetAsync(Object id)
        {
            return await dbContext.Set<EntityName>().FindAsync(id);
        }
    }
}
