//using GreenLeafServiceHelper.EntityModels;
//using GreenLeafServiceHelper.Models;
//using GreenLeafServiceHelper.Repository;

//namespace CommonBLL
//{
//    public class AuditLogger
//    {
//        public async static void Log(AuditLog auditLog, HttpRequest httpRequest, UserAuthorization token)
//        {
//            GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//            IRepository<AuditLog> repository = new Repository<AuditLog>(greenLeafServiceHelperDbContext);
//            long id = IdGenerator.GenerateChildClassIdAsync<AuditLog>(await repository.GetAsync());
//            auditLog.Id = id + 1;
//            auditLog.CampusId = token.CampusID;
//            auditLog.UserId = token.UserID;
//            auditLog.InstituteId = token.InstituteID;
//            auditLog.ActionTime = DateTime.UtcNow;
//            //implement later
//            auditLog.Location = null;
//            auditLog.MacIp = httpRequest.HttpContext.Connection.RemoteIpAddress.ToString();
//            await repository.AddAsync(auditLog);
//        }
//    }
//}
