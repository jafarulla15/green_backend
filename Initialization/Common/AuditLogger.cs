using Common.EntityModels;
using Common.Models;
using Common.Repository;
using CommonBLL;
using Initialization.Models;
using Initialization.Repository;

namespace Initialization.Common
{
    public class AuditLogger
    {
        public async static void Log(AuditLog auditLog, HttpRequest httpRequest, UserAuthorization token)
        {
            InitializationDbContext dbContext = new InitializationDbContext();
            IRepository<AuditLog> repository = new Repository<AuditLog>(dbContext);
            long id = await IdGenerator.GenerateChildClassIdAsync<AuditLog>(await repository.GetAsync());
            auditLog.Id = id + 1;
            auditLog.CampusId = token.CampusID;
            auditLog.UserId = token.UserID;
            auditLog.InstituteId = token.InstituteID;
            auditLog.ActionTime = DateTime.UtcNow;
            //implement later
            auditLog.Location = null;
            auditLog.MacIp = httpRequest.HttpContext.Connection.RemoteIpAddress.ToString();
            await repository.AddAsync(auditLog);
        }
    }
}
