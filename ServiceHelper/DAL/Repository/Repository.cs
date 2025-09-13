using Common.Models;
using Common.Repository;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using ServiceHelper.Models;
using System.Linq.Expressions;

namespace ServiceHelper.Repository
{
    #region
    #region
    public class Repository<EntityName> : IRepository<EntityName> where EntityName : PrimaryKeyModel
    {
        private readonly ServiceHelperDbContext dbContext;
        public Repository(ServiceHelperDbContext dbContext)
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
        public async Task<bool> GetReferenceDataFromJson(string referenceColumnName, long id, string fieldName, bool isArray)
        {
            if (isArray)
            {
                return dbContext.Set<EntityName>().SelectMany(x => JArray.Parse((string)x[referenceColumnName])
                    .Children()["ClassSubjectId"]).Where(y => (long)y == id).ToList().Count() > 0;
            }
            else
            {
                return await dbContext.Set<EntityName>().FirstOrDefaultAsync(x =>
                    (long)JObject.Parse((string)x[referenceColumnName])[fieldName] == id) != null;
            }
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
    #region 
    //#region
    //public class Repository<TDocument> : IRepository<TDocument>
    //where TDocument : PrimaryKeyModel
    //{
    //    private readonly IMongoCollection<TDocument> _collection;

    //    public Repository(IMongoDbSettings settings)
    //    {
    //        var database = new MongoClient(settings.ConnectionString).GetDatabase(settings.DatabaseName);
    //        _collection = database.GetCollection<TDocument>(typeof(TDocument).Name);
    //    }

    //    public async Task<List<TDocument>> GetAsync()
    //    {
    //        return await _collection.Find(x => true).ToListAsync();
    //    }

    //    public async Task<TDocument> GetAsync(object id)
    //    {
    //        return await _collection.Find(x => x.Id == (long)id).FirstOrDefaultAsync();
    //    }
    //    public TDocument Get(object id)
    //    {
    //        return _collection.Find(x => x.Id == (long)id).FirstOrDefault();
    //    }
    //    public async Task<TDocument> AddAsync(TDocument model)
    //    {
    //        await _collection.InsertOneAsync(model);
    //        return model;
    //    }

    //    public async Task<List<TDocument>> AddRangeAsync(List<TDocument> model)
    //    {
    //        await _collection.InsertManyAsync(model);
    //        return model;
    //    }

    //    public async Task<TDocument> UpdateAsync(TDocument model)
    //    {
    //        var filter = Builders<TDocument>.Filter.Eq(doc => doc.Id, model.Id);
    //        await _collection.FindOneAndReplaceAsync(filter, model);
    //        return model;
    //    }

    //    public async Task<List<TDocument>> UpdateRangeAsync(List<TDocument> model)
    //    {
    //        foreach (var item in model)
    //        {
    //            var filter = Builders<TDocument>.Filter.Eq(doc => doc.Id, item.Id);
    //            await _collection.FindOneAndReplaceAsync(filter, item);
    //        }
    //        return model;
    //    }

    //    public async Task<TDocument> DeleteAsync(object id)
    //    {
    //        var data = _collection.Find(x => x.Id == (long)id).FirstOrDefault();
    //        var filter = Builders<TDocument>.Filter.Eq(doc => doc.Id, id);
    //        await _collection.DeleteOneAsync(filter);
    //        return data;
    //    }

    //    public async Task<List<TDocument>> DeleteRangeAsync(List<TDocument> models)
    //    {
    //        List<TDocument> documents = new List<TDocument>();
    //        foreach (var item in models)
    //        {
    //            documents.Add(item);
    //            var filter = Builders<TDocument>.Filter.Eq(doc => doc.Id, item.Id);
    //            await _collection.DeleteOneAsync(filter);
    //        }
    //        return documents;
    //    }

    //    public async Task<TDocument> DeleteAsync(TDocument model)
    //    {
    //        var filter = Builders<TDocument>.Filter.Eq(doc => doc.Id, model.Id);
    //        await _collection.DeleteOneAsync(filter);
    //        return model;
    //    }
    //    public async Task<List<TDocument>> FilterListAsync(
    //        Expression<Func<TDocument, bool>> filterExpression)
    //    {
    //        return await _collection.Find(filterExpression).ToListAsync();
    //    }
    //    public async Task<TDocument> FilterOneAsync(Expression<Func<TDocument, bool>> filterExpression)
    //    {
    //        return await _collection.Find(filterExpression).FirstOrDefaultAsync();
    //    }

    //    public async Task<TDocument> GetReferenceData(string referenceColumnName, long id, Type type)
    //    {
    //        return await _collection.Find(x => type == typeof(string) ?
    //            (string)x[referenceColumnName] == id.ToString() : (long)x[referenceColumnName] == id).FirstOrDefaultAsync();
    //    }
    //}
    //#endregion
    #endregion
}
