using Common.Models;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using BenevolentLoan.Models;
using Newtonsoft.Json;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace BenevolentLoan.Common
{
    public static class TableDataProvider
    {
        public static (List<TableDataType>, long) GetTableData<TableDataType>(string requestContent, UserAuthorization token,
            [Optional] Expression<Func<TableDataType, bool>> expression) where TableDataType : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
            Expression<Func<TableDataType, bool>> fullCampusDataExpression = null;
            if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
            {
                fullCampusDataExpression = x => true;
            }
            else
            {
                long campusId = 0;
                long instituteId = 0;
                if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                {

                }
                else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                {
                    campusId = tableDataOptions.CampusId > 0 ? tableDataOptions.CampusId : 0;
                    instituteId = tableDataOptions.InstituteId > 0 ? tableDataOptions.InstituteId : token.InstituteID;
                    if (campusId > 0)
                        fullCampusDataExpression = x => x.CampusId == campusId && x.InstituteId == instituteId;
                    else
                        fullCampusDataExpression = x => x.InstituteId == instituteId;
                }
                else
                {
                    campusId = tableDataOptions.CampusId > 0 ? tableDataOptions.CampusId : token.CampusID;
                    instituteId = tableDataOptions.InstituteId > 0 ? tableDataOptions.InstituteId : token.InstituteID;
                    fullCampusDataExpression = x => x.CampusId == campusId && x.InstituteId == instituteId;
                }
                if (expression != null)
                {
                    var param = Expression.Parameter(typeof(TableDataType), "x");
                    var body = Expression.AndAlso(Expression.Invoke(fullCampusDataExpression, param), Expression.Invoke(expression, param));
                    fullCampusDataExpression = Expression.Lambda<Func<TableDataType, bool>>(body, param);
                }
            }
            var count = dbContext.Set<TableDataType>()
                .Where(fullCampusDataExpression).Count();

            return (dbContext.Set<TableDataType>()
                .Where(fullCampusDataExpression)
                .OrderByDescending(x => x.ObjActionHistory.CreatedDate)
                .Skip(tableDataOptions.Skip)
                .Take(tableDataOptions.Take)
                .ToList(), count);
        }
        public async static Task<(List<TableDataType>, long)> GetTableData2<TableDataType>(string requestContent, UserAuthorization token,
            [Optional] Expression<Func<TableDataType, bool>> expression) where TableDataType : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
            Expression<Func<TableDataType, bool>> fullCampusDataExpression = GetFilterExpression(token, tableDataOptions, expression);
            if (!string.IsNullOrEmpty(tableDataOptions.FilterColumnName))
            {
                Expression<Func<TableDataType, bool>> columnFilterExpression = null;
                string[] columnWithValue = tableDataOptions.FilterColumnName.Split(':');
                if (columnWithValue[1] == "array")
                {
                    List<byte> status = JsonConvert.DeserializeObject<List<byte>>((string)tableDataOptions.FilterColumnValue);
                    if (status.Count > 0)
                        columnFilterExpression = x => status.Contains((byte)x[columnWithValue[0]]);
                }
                else if (columnWithValue[1] == "string")
                {
                    if (!string.IsNullOrEmpty(tableDataOptions.ReferenceTableName) && !string.IsNullOrEmpty(tableDataOptions.ReferenceColumnName))
                    {
                        Type type = Type.GetType($"Common.EntityModels.{tableDataOptions.ReferenceTableName}, CommonService");
                        dynamic classObject = Activator.CreateInstance(type);
                        List<long> ids = GetReferenceTableIdsBySearchValue(classObject, tableDataOptions);
                        columnFilterExpression = x => ids.Contains((long)x[columnWithValue[0]]);
                    }
                    else
                    {
                        var searchData = dbContext.Set<TableDataType>().Where(fullCampusDataExpression).ToList().FindAll(x => x[columnWithValue[0]] != null && (x[columnWithValue[0]].ToString().ToLower())
                            .Contains(tableDataOptions.FilterColumnValue.ToString().ToLower()));
                        var filterData = searchData
                             .OrderByDescending(x => x.ObjActionHistory.CreatedDate)
                             .Skip(tableDataOptions.Skip)
                             .Take(tableDataOptions.Take).ToList();
                        return (filterData, searchData.Count());
                    }
                    //else
                    //    columnFilterExpression = x => x[columnWithValue[0]] != null &&
                    //        (x[columnWithValue[0]].ToString().ToLower()).Contains(tableDataOptions.FilterColumnValue.ToString().ToLower());
                }
                else if (columnWithValue[1] == "byte")
                    columnFilterExpression = x => (byte)x[columnWithValue[0]] == (byte)tableDataOptions.FilterColumnValue;
                else if (columnWithValue[1] == "long")
                    columnFilterExpression = x => (long)x[columnWithValue[0]] == (long)tableDataOptions.FilterColumnValue;
                else if (columnWithValue[1] == "int")
                    columnFilterExpression = x => (int)x[columnWithValue[0]] == (int)tableDataOptions.FilterColumnValue;
                else if (columnWithValue[1] == "bool")
                {
                    List<bool> isBool = JsonConvert.DeserializeObject<List<bool>>((string)tableDataOptions.FilterColumnValue);
                    if (isBool.Count > 0)
                        columnFilterExpression = x => isBool.Contains((bool)x[columnWithValue[0]]);
                }
                else if (columnWithValue[1] == "date")
                {
                    columnFilterExpression = x => (x[columnWithValue[0]] != null ? ((DateTime)x[columnWithValue[0]]).Date >= ((DateTime)tableDataOptions.FormDate).Date
                    : false) && (x[columnWithValue[0]] != null ? ((DateTime)x[columnWithValue[0]]).Date <= ((DateTime)tableDataOptions.ToDate).Date : false);
                }
                else
                    columnFilterExpression = x => true;
                if (columnFilterExpression != null)
                {
                    var param = Expression.Parameter(typeof(TableDataType), "x");
                    var body = Expression.AndAlso(Expression.Invoke(fullCampusDataExpression, param), Expression.Invoke(columnFilterExpression, param));
                    fullCampusDataExpression = Expression.Lambda<Func<TableDataType, bool>>(body, param);
                }
            }
            var data = dbContext.Set<TableDataType>()
                .Where(fullCampusDataExpression).ToList();
            return (data
                .OrderByDescending(x => x.ObjActionHistory.CreatedDate)
                .Skip(tableDataOptions.Skip)
                .Take(tableDataOptions.Take)
                .ToList(), data.Count());

            //var count = dbContext.Set<TableDataType>()
            //    .Where(fullCampusDataExpression).Count();

            //return (dbContext.Set<TableDataType>()
            //    .Where(fullCampusDataExpression)
            //    .Skip(tableDataOptions.Skip)
            //    .Take(tableDataOptions.Take)
            //    .ToList(), count);
        }
        public static List<ValueAndId> GetAllStatusWithValue<EnumType, TableDataType>(string requestContent, string enumValueCoumnName,
            UserAuthorization token) where EnumType : Enum where TableDataType : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            Expression<Func<TableDataType, bool>> tableExpression = GetFilterExpression<TableDataType>(token, tableDataOptions);
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (tableDataOptions.Skip == 0 && !tableDataOptions.HasValue)
            {
                BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
                var statuses = dbContext.Set<TableDataType>().Where(tableExpression).Select(x => x[enumValueCoumnName]).Distinct().ToList();
                foreach (byte status in statuses)
                {
                    var item = new ValueAndId()
                    {
                        Id = status,
                        Name = Formater.GetEnumValueDescription<EnumType>(status)
                    };
                    valueAndIds.Add(item);
                }
                return valueAndIds;
            }
            return null;
        }
        public static List<ValueAndId> GetAllStatusWithDefaultValue<EnumType, TableDataType>(string requestContent, string enumValue,
            UserAuthorization token) where EnumType : Enum where TableDataType : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            Expression<Func<TableDataType, bool>> tableExpression = GetFilterExpression<TableDataType>(token, tableDataOptions);
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (tableDataOptions.Skip == 0 && !tableDataOptions.HasValue)
            {
                BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
                tableDataOptions.FilterColumnName = "Status";
                tableDataOptions.FilterColumnValue = enumValue;
                Expression<Func<TableDataType, bool>> columnFilterExpression = null;
                Expression<Func<TableDataType, bool>> expression = null;
                List<byte> lstStatus = JsonConvert.DeserializeObject<List<byte>>((string)tableDataOptions.FilterColumnValue);
                if (lstStatus.Count > 0)
                    columnFilterExpression = x => lstStatus.Contains((byte)x[tableDataOptions.FilterColumnName]);
                if (columnFilterExpression != null)
                {
                    var param = Expression.Parameter(typeof(TableDataType), "x");
                    var body = Expression.AndAlso(Expression.Invoke(tableExpression, param), Expression.Invoke(columnFilterExpression, param));
                    expression = Expression.Lambda<Func<TableDataType, bool>>(body, param);
                }
                var statuses = dbContext.Set<TableDataType>().Where(expression).Select(x => x[tableDataOptions.FilterColumnName]).Distinct().ToList();
                foreach (byte status in statuses)
                {
                    var item = new ValueAndId()
                    {
                        Id = status,
                        Name = Formater.GetEnumValueDescription<EnumType>(status)
                    };
                    valueAndIds.Add(item);
                }
                return valueAndIds;
            }
            return null;
        }
        public static List<ValueAndId> GetReferenceTableValueAndId<ReferenceTableType, BaseTableType>(string requestContent, string columnName,
            string referenceTableValueColumnName, UserAuthorization token)
            where ReferenceTableType : BaseModel
            where BaseTableType : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            Expression<Func<BaseTableType, bool>> baseTableExpression = GetFilterExpression<BaseTableType>(token, tableDataOptions);
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (tableDataOptions.Skip == 0 && !tableDataOptions.HasValue)
            {
                BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
                var statuses = dbContext.Set<BaseTableType>().Where(baseTableExpression).Select(x => x[columnName]).Distinct().ToList();
                foreach (long status in statuses)
                {
                    var referenceTableData = dbContext.Set<ReferenceTableType>().FirstOrDefault(x => x.Id == status);
                    if (referenceTableData != null)
                    {
                        var item = new ValueAndId()
                        {
                            Id = status,
                            Name = referenceTableData[referenceTableValueColumnName].ToString()
                        };
                        valueAndIds.Add(item);
                    }
                }
                return valueAndIds;
            }
            return null;
        }
        public static async Task<List<ValueAndId>> GetReferenceTableValueAndIdForOthersApi<ReferenceApiTableType, BaseTableType>(string requestContent, string columnName,
            string referenceTableValueColumnName, UserAuthorization token, string accessToken, string tableName)
            where ReferenceApiTableType : BaseModel
            where BaseTableType : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            Expression<Func<BaseTableType, bool>> baseTableExpression = GetFilterExpression<BaseTableType>(token, tableDataOptions);
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (tableDataOptions.Skip == 0 && !tableDataOptions.HasValue)
            {
                BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
                var statuses = dbContext.Set<BaseTableType>().Where(baseTableExpression).Select(x => x[columnName]).Distinct().ToList();
                foreach (long status in statuses)
                {
                    List<ReferenceApiTableType> academicYears = await ApiHelper.ApiPostAsync<List<ReferenceApiTableType>>("0", tableName + "/search", accessToken);
                    var referenceTableData = academicYears.FirstOrDefault(x => x.Id == status);
                    if (referenceTableData != null)
                    {
                        var item = new ValueAndId()
                        {
                            Id = status,
                            Name = referenceTableData[referenceTableValueColumnName].ToString()
                        };
                        valueAndIds.Add(item);
                    }
                }
                return valueAndIds;
            }
            return null;
        }
        public static List<ValueAndId> GetNestedReferenceTableValueAndId<ReferenceTableType, BaseTableType, T>(string requestContent, string columnName,
            string[] referenceColumnName, UserAuthorization token, string[] nestedReferenceColumnName)
            where ReferenceTableType : BaseModel
            where BaseTableType : BaseModel
            where T : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            Expression<Func<BaseTableType, bool>> baseTableExpression = GetFilterExpression<BaseTableType>(token, tableDataOptions);
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (tableDataOptions.Skip == 0 && !tableDataOptions.HasValue)
            {
                BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
                var statuses = dbContext.Set<BaseTableType>().Where(baseTableExpression).Select(x => x[columnName]).Distinct().ToList();
                foreach (long status in statuses)
                {
                    var referenceTableData = dbContext.Set<ReferenceTableType>().FirstOrDefault(x => x.Id == status);

                    if (referenceTableData != null)
                    {
                        if (nestedReferenceColumnName.Length > 0)
                        {
                            string name = String.Empty;
                            for (int i = 0; i < nestedReferenceColumnName.Length; i++)
                            {
                                var nestedReferenceValues = dbContext.Set<T>().FirstOrDefault(x => x.Id == (long)referenceTableData[referenceColumnName[0]]);
                                if (nestedReferenceValues != null)
                                {
                                    name += nestedReferenceValues[nestedReferenceColumnName[i]].ToString();
                                    if (referenceColumnName.Length > 1)
                                    {
                                        name += " - " + referenceTableData[referenceColumnName[i + 1]];
                                    };
                                }
                            }
                            if (name != null)
                            {
                                var item = new ValueAndId()
                                {
                                    Id = status,
                                    Name = name
                                };
                                valueAndIds.Add(item);
                            }
                        }
                    }

                }
                return valueAndIds;
            }
            return null;
        }
        public static List<ValueAndId> GetNestedReferenceTableValueAndIdFor3Table<ReferenceTableType, BaseTableType, T1, T2>(string requestContent, string columnName,
            string[] referenceColumnName, string[] T1ColumnName, UserAuthorization token, string[] nestedReferenceColumnName)
            where ReferenceTableType : PrimaryKeyModel
            where BaseTableType : BaseModel
            where T1 : BaseModel
            where T2 : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            Expression<Func<BaseTableType, bool>> baseTableExpression = GetFilterExpression<BaseTableType>(token, tableDataOptions);
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (tableDataOptions.Skip == 0 && !tableDataOptions.HasValue)
            {
                BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
                var selectedColumn = dbContext.Set<BaseTableType>().Where(baseTableExpression).Select(x => x[columnName]).Distinct().ToList();
                foreach (var column in selectedColumn)
                {
                    if (column.GetType().Name == "String")
                    {
                        string name = String.Empty;
                        List<long> ids = JsonConvert.DeserializeObject<List<long>>((string)column);
                        for (int i = 0; i < ids.Count; i++)
                        {
                            var refTableData = dbContext.Set<ReferenceTableType>().FirstOrDefault(x => x.Id == ids[i]);
                            if (refTableData != null)
                            {
                                if (nestedReferenceColumnName.Length > 0)
                                {
                                    for (int j = 0; j < nestedReferenceColumnName.Length; j++)
                                    {
                                        var nestedReferenceValues = dbContext.Set<T1>().FirstOrDefault(x => x.Id == (long)refTableData[referenceColumnName[0]]);
                                        if (nestedReferenceValues != null)
                                        {
                                            var selectedTableData = dbContext.Set<T2>().FirstOrDefault(x => x.Id == (long)nestedReferenceValues[T1ColumnName[0]]);
                                            name += selectedTableData[nestedReferenceColumnName[j]].ToString();
                                            if (referenceColumnName.Length > 1)
                                            {
                                                name += " - " + refTableData[referenceColumnName[j + 1]];
                                            };
                                        }
                                    }
                                }
                            }
                        }
                        if (name != null)
                        {
                            var item = new ValueAndId()
                            {
                                Id = Convert.ToInt64(column),
                                Name = name
                            };
                            valueAndIds.Add(item);
                        }
                    }
                    else
                    {
                        var referenceTableData = dbContext.Set<ReferenceTableType>().FirstOrDefault(x => x.Id == (long)column);
                        if (referenceTableData != null)
                        {
                            if (nestedReferenceColumnName.Length > 0)
                            {
                                string name = String.Empty;
                                for (int i = 0; i < nestedReferenceColumnName.Length; i++)
                                {
                                    var nestedReferenceValues = dbContext.Set<T1>().FirstOrDefault(x => x.Id == (long)referenceTableData[referenceColumnName[0]]);
                                    if (nestedReferenceValues != null)
                                    {
                                        var selectedTableData = dbContext.Set<T2>().FirstOrDefault(x => x.Id == (long)nestedReferenceValues[T1ColumnName[0]]);
                                        name += selectedTableData[nestedReferenceColumnName[i]].ToString();
                                        if (referenceColumnName.Length > 1)
                                        {
                                            name += " - " + selectedTableData[referenceColumnName[i + 1]];
                                        };
                                    }
                                }
                                if (name != null)
                                {
                                    var item = new ValueAndId()
                                    {
                                        Id = (long)column,
                                        Name = name
                                    };
                                    valueAndIds.Add(item);
                                }
                            }
                        }
                    }
                }
                return valueAndIds;
            }
            return null;
        }
        public static List<ValueAndId> GetNestedReferenceTableValueAndIdFor2Table<ReferenceTableType, BaseTableType, T>(string requestContent, string columnName,
            string[] referenceColumnName, UserAuthorization token, string[] nestedReferenceColumnName)
            where ReferenceTableType : PrimaryKeyModel
            where BaseTableType : BaseModel
            where T : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            Expression<Func<BaseTableType, bool>> baseTableExpression = GetFilterExpression<BaseTableType>(token, tableDataOptions);
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (tableDataOptions.Skip == 0 && !tableDataOptions.HasValue)
            {
                BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
                var selectedColumn = dbContext.Set<BaseTableType>().Where(baseTableExpression).Select(x => x[columnName]).Distinct().ToList();
                foreach (var column in selectedColumn)
                {
                    if (column.GetType().Name == "String")
                    {
                        string name = String.Empty;
                        List<long> ids = JsonConvert.DeserializeObject<List<long>>((string)column);
                        for (int i = 0; i < ids.Count; i++)
                        {
                            var refTableData = dbContext.Set<ReferenceTableType>().FirstOrDefault(x => x.Id == ids[i]);
                            if (refTableData != null)
                            {
                                if (nestedReferenceColumnName.Length > 0)
                                {
                                    for (int j = 0; j < nestedReferenceColumnName.Length; j++)
                                    {
                                        var nestedReferenceValues = dbContext.Set<T>().FirstOrDefault(x => x.Id == (long)refTableData[referenceColumnName[0]]);
                                        if (nestedReferenceValues != null)
                                        {
                                            name += nestedReferenceValues[nestedReferenceColumnName[j]].ToString();
                                            if (referenceColumnName.Length > 1)
                                            {
                                                name += " - " + refTableData[referenceColumnName[j + 1]];
                                            };
                                        }
                                    }
                                }
                            }
                        }
                        if (name != null)
                        {
                            var item = new ValueAndId()
                            {
                                Id = Convert.ToInt64(column),
                                Name = name
                            };
                            valueAndIds.Add(item);
                        }
                    }
                    else
                    {
                        var referenceTableData = dbContext.Set<ReferenceTableType>().FirstOrDefault(x => x.Id == (long)column);
                        if (referenceTableData != null)
                        {
                            if (nestedReferenceColumnName.Length > 0)
                            {
                                string name = String.Empty;
                                for (int i = 0; i < nestedReferenceColumnName.Length; i++)
                                {
                                    var nestedReferenceValues = dbContext.Set<T>().FirstOrDefault(x => x.Id == (long)referenceTableData[referenceColumnName[0]]);
                                    if (nestedReferenceValues != null)
                                    {
                                        name += nestedReferenceValues[nestedReferenceColumnName[i]].ToString();
                                        if (referenceColumnName.Length > 1)
                                        {
                                            name += " - " + nestedReferenceValues[referenceColumnName[i + 1]];
                                        };
                                    }
                                }
                                if (name != null)
                                {
                                    var item = new ValueAndId()
                                    {
                                        Id = (long)column,
                                        Name = name
                                    };
                                    valueAndIds.Add(item);
                                }
                            }
                        }
                    }
                }
                return valueAndIds;
            }
            return null;
        }
        public static List<ValueAndId> GetJasonTableValueAndId<BaseTableType>(string requestContent, UserAuthorization token, string columnName, string jsonColumnName)
            where BaseTableType : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            Expression<Func<BaseTableType, bool>> baseTableExpression = GetFilterExpression<BaseTableType>(token, tableDataOptions);
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (tableDataOptions.Skip == 0 && !tableDataOptions.HasValue)
            {
                BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
                List<BaseTableType> tableData = dbContext.Set<BaseTableType>().Where(baseTableExpression).ToList();
                foreach (BaseTableType data in tableData)
                {
                    var stringData = data[columnName];
                    var jsonData = stringData.GetType().GetProperty(jsonColumnName).GetValue(stringData, null);
                    if (jsonData != null)
                    {
                        var item = new ValueAndId()
                        {
                            Id = data.Id,
                            Name = jsonData.ToString()
                        };
                        valueAndIds.Add(item);
                    }
                }
                return valueAndIds;
            }
            return null;
        }
        public static List<long> GetReferenceTableIdsBySearchValue<T>(T tableName, TableDataOptions tableDataOptions) where T : BaseModel
        {
            BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
            var data = dbContext.Set<T>().ToList();
            var filterId = data.FindAll(x => x[tableDataOptions.ReferenceColumnName].ToString().ToLower().Trim()
                .Contains(tableDataOptions.FilterColumnValue.ToString().ToLower().Trim())).Select(p => p.Id).ToList();
            return filterId;
            //return dbContext.Set<T>().Where(x => x[tableDataOptions.ReferenceColumnName].ToString().ToLower().Trim()
            //    .Contains(tableDataOptions.FilterColumnValue.ToString().ToLower().Trim())).Select(p => p.Id).ToList();
        }
        public static Expression<Func<TableDataType, bool>> GetFilterExpression<TableDataType>(UserAuthorization token,
            TableDataOptions tableDataOptions, [Optional] Expression<Func<TableDataType, bool>> expression) where TableDataType : BaseModel
        {
            Expression<Func<TableDataType, bool>> fullCampusDataExpression = null;
            if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
            {
                fullCampusDataExpression = x => true;
            }
            else
            {
                long campusId = 0;
                long instituteId = 0;
                if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                {

                }
                else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                {
                    campusId = tableDataOptions.CampusId > 0 ? tableDataOptions.CampusId : 0;
                    instituteId = tableDataOptions.InstituteId > 0 ? tableDataOptions.InstituteId : token.InstituteID;
                    if (campusId > 0)
                        fullCampusDataExpression = x => (x.CampusId == campusId || x.CampusId == 0) && x.InstituteId == instituteId || x.InstituteId == 0;
                    else
                        fullCampusDataExpression = x => x.InstituteId == instituteId || x.InstituteId == 0;
                }
                else
                {
                    campusId = tableDataOptions.CampusId > 0 ? tableDataOptions.CampusId : token.CampusID;
                    instituteId = tableDataOptions.InstituteId > 0 ? tableDataOptions.InstituteId : token.InstituteID;
                    fullCampusDataExpression = x => (x.CampusId == campusId || x.CampusId == 0) && x.InstituteId == instituteId || x.InstituteId == 0;
                }
                if (expression != null)
                {
                    var param = Expression.Parameter(typeof(TableDataType), "x");
                    var body = Expression.AndAlso(Expression.Invoke(fullCampusDataExpression, param), Expression.Invoke(expression, param));
                    fullCampusDataExpression = Expression.Lambda<Func<TableDataType, bool>>(body, param);
                }
            }
            return fullCampusDataExpression;
        }
        public static List<ValueAndId> GetAllStatusWithValueForSpecificEnum<EnumType, TableDataType>(string requestContent, string enumValueCoumnName,
        UserAuthorization token, byte filterEnum, string filterEnumName) where EnumType : Enum where TableDataType : BaseModel
        {
            TableDataOptions tableDataOptions = JsonConvert.DeserializeObject<TableDataOptions>(requestContent);
            Expression<Func<TableDataType, bool>> tableExpression = GetFilterExpression<TableDataType>(token, tableDataOptions);
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (tableDataOptions.Skip == 0 && !tableDataOptions.HasValue)
            {
                Expression<Func<TableDataType, bool>> expression = x => (byte)x[filterEnumName] == filterEnum;
                BenevolentLoanDbContext dbContext = new BenevolentLoanDbContext();
                var param = Expression.Parameter(typeof(TableDataType), "x");
                var body = Expression.AndAlso(Expression.Invoke(tableExpression, param), Expression.Invoke(expression, param));
                tableExpression = Expression.Lambda<Func<TableDataType, bool>>(body, param);

                var statuses = dbContext.Set<TableDataType>().Where(tableExpression).Select(x => x[enumValueCoumnName]).Distinct().ToList();
                foreach (byte status in statuses)
                {
                    var item = new ValueAndId()
                    {
                        Id = status,
                        Name = Formater.GetEnumValueDescription<EnumType>(status)
                    };
                    valueAndIds.Add(item);
                }
                return valueAndIds;
            }
            return null;
        }
    }
}
