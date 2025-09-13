//using GreenLeafServiceHelper.EntityModels;
//using GreenLeafServiceHelper.Models;
//using GreenLeafServiceHelper.Repository;
//using Microsoft.Data.SqlClient;
//using Microsoft.Extensions.Options;
//using Newtonsoft.Json;

//namespace CommonBLL
//{
//    public class CommonOperationBLL
//    {
//        private readonly GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext;
//        private readonly IRepository<Institute> instituteRepository;
//        private readonly IRepository<Campus> campusesRepository;
//        private readonly IRepository<AcademicYear> academicYearRepository;
//        private readonly ConnectionStrings options;
//        AuditLog auditLog = new AuditLog();
//        public CommonOperationBLL(GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext, IOptions<ConnectionStrings> options, IRepository<Institute> instituteRepository,
//            IRepository<Campus> campusesRepository, IRepository<AcademicYear> academicYearRepository)
//        {
//            this.greenLeafServiceHelperDbContext = greenLeafServiceHelperDbContext;
//            this.instituteRepository = instituteRepository;
//            this.campusesRepository = campusesRepository;
//            this.academicYearRepository = academicYearRepository;
//            this.options = options.Value;
//        }
//        public async Task<ResponseMessage> ChangeStatus(RequestMessage request, ResponseMessage response, UserAuthorization token)
//        {
//            try
//            {
//                var dataSetting = new { ClassName = "", id = 0, status = 0, operationName = "" };
//                dynamic dynamic = JsonConvert.DeserializeObject(request.Content, dataSetting.GetType());
//                Type type = Type.GetType($"Common.EntityModels.{dynamic.ClassName}, Common");
//                if (type != null && dynamic.id > 0)
//                {
//                    dynamic classObject = Activator.CreateInstance(type);
//                    var dataSetting2 = new { ClassName = "", classObject.Id, classObject.Status };
//                    dynamic dynamic2 = JsonConvert.DeserializeObject(request.Content, dataSetting2.GetType());
//                    Type genericClass = typeof(Repository<>);
//                    Type constructedClass = genericClass.MakeGenericType(type);
//                    dynamic created = Activator.CreateInstance(constructedClass, greenLeafServiceHelperDbContext);
//                    var data = await created.GetAsync(dynamic2.Id);
//                    if (data != null)
//                    {
//                        data.Status = Convert.ToByte(dynamic2.Status);
//                        await created.UpdateAsync(data);
//                        response.Message = "Data " + dynamic.operationName + " successfull";
//                    }
//                    else
//                    {
//                        response.Message = "Not found any data";
//                        response.StatusCode = (byte)StatusCode.Failed;
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        public void BackupDatabase()
//        {
//            var connectionString = options.GreenLeafServiceHelperDbContext;
//            var backupFolder = "Dropbox";

//            var sqlConStrBuilder = new SqlConnectionStringBuilder(connectionString);
//            var backupFileName = String.Format("{0}{1}-{2}.bak",
//                backupFolder, sqlConStrBuilder.InitialCatalog,
//                DateTime.Now.ToString("yyyy-MM-dd"));

//            using (var connection = new SqlConnection(sqlConStrBuilder.ConnectionString))
//            {
//                var query = String.Format("BACKUP DATABASE {0} TO DISK='{1}'",
//                    sqlConStrBuilder.InitialCatalog, backupFileName);

//                using (var command = new SqlCommand(query, connection))
//                {
//                    connection.Open();
//                    command.ExecuteNonQuery();
//                }
//            }
//        }
//        //public void BackupAnyDB()
//        //{
//        //    try
//        //    {
//        //        Backup backup = new Backup();
//        //        backup.Action = BackupActionType.Database;
//        //        backup.BackupSetDescription = "BackupDataBase description";
//        //        backup.BackupSetName = "Backup";
//        //        backup.Database = "MERP";
//        //        //BackupDeviceItem deviceItem = new BackupDeviceItem("Dropbox", DeviceType.File);
//        //        //backup.Devices.Add(deviceItem);

//        //        ServerConnection connection = new ServerConnection(@"192.168.1.30,7285");
//        //        connection.LoginSecure = false;
//        //        connection.Login = "sa";
//        //        connection.Password = "abc123!@#";
//        //        Server sqlServer = new Server(connection);
//        //        backup.Initialize = true;
//        //        backup.Checksum = true;
//        //        backup.ContinueAfterError = true;
//        //        backup.ExpirationDate = DateTime.Now.AddDays(3);
//        //        backup.LogTruncation = BackupTruncateLogType.Truncate;
//        //        backup.SqlBackup(sqlServer);
//        //    }
//        //    catch (Exception ex)
//        //    {

//        //    }
//        //}
//    }
//}
