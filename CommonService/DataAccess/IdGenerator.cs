//using GreenLeafServiceHelper.EntityModels;
//using GreenLeafServiceHelper.Models;
//using GreenLeafServiceHelper.Repository;
//using System.Reflection;
//using System.Text;
//using System.Text.RegularExpressions;
//using System.Transactions;

//namespace CommonBLL
//{
//    public class IdGenerator
//    {
//        public static long GenerateChildClassIdAsync<ObjectType>(List<ObjectType> listOfObject) where ObjectType : PrimaryKeyModel
//        {
//            long id = 0;
//            if (listOfObject.Count() > 0)
//            {
//                id = listOfObject.Max(x => x.Id);
//            }
//            return id;
//        }
//        public async static Task<CodeAndId> GenerateBaseClassIdAsync<ObjectType>(List<ObjectType> listOfObject,
//            long campusId, long instituteId) where ObjectType : BaseModel
//        {
//            long id = 0;
//            string no = "";
//            int CodeGenerateNameId = (int)Enum.Parse(typeof(CodeGenerateName), typeof(ObjectType).Name);
//            if (listOfObject.Count() > 0)
//            {
//                var lastGeneratedRow = listOfObject.OrderBy(x => x.Id).ToList().LastOrDefault();
//                id = lastGeneratedRow.Id;
//                var campusData = listOfObject.Where(x => x.InstituteId == instituteId && x.CampusId == campusId).ToList();
//                var num = "";
//                if (campusData.Count > 0)
//                {
//                    var lastGeneratedCampusRow = campusData.OrderBy(x => x.Id).ToList().LastOrDefault();
//                    PropertyInfo[] propertyInfo = lastGeneratedCampusRow.GetType().GetProperties();
//                    PropertyInfo numberProperty = propertyInfo.Where(x => x.Name == typeof(ObjectType).Name + "No")
//                        .FirstOrDefault();
//                    num = numberProperty.GetValue(lastGeneratedCampusRow).ToString();
//                }
//                string lastGeneratedCode = !string.IsNullOrEmpty(num) ? num.ToString() : "0";
//                no = await GetCode(lastGeneratedCode, CodeGenerateNameId, instituteId, campusId);
//            }
//            else
//            {
//                no = await GetCode("0", CodeGenerateNameId, instituteId, campusId);
//            }
//            return new CodeAndId { Id = id, No = no };
//        }
//        public static async Task<string> GetCode(string lastGeneratedCode, int CodeGenerateNameId, long instituteId, long campusId)
//        {
//            string code = "";
//            try
//            {
//                CodeGenerate codeGenerate = null;
//                //SQL server connection instance
//                GreenLeafServiceHelperDbContext greenLeafServiceHelperDbContext = new GreenLeafServiceHelperDbContext();
//                Repository<CodeGenerate> repository = new Repository<CodeGenerate>(greenLeafServiceHelperDbContext);
//                using (var transaction = new TransactionScope(TransactionScopeOption.Suppress, TransactionScopeAsyncFlowOption.Enabled))
//                {
//                    codeGenerate = await repository.FilterOneAsync(x => x.InstituteId == instituteId
//                        && (x.CampusId == campusId || x.CampusId == 0) && x.CodeGenerateNameId == CodeGenerateNameId
//                        && x.Status == (byte)Status.Active);
//                }
//                if (codeGenerate != null)
//                {
//                    string onlyNumberPortion = lastGeneratedCode;
//                    long nextNumber = 1;
//                    if (lastGeneratedCode != "0" && !IsCodeGenerateSettingChange(codeGenerate, lastGeneratedCode))
//                    {
//                        if (!string.IsNullOrEmpty(codeGenerate.CodePrefix))
//                        {
//                            onlyNumberPortion = Regex.Replace(onlyNumberPortion, "^" + codeGenerate.CodePrefix, "");
//                        }
//                        if (!string.IsNullOrEmpty(codeGenerate.CodeNumberSufix))
//                        {
//                            onlyNumberPortion = Regex.Replace(onlyNumberPortion, codeGenerate.CodeNumberSufix + "$", "");
//                        }
//                        nextNumber = Convert.ToInt64(onlyNumberPortion) + 1;
//                    }
//                    code = await CodeGenerateWithSetting(nextNumber, codeGenerate.CodeNumberTo, codeGenerate, repository);
//                }
//                else
//                {
//                    code = GetAutoCode(lastGeneratedCode);
//                }
//            }
//            catch (Exception e)
//            {

//            }
//            return code;
//        }
//        public async static Task<string> CodeGenerateWithSetting(long input, long codeNumberTo, CodeGenerate codeGenerate, Repository<CodeGenerate> repository)
//        {
//            if (input <= codeGenerate.CodeNumberTo)
//            {
//                return BuildCode(input, codeNumberTo, codeGenerate);
//            }
//            else if (codeGenerate.IsRandomPrefix != null && (bool)codeGenerate.IsRandomPrefix
//                && codeGenerate.CodePrefix != null)
//            {
//                char[] codePrefixLetters = codeGenerate.CodePrefix.ToCharArray();
//                for (int i = 0; i < codePrefixLetters.Length; i++)
//                {
//                    if (codePrefixLetters[i].ToString().ToLower() != "z" && Char.GetNumericValue(codePrefixLetters[i]) != 9)
//                    {
//                        char offset = codePrefixLetters[i];
//                        var currentLetter = (char)(offset + 1);
//                        codePrefixLetters[i] = currentLetter;
//                        codeGenerate.CodePrefix = new string(codePrefixLetters);
//                        await repository.UpdateAsync(codeGenerate);
//                        break;
//                    }
//                }
//                return BuildCode(1, codeNumberTo, codeGenerate);
//            }
//            else
//            {
//                return null;
//            }
//        }
//        public static string BuildCode(long input, long codeNumberTo, CodeGenerate codeGenerate)
//        {
//            int inputLength = input.ToString().Length;
//            int maxLenght = codeNumberTo.ToString().Length;
//            StringBuilder builder = new StringBuilder();
//            if (maxLenght > 0)
//            {
//                if (!string.IsNullOrEmpty(codeGenerate.CodePrefix))
//                {
//                    builder.Append(codeGenerate.CodePrefix);
//                }
//                for (int i = inputLength; i < maxLenght; i++)
//                {
//                    builder.Append("0");
//                }
//                builder.Append(input.ToString());
//                if (!string.IsNullOrEmpty(codeGenerate.CodeNumberSufix))
//                {
//                    builder.Append(codeGenerate.CodeNumberSufix);
//                }
//            }
//            return builder.ToString();
//        }
//        public static string GetAutoCode(string lastGeneratedCode)
//        {
//            int length = 12;
//            StringBuilder builder = new StringBuilder();
//            //builder.Append("GL-");
//            Random random = new Random();
//            for (int i = 0; i < length; i++)
//            {
//                int numToAppend = random.Next(0, 100);
//                if (numToAppend >= 65 && numToAppend <= 90)
//                {
//                    builder.Append((char)numToAppend);
//                }
//                else
//                {
//                    string value = numToAppend.ToString();
//                    value = value.Substring(value.Length - 1, 1);
//                    builder.Append(value);
//                }
//            }
//            return builder.ToString();
//        }
//        public static bool IsCodeGenerateSettingChange(CodeGenerate codeGenerate, string previousId)
//        {
//            var status = false;
//            bool codeSuffiex = true;
//            bool codePrefix = true;
//            if (!string.IsNullOrEmpty(codeGenerate.CodePrefix))
//            {
//                codePrefix = Regex.IsMatch(previousId, "^" + codeGenerate.CodePrefix);
//            }
//            else if (string.IsNullOrEmpty(codeGenerate.CodePrefix))
//            {
//                codePrefix = !Regex.IsMatch(previousId, @"[a-zA-Z]+\d");
//            }
//            if (!string.IsNullOrEmpty(codeGenerate.CodeNumberSufix))
//            {
//                codeSuffiex = Regex.IsMatch(previousId, codeGenerate.CodeNumberSufix + "$");
//            }
//            else if (string.IsNullOrEmpty(codeGenerate.CodeNumberSufix))
//            {
//                codeSuffiex = !Regex.IsMatch(previousId, @"\d[a-zA-Z]+");
//            }
//            if (!codeSuffiex || !codePrefix)
//            {
//                status = true;
//            }
//            return status;
//        }
//    }
//}
