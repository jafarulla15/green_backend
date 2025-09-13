//using GreenLeafServiceHelper.Attributes;
//using GreenLeafServiceHelper.Models;
//using GreenLeafServiceHelper.Repository;
//using System.ComponentModel.DataAnnotations.Schema;
//using System.Reflection;

//namespace CommonBLL
//{
//    public class DeletePreventer
//    {
//        public static bool CheckDeletableWithEnum<EnumType>(Object Id) where EnumType : Enum
//        {
//            bool isDeletable = true;
//            if (Id != null)
//            {
//                var enumType = typeof(EnumType);
//                var keys = Enum.GetValues(enumType);
//                long deletedId = 0;
//                deletedId = Convert.ToInt64(Id);
//                if (deletedId > 0)
//                {
//                    foreach (var key in keys)
//                    {
//                        long enumKey = (int)key;
//                        if (enumKey == deletedId)
//                        {
//                            isDeletable = false;
//                            break;
//                        }
//                    }
//                }
//            }
//            return isDeletable;
//        }
//        //public async static Task<bool> CheckDeletableWithObject<ObjectType>(ObjectType dataToDelete) where ObjectType : BaseModel
//        //{
//        //    bool isDeletable = true;
//        //    if (dataToDelete != null)
//        //    {
//        //        Type type = typeof(ObjectType);
//        //        //SQL server connection instance
//        //        MERPDbContext mERPDbContext = new MERPDbContext();
//        //        //MongoDb connection instance
//        //        //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//        //        Type genericClass = typeof(Repository<>);
//        //        List<PropertyInfo> propertyInfos = type.GetProperties().Where(x => 
//        //            x.PropertyType.Assembly.FullName == type.Assembly.FullName).ToList();

//        //        foreach (PropertyInfo propertyInfo in propertyInfos)
//        //        {
//        //            Type constructedClass = genericClass.MakeGenericType(propertyInfo.PropertyType);
//        //            dynamic created = Activator.CreateInstance(constructedClass, mERPDbContext);
//        //            string referenceColumnName = type.Name + "Id";
//        //            var @object = await created.GetReferenceData(referenceColumnName, dataToDelete.Id);
//        //            if (@object != null)
//        //            {
//        //                return false;
//        //            }
//        //        }
//        //    }
//        //   return isDeletable;
//        //}
//        public async static Task<bool> CheckDeletableWithObjectAndPropertyName<ObjectType>(ObjectType dataToDelete, params string[] referencePropertyNames) where ObjectType : BaseModel
//        {
//            bool isDeletable = true;
//            if (dataToDelete != null)
//            {
//                Type type = typeof(ObjectType);
//                //SQL server connection instance
//                GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//                //MongoDb connection instance
//                //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//                Type genericClass = typeof(Repository<>);
//                List<PropertyInfo> propertyInfos = type.GetProperties().Where(x =>
//                    x.PropertyType.Assembly.FullName == type.Assembly.FullName
//                    && x.PropertyType.Name != "ActionHistory" && (!Attribute.IsDefined(x, typeof(NotMappedAttribute))
//                    || Attribute.IsDefined(x, typeof(JsonDataAttribute)))).ToList();
//                List<PropertyInfo> refPropertyInfos = type.GetProperties().Where(x => x.Name == "RefIdInJson").ToList();

//                foreach (PropertyInfo propertyInfo in refPropertyInfos)
//                {
//                    var types = propertyInfo.GetCustomAttribute<JsonDataAttribute>().Types;
//                    foreach (JsonDataOptions refType in types)
//                    {
//                        Type constructedClass = genericClass.MakeGenericType(refType.ReferenceType);
//                        dynamic created = Activator.CreateInstance(constructedClass, greenLeafServiceHelperDbContext);
//                        string fieldName = refType.FieldName != null ? refType.FieldName : type.Name + "Id";

//                        var @object = await created.GetReferenceDataFromJson(refType.JsonColumnName, dataToDelete.Id, fieldName, refType.IsJsonArray);
//                        if (@object)
//                        {
//                            return false;
//                        }
//                    }
//                }
//                foreach (PropertyInfo propertyInfo in propertyInfos)
//                {
//                    Type constructedClass = genericClass.MakeGenericType(propertyInfo.PropertyType);
//                    dynamic created = Activator.CreateInstance(constructedClass, greenLeafServiceHelperDbContext);
//                    string referenceColumnName = "";
//                    int count = 0;
//                    Type properyType = null;
//                    if (referencePropertyNames.Length > 0)
//                    {
//                        while (string.IsNullOrEmpty(referenceColumnName) && count < referencePropertyNames.Length)
//                        {
//                            var referenceProperty = propertyInfo.PropertyType.GetProperties().FirstOrDefault(x => x.Name == referencePropertyNames[count]);
//                            if (referenceProperty != null)
//                            {
//                                referenceColumnName = referenceProperty.Name;
//                                properyType = referenceProperty.PropertyType;
//                            }
//                            count++;
//                        }
//                    }
//                    if (string.IsNullOrEmpty(referenceColumnName))
//                    {
//                        referenceColumnName = type.Name + "Id";
//                    }
//                    var @object = await created.GetReferenceData(referenceColumnName, dataToDelete.Id, properyType);
//                    if (@object != null)
//                    {
//                        return false;
//                    }
//                }
//            }
//            return isDeletable;
//        }
//        public async static Task<bool> CheckDeletableOfJsonData<ObjectType>(ObjectType dataToDelete) where ObjectType : BaseModel
//        {
//            bool isDeletable = true;
//            if (dataToDelete != null)
//            {
//                Type type = typeof(ObjectType);
//                //SQL server connection instance
//                GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//                //MongoDb connection instance
//                //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//                Type genericClass = typeof(Repository<>);
//                List<PropertyInfo> propertyInfos = type.GetProperties().Where(x => x.Name == "RefIdInJson").ToList();

//                foreach (PropertyInfo propertyInfo in propertyInfos)
//                {
//                    var types = propertyInfo.GetCustomAttribute<JsonDataAttribute>().Types;
//                    //foreach(Type refType in types)
//                    //{
//                    //    Type constructedClass = genericClass.MakeGenericType(refType);
//                    //    dynamic created = Activator.CreateInstance(constructedClass, mERPDbContext);
//                    //    string referenceColumnName = refType.Name + "Id";

//                    //    var @object = await created.GetReferenceData(referenceColumnName, dataToDelete.Id, refType);
//                    //    if (@object != null)
//                    //    {
//                    //        return false;
//                    //    }
//                    //}
//                }
//            }
//            return isDeletable;
//        }
//    }
//}
