using Common.EntityModels;
using Common.Models;
using Common.Repository;
using ServiceHelper.Models;
using ServiceHelper.Repository;

namespace ServiceHelper.Common
{
    public class AuditLogger
    {
        public async static void Log(AuditLog auditLog, HttpRequest httpRequest, UserAuthorization token)
        {
            ServiceHelperDbContext userDbContext = new ServiceHelperDbContext();
            IRepository<AuditLog> repository = new Repository<AuditLog>(userDbContext);
            long id = await ServiceHelperIdGenerator.GenerateChildClassIdAsync<AuditLog>(await repository.GetAsync());
            auditLog.Id = id + 1;
            auditLog.CampusId = token.CampusID;
            auditLog.UserId = token.UserID;
            auditLog.InstituteId = token.InstituteID;
            auditLog.ActionTime = DateTime.UtcNow;
            //implement later
            auditLog.Location = null;
            //auditLog.MacIp = httpRequest.HttpContext.Connection.RemoteIpAddress.ToString();
            await repository.AddAsync(auditLog);
        }
    }
}
