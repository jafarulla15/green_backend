//using Common.EntityModels;
//using Common.Models;
//using System.Runtime.InteropServices;

//namespace CommonBLL
//{
//    public class ExceptionLogger
//    {
//        public static async Task<ResponseMessage> LogExceptionAsync(Exception execption, UserAuthorization token,
//            ResponseMessage response, [Optional] AuditLog auditLog)
//        {
//            if (auditLog != null)
//                auditLog.Result = "Exception";
//            try
//            {
//                //SQL server connection instance
//                GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//                IRepository<Exceptions> repository = new Repository<Exceptions>(greenLeafServiceHelperDbContext);
//                Exceptions exceptions = new Exceptions
//                {
//                    Id = IdGenerator.GenerateChildClassIdAsync<Exceptions>(await repository.GetAsync()) + Convert.ToInt64(1),
//                    InnerMessage = execption.InnerException != null ? execption.InnerException.Message : null,
//                    Message = execption.Message,
//                    BllName = execption.Source,
//                    CampusId = token.CampusID,
//                    InstituteId = token.InstituteID,
//                    StackTrace = execption.StackTrace,
//                    ExceptionTime = DateTime.UtcNow
//                };
//                await repository.AddAsync(exceptions);
//                response.Message = "Something went wrong! Please contact with administrator";
//                response.StatusCode = (byte)StatusCode.Exception;
//            }
//            catch (Exception e)
//            {
//                Messenger.SendTextEmail(token.CampusID, e.Message + " Trace=> " + e.StackTrace);
//                response.Message = "It's form exception. Please contact with administrator.";
//                response.StatusCode = (byte)StatusCode.Exception;
//            }
//            return response;
//        }
//    }
//}
