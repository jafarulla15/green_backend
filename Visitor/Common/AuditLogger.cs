using Common.EntityModels;
using Common.Models;
using Common.Repository;
using CommonBLL;
using Visitor.Models;
using Visitor.Repository;

namespace Visitor.Common
{
    public class AuditLogger
    {
        public async static void Log(AuditLog auditLog, HttpRequest httpRequest, UserAuthorization token)
        {
            VisitorDbContext visitorDbContext = new VisitorDbContext();
            IRepository<AuditLog> repository = new Repository<AuditLog>(visitorDbContext);
            long id = await IdGenerator.GenerateChildClassIdAsync<AuditLog>(await repository.GetAsync());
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
