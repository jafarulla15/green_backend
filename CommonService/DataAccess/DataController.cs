//using Common.Models;
//using Common.ViewModels;
//using Newtonsoft.Json;
//using System.Linq.Expressions;
//using System.Reflection;
//using System.Runtime.InteropServices;
//using System.Transactions;

//namespace CommonBLL
//{
//    public class DataController
//    {
//        public static bool IsReturnable(Object modelObject, UserAuthorization token)
//        {
//            bool isReturnable = false;
//            if (modelObject != null && token.UserRoles.Count > 0)
//            {
//                long? instituteId = 0;
//                long? campusId = 0;
//                var type = modelObject.GetType();
//                PropertyInfo instituteProperty = type.GetProperty("InstituteId");
//                PropertyInfo campusProperty = type.GetProperty("CampusId");
//                if (instituteProperty != null)
//                {
//                    instituteId = (long)instituteProperty.GetValue(modelObject);
//                }
//                if (campusProperty != null)
//                {
//                    campusId = (long)campusProperty.GetValue(modelObject);
//                }
//                if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
//                {
//                    isReturnable = true;
//                }
//                else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin && token.InstituteID == instituteId)
//                {
//                    isReturnable = true;
//                }
//                else if (token.InstituteID == instituteId && token.CampusID == campusId)
//                {
//                    isReturnable = true;
//                }
//            }
//            return isReturnable;
//        }
//        public static async Task<List<ObjectType>> GetDataList<ObjectType>(UserAuthorization token, [Optional] InstituteInfoViewModel model) where ObjectType : BaseModel
//        {
//            List<ObjectType> data = new List<ObjectType>();
//            try
//            {
//                if (token.UserRoles.Count > 0)
//                {
//                    Type genericClass = typeof(Repository<>);
//                    Type constructedClass = genericClass.MakeGenericType(typeof(ObjectType));
//                    //SQL server connection instance
//                    GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//                    //MongoDb connection instance
//                    //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//                    var created = (Repository<ObjectType>)Activator.CreateInstance(constructedClass, greenLeafServiceHelperDbContext);
//                    using (var transaction = new TransactionScope(TransactionScopeOption.Suppress, TransactionScopeAsyncFlowOption.Enabled))
//                    {
//                        if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
//                        {
//                            var sub = await created.GetAsync();
//                            data = sub.ToList();
//                        }
//                        else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
//                        {
//                            if (model != null)
//                            {
//                                data = await created.FilterListAsync(x =>
//                                                (x.InstituteId == token.InstituteID && x.CampusId == model.CampusId)
//                                                || (x.InstituteId == 0 && x.CampusId == 0) ||
//                                                (x.InstituteId == token.InstituteID && x.CampusId == 0));
//                            }
//                            else
//                            {
//                                data = await created.FilterListAsync(x =>
//                                                (x.InstituteId == token.InstituteID && x.CampusId == x.CampusId)
//                                                || (x.InstituteId == 0 && x.CampusId == 0) ||
//                                                (x.InstituteId == token.InstituteID && x.CampusId == 0));
//                            }
//                        }
//                        else
//                        {
//                            data = await created.FilterListAsync(x =>
//                                                (x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                                || (x.InstituteId == 0 && x.CampusId == 0) ||
//                                                (x.InstituteId == token.InstituteID && x.CampusId == 0));
//                        }
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //await ExceptionLogger.LogExceptionAsync(e, token, new ResponseMessage());
//            }
//            return data.OrderByDescending(x => x.ObjActionHistory.CreatedDate).ToList();
//        }
//        public static async Task<List<ObjectType>> GetActiveDataListAsync<ObjectType>(UserAuthorization token) where ObjectType : BaseModel
//        {
//            List<ObjectType> data = new List<ObjectType>();
//            try
//            {
//                if (token.UserRoles.Count > 0)
//                {
//                    Type genericClass = typeof(Repository<>);
//                    Type constructedClass = genericClass.MakeGenericType(typeof(ObjectType));
//                    //SQL server connection instance
//                    GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//                    //MongoDb connection instance
//                    //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//                    var created = (Repository<ObjectType>)Activator.CreateInstance(constructedClass, greenLeafServiceHelperDbContext);
//                    using (var transaction = new TransactionScope(TransactionScopeOption.Suppress, TransactionScopeAsyncFlowOption.Enabled))
//                    {
//                        if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
//                        {
//                            var sub = await created.GetAsync();
//                            data = sub.Where(x => (byte)x["Status"] == (byte)Status.Active).ToList();
//                        }
//                        else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
//                        {
//                            data = await created.FilterListAsync
//                                                (x => (x.InstituteId == token.InstituteID || x.InstituteId == 0)
//                                                && (byte)x["Status"] == (byte)Status.Active);
//                        }
//                        else
//                        {
//                            data = await created.FilterListAsync(x =>
//                                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                                || (x.InstituteId == 0 && x.CampusId == 0) ||
//                                                (x.InstituteId == token.InstituteID && x.CampusId == 0))
//                                                && (byte)x["Status"] == (byte)Status.Active);
//                        }
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //await ExceptionLogger.LogExceptionAsync(e, token, new ResponseMessage());
//            }
//            return data;
//        }
//        public static async Task<ObjectType> GetCampusDataIfHasElseInstituteData<ObjectType>(Expression<Func<ObjectType, bool>> expression,
//            UserAuthorization token) where ObjectType : BaseModel
//        {
//            ObjectType data = null;
//            try
//            {
//                if (token.UserRoles.Count > 0)
//                {
//                    Type genericClass = typeof(Repository<>);
//                    Type constructedClass = genericClass.MakeGenericType(typeof(ObjectType));
//                    //SQL server connection instance
//                    GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//                    //MongoDb connection instance
//                    //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//                    var created = (Repository<ObjectType>)Activator.CreateInstance(constructedClass, greenLeafServiceHelperDbContext);
//                    Expression<Func<ObjectType, bool>> campusDataExpression = x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID;

//                    var param = Expression.Parameter(typeof(ObjectType), "x");
//                    var body = Expression.AndAlso(Expression.Invoke(campusDataExpression, param), Expression.Invoke(expression, param));
//                    var fullCampusDataExpression = Expression.Lambda<Func<ObjectType, bool>>(body, param);

//                    using (var transaction = new TransactionScope(TransactionScopeOption.Suppress, TransactionScopeAsyncFlowOption.Enabled))
//                    {
//                        if (token.UserRoles[0] > (byte)UserAccessType.InstituteAdmin)
//                        {
//                            data = await created.FilterOneAsync(fullCampusDataExpression);
//                            if (data == null)
//                            {
//                                Expression<Func<ObjectType, bool>> instituteDataExpression = x => x.InstituteId == token.InstituteID && x.CampusId == 0;
//                                var body2 = Expression.AndAlso(Expression.Invoke(instituteDataExpression, param),
//                                    Expression.Invoke(expression, param));
//                                var fullInstituteDataExpression = Expression.Lambda<Func<ObjectType, bool>>(body2, param);

//                                data = await created.FilterOneAsync(fullInstituteDataExpression);
//                            }
//                        }
//                        if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
//                        {
//                            data = await created.FilterOneAsync(fullCampusDataExpression);
//                            if (data == null)
//                            {
//                                Expression<Func<ObjectType, bool>> instituteDataExpression = x => (x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                            || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == 0 && x.CampusId == token.CampusID);
//                                var body2 = Expression.AndAlso(Expression.Invoke(instituteDataExpression, param),
//                                    Expression.Invoke(expression, param));
//                                var fullInstituteDataExpression = Expression.Lambda<Func<ObjectType, bool>>(body2, param);

//                                data = await created.FilterOneAsync(fullInstituteDataExpression);
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //await ExceptionLogger.LogExceptionAsync(e, token, new ResponseMessage());
//            }
//            return data;
//        }
//        public static async Task<List<ObjectType>> GetDataListWithExpression<ObjectType>(Expression<Func<ObjectType, bool>> expression,
//            UserAuthorization token) where ObjectType : BaseModel
//        {
//            List<ObjectType> data = null;
//            try
//            {
//                if (token.UserRoles.Count > 0)
//                {
//                    Type genericClass = typeof(Repository<>);
//                    Type constructedClass = genericClass.MakeGenericType(typeof(ObjectType));
//                    //SQL server connection instance
//                    GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//                    //MongoDb connection instance
//                    //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//                    var created = (Repository<ObjectType>)Activator.CreateInstance(constructedClass, greenLeafServiceHelperDbContext);

//                    Expression<Func<ObjectType, bool>> dataExpression = x => x.InstituteId == token.InstituteID
//                        && x.CampusId == token.CampusID;
//                    if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
//                    {
//                        dataExpression = x => (x.InstituteId == token.InstituteID || x.InstituteId == 0);
//                    }
//                    else
//                    {
//                        dataExpression = x => (x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                            || (x.InstituteId == 0 && x.CampusId == 0) ||
//                                            (x.InstituteId == token.InstituteID && x.CampusId == 0);
//                    }
//                    var param = Expression.Parameter(typeof(ObjectType), "x");
//                    var body = Expression.AndAlso(Expression.Invoke(dataExpression, param), Expression.Invoke(expression, param));
//                    var fullExpression = Expression.Lambda<Func<ObjectType, bool>>(body, param);

//                    using (var transaction = new TransactionScope(TransactionScopeOption.Suppress, TransactionScopeAsyncFlowOption.Enabled))
//                    {
//                        data = await created.FilterListAsync(fullExpression);
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //await ExceptionLogger.LogExceptionAsync(e, token, new ResponseMessage());
//            }
//            return data.OrderByDescending(x => x.ObjActionHistory.CreatedDate).ToList();
//        }
//        public static async Task<List<ObjectType>> GetBothCampusAndInstituteData<ObjectType>(Expression<Func<ObjectType, bool>> expression, UserAuthorization token,
//            [Optional] InstituteInfoViewModel model) where ObjectType : BaseModel
//        {
//            List<ObjectType> data = null;
//            try
//            {
//                if (token.UserRoles.Count > 0)
//                {
//                    Type genericClass = typeof(Repository<>);
//                    Type constructedClass = genericClass.MakeGenericType(typeof(ObjectType));
//                    //SQL server connection instance
//                    GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//                    //MongoDb connection instance
//                    //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//                    var created = (Repository<ObjectType>)Activator.CreateInstance(constructedClass, greenLeafServiceHelperDbContext);
//                    Expression<Func<ObjectType, bool>> dataExpression = null;
//                    if (model != null)
//                    {
//                        dataExpression = x => (x.InstituteId == model.InstituteId
//                            && x.CampusId == model.CampusId) || (x.InstituteId == model.InstituteId
//                            && x.CampusId == 0);
//                    }
//                    else
//                    {
//                        dataExpression = x => (x.InstituteId == token.InstituteID
//                            && x.CampusId == token.CampusID) || (x.InstituteId == token.InstituteID
//                            && x.CampusId == 0);
//                    }
//                    var param = Expression.Parameter(typeof(ObjectType), "x");
//                    var body = Expression.AndAlso(Expression.Invoke(dataExpression, param), Expression.Invoke(expression, param));
//                    var fullExpression = Expression.Lambda<Func<ObjectType, bool>>(body, param);

//                    using (var transaction = new TransactionScope(TransactionScopeOption.Suppress, TransactionScopeAsyncFlowOption.Enabled))
//                    {
//                        data = await created.FilterListAsync(fullExpression);
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //await ExceptionLogger.LogExceptionAsync(e, token, new ResponseMessage());
//            }
//            return data;
//        }
//        public static async Task<(List<ObjectType>, List<AcademicYear>, long)> GetFilteredDataWithAcademicYears<ObjectType>(
//            IRepository<AcademicYear> academicYearRepository, RequestMessage requestMessage, UserAuthorization token) where ObjectType : BaseModel
//        {
//            List<AcademicYear> academicYears = new List<AcademicYear>();

//            long keyAcademicYearId = 0;
//            var obj = new { academicYearId = 0 };
//            var setting = new { data = new InstituteInfoViewModel(), obj };
//            dynamic searchkey = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
//            dynamic key = searchkey.obj;
//            List<ObjectType> allData = await DataController.GetDataList<ObjectType>(token, searchkey.data);
//            var data = new List<ObjectType>();
//            if (allData.Count > 0)
//            {
//                var academicYearsId = allData.Select(x => x["AcademicYearId"]).Distinct().ToList();

//                academicYears = await academicYearRepository.FilterListAsync(x =>
//                    academicYearsId.Contains(x.Id));
//                if (key != null && key.academicYearId > 0)
//                    keyAcademicYearId = key.academicYearId;
//                else
//                {
//                    var currentAcademicYear = academicYears.FirstOrDefault(x => x.StartDate.Date <= DateTime.UtcNow.Date
//                        && x.EndDate.Date >= DateTime.UtcNow.Date);
//                    if (currentAcademicYear != null)
//                        keyAcademicYearId = currentAcademicYear.Id;
//                    else
//                        keyAcademicYearId = academicYears.OrderBy(x => x.EndDate).LastOrDefault().Id;
//                }
//                data = allData.Where(x => (long)x["AcademicYearId"] == keyAcademicYearId).OrderByDescending(x => x.ObjActionHistory.CreatedDate).ToList();
//            }
//            return (data, academicYears, keyAcademicYearId);
//        }
//        public static async Task<(List<ObjectType>, MonthYearSelector)> GetFilteredDataWithMonthAndYears<ObjectType>(
//            string datePropertyName, string requestMessage, UserAuthorization token) where ObjectType : BaseModel
//        {
//            var obj = new { year = 0, month = 0, prev = false, next = false };
//            var setting = new { data = new InstituteInfoViewModel(), obj };
//            int keyMonth = 0;
//            int keyYear = 0;
//            dynamic searchkey = JsonConvert.DeserializeObject(requestMessage, setting.GetType());
//            dynamic key = searchkey.obj;
//            List<DateTime> dateTimes = new List<DateTime>();
//            List<int> years = new List<int>();
//            List<int> months = new List<int>();
//            var returnData = new MonthYearSelector();
//            List<ObjectType> allData = await DataController.GetDataList<ObjectType>(token, searchkey.data);
//            var data = new List<ObjectType>();
//            if (allData.Count > 0)
//            {
//                dateTimes = allData.Where(x => x[datePropertyName] != null).Select(y => (DateTime)y[datePropertyName]).ToList();
//                years = dateTimes.Select(x => x.Year).Distinct().ToList();

//                if (key != null && key.year >= 0)
//                    keyYear = key.year;
//                else
//                    keyYear = DateTime.Now.Year;
//                if (key != null && key.month >= 0)
//                    keyMonth = key.month;
//                else
//                    keyMonth = DateTime.Now.Month;

//                data = allData.Where(x => (x[datePropertyName] != null && (((DateTime)x[datePropertyName]).Year == keyYear
//                    && ((DateTime)x[datePropertyName]).Month == keyMonth)) || (key == null && x[datePropertyName] == null)).ToList();
//                if (data.Count == 0)
//                {
//                    DateTime date = DateTime.Now;
//                    List<ObjectType> dateData = allData.Where(x => x[datePropertyName] != null && (keyYear > 0 ? ((DateTime)x[datePropertyName]).Year == keyYear : true))
//                        .OrderBy(x => x[datePropertyName]).ToList();
//                    if (dateData.Count == 0)
//                        dateData = allData.OrderBy(x => x[datePropertyName]).ToList();
//                    if (key != null && key.prev)
//                        date = (DateTime)dateData.LastOrDefault()[datePropertyName];
//                    else if (key != null && key.next)
//                        date = (DateTime)dateData.FirstOrDefault()[datePropertyName];
//                    else
//                        date = (DateTime)dateData.LastOrDefault(x => x[datePropertyName] != null)[datePropertyName];
//                    keyMonth = date.Month;
//                    keyYear = date.Year;
//                    data = allData.Where(x => (x[datePropertyName] != null && ((DateTime)x[datePropertyName]).Year == date.Year
//                    && ((DateTime)x[datePropertyName]).Month == date.Month) || (key == null && x[datePropertyName] == null)).ToList();
//                    returnData.Change = true;
//                }
//                months = dateTimes.Where(y => y.Year == keyYear).Select(x => x.Month).Distinct().ToList();
//                if (!months.Contains(keyMonth))
//                {
//                    months.Add(keyMonth);
//                }
//                if (!years.Contains(keyYear))
//                {
//                    years.Add(keyYear);
//                }
//                years = years.OrderBy(z => z).ToList();
//                months = months.OrderBy(z => z).ToList();
//                if (data.Count > 0)
//                    data = data.OrderBy(x => x[datePropertyName]).ToList();
//            }
//            returnData.KeyMonth = keyMonth;
//            returnData.KeyYear = keyYear;
//            returnData.Months = months;
//            returnData.Years = years;
//            return (data, returnData);
//        }
//        public static async Task<(List<ObjectType>, MonthYearSelector)> GetFilteredDataWithDateMonthAndYears<ObjectType>(
//            string datePropertyName, string requestMessage, UserAuthorization token) where ObjectType : BaseModel
//        {
//            var obj = new { year = 0, month = 0, date = 0, prev = false, next = false };
//            var setting = new { data = new InstituteInfoViewModel(), obj };
//            int keyDate = 0;
//            int keyMonth = 0;
//            int keyYear = 0;
//            dynamic searchkey = JsonConvert.DeserializeObject(requestMessage, setting.GetType());
//            dynamic key = searchkey.obj;
//            List<DateTime> dateTimes = new List<DateTime>();
//            List<int> years = new List<int>();
//            List<int> months = new List<int>();
//            List<int> dates = new List<int>();
//            var returnData = new MonthYearSelector();
//            List<ObjectType> allData = await DataController.GetDataList<ObjectType>(token, searchkey.data);
//            var data = new List<ObjectType>();
//            if (allData.Count > 0)
//            {
//                dateTimes = allData.Where(x => x[datePropertyName] != null).Select(y => (DateTime)y[datePropertyName]).ToList();
//                years = dateTimes.Select(x => x.Year).Distinct().ToList();

//                if (key != null && key.year >= 0)
//                    keyYear = key.year;
//                else
//                    keyYear = DateTime.Now.Year;
//                if (key != null && key.month >= 0)
//                    keyMonth = key.month;
//                else
//                    keyMonth = DateTime.Now.Month;
//                if (key != null && key.date >= 0)
//                    keyDate = key.date;
//                else
//                    keyDate = DateTime.Now.Day;

//                data = allData.Where(x => (x[datePropertyName] != null && (((DateTime)x[datePropertyName]).Year == keyYear
//                    && ((DateTime)x[datePropertyName]).Month == keyMonth) && ((DateTime)x[datePropertyName]).Day == keyDate) || (key == null && x[datePropertyName] == null)).ToList();
//                if (data.Count == 0)
//                {
//                    DateTime date = DateTime.Now;
//                    List<ObjectType> dateData = allData.Where(x => x[datePropertyName] != null && (keyYear > 0 ? ((DateTime)x[datePropertyName]).Year == keyYear : true))
//                        .OrderBy(x => x[datePropertyName]).ToList();
//                    if (dateData.Count == 0)
//                        dateData = allData.OrderBy(x => x[datePropertyName]).ToList();
//                    if (key != null && key.prev)
//                        date = (DateTime)dateData.LastOrDefault()[datePropertyName];
//                    else if (key != null && key.next)
//                        date = (DateTime)dateData.FirstOrDefault()[datePropertyName];
//                    else
//                        date = (DateTime)dateData.LastOrDefault(x => x[datePropertyName] != null)[datePropertyName];
//                    keyMonth = date.Month;
//                    keyYear = date.Year;
//                    data = allData.Where(x => (x[datePropertyName] != null && ((DateTime)x[datePropertyName]).Year == date.Year
//                    && ((DateTime)x[datePropertyName]).Month == date.Month && ((DateTime)x[datePropertyName]).Day == date.Day) || (key == null && x[datePropertyName] == null)).ToList();
//                    returnData.Change = true;
//                }
//                months = dateTimes.Where(y => y.Year == keyYear).Select(x => x.Month).Distinct().ToList();
//                dates = dateTimes.Where(y => y.Year == keyYear && y.Month == keyMonth).Select(x => x.Day).Distinct().ToList();
//                if (!dates.Contains(keyDate))
//                {
//                    dates.Add(keyDate);
//                }
//                if (!months.Contains(keyMonth))
//                {
//                    months.Add(keyMonth);
//                }
//                if (!years.Contains(keyYear))
//                {
//                    years.Add(keyYear);
//                }
//                years = years.OrderBy(z => z).ToList();
//                months = months.OrderBy(z => z).ToList();
//                dates = dates.OrderBy(z => z).ToList();
//                if (data.Count > 0)
//                    data = data.OrderBy(x => x[datePropertyName]).ToList();
//            }
//            returnData.KeyDate = keyDate;
//            returnData.KeyMonth = keyMonth;
//            returnData.KeyYear = keyYear;
//            returnData.Months = months;
//            returnData.Years = years;
//            returnData.Dates = dates;
//            return (data, returnData);
//        }
//    }
//}
