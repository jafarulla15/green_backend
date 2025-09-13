using Common.EntityModels;
using Common.Models;
using Common.ViewModels;
using CommonService.Functions;
using Newtonsoft.Json;
using System.Dynamic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace CommonBLL
{
    public static class HistoryDetector
    {
        public static (ObjectType, string) DetectChangesOnRowAction<ObjectType>(string actionName, ObjectType newObject, UserAuthorization token,
            [Optional] string actionReason)
            where ObjectType : PrimaryKeyModel
        {
            var expandoObj = new Dictionary<string, Object>();
            actionName = GetActionNameInPassedForm(actionName);
            expandoObj[actionName + "By"] = token.UserID;
            expandoObj[actionName + "Date"] = DateTime.UtcNow;
            if (actionName.ToLower() == "rejected")
            {
                expandoObj["RejectReason"] = actionReason;
            }
            else if (actionName.ToLower() == "terminated")
            {
                expandoObj["TerminateReason"] = actionReason;
            }
            else if (actionName.ToLower() == "suspended")
            {
                expandoObj["SuspendReason"] = actionReason;
            }
            else if (actionName.ToLower() == "expelled")
            {
                expandoObj["ExpelledReason"] = actionReason;
            }
            else if (actionName.ToLower() == "transfered")
            {
                expandoObj["TransferedReason"] = actionReason;
            }
            if (newObject["ActionHistory"] != null)
            {
                ActionHistory rowActionHistory = JsonConvert.DeserializeObject<ActionHistory>((string)newObject["ActionHistory"]);
                expandoObj = GetActionHistoryIfPropertyHasValue(rowActionHistory, expandoObj);
            }
            newObject["ActionHistory"] = JsonConvert.SerializeObject(expandoObj);
            return (newObject, actionName);
        }

        public static ObjectType ObjectChangeDetector<ObjectType>(ObjectType oldObject, ObjectType newObject, UserAuthorization token,
            out bool result, [Optional] AuditLog auditLog) where ObjectType : BaseModel
        {
            PropertyInfo[] propertyInfos = GetPropertyInfos(newObject);
            result = false;
            bool newOne = false;
            List<UpdateHistory> updateHistories = new List<UpdateHistory>();
            UpdateHistory updateHistory = null;
            List<string> updatedColumnName = new List<string>();

            if (newObject.UpdatedHistory != null)
            {
                updateHistories = JsonConvert.DeserializeObject<List<UpdateHistory>>(newObject.UpdatedHistory);
                updateHistory = updateHistories.FirstOrDefault(x => x.UpdatedBy == token.UserID);
            }

            if (updateHistory == null)
            {

                updateHistory = new UpdateHistory()
                {
                    UpdatedBy = token.UserID
                };
                newOne = true;
            }
            foreach (PropertyInfo propertyInfo in propertyInfos)
            {
                var oldValue = (IComparable)propertyInfo.GetValue(oldObject);
                var newValue = (IComparable)propertyInfo.GetValue(newObject);
                if (!Equals(oldValue, newValue))
                {
                    if (!result)
                        result = true;
                    ChangesOfUpdate changesOfUpdate = new ChangesOfUpdate
                    {
                        UpdatedDate = DateTime.UtcNow,
                        PropertyName = propertyInfo.Name,
                        OldValue = oldValue,
                        NewValue = newValue
                    };
                    updatedColumnName.Add(propertyInfo.Name);
                    updateHistory.Changes.Add(changesOfUpdate);
                }
            }
            if (auditLog != null && updatedColumnName.Count > 0)
                auditLog.Action = typeof(ObjectType).Name + ":Update " + JsonConvert.SerializeObject(updatedColumnName);
            if (newOne && updateHistory.Changes.Count > 0)
                updateHistories.Add(updateHistory);
            if (updateHistories.Count > 0)
                newObject.UpdatedHistory = JsonConvert.SerializeObject(updateHistories);
            return newObject;
        }
        public static Dictionary<string, Object> GetActionHistoryIfPropertyHasValue(ActionHistory rowActionHistory, Dictionary<string, Object> expandoObj)
        {
            PropertyInfo[] propertyInfos = rowActionHistory.GetType().GetProperties();
            foreach (PropertyInfo propertyInfo in propertyInfos)
            {
                var propertyValue = propertyInfo.GetValue(rowActionHistory);
                if (propertyValue != null)
                {
                    expandoObj[propertyInfo.Name] = propertyValue;
                }
            }
            return expandoObj;
        }
        public static ObjectType CloneObject<ObjectType>(object oldObject)
        {
            if (oldObject != null)
            {
                PropertyInfo[] propertyInfos = GetPropertyInfos(oldObject);

                var expandoObj = new ExpandoObject() as IDictionary<string, Object>;

                foreach (PropertyInfo propertyInfo in propertyInfos)
                {
                    var propertyValue = propertyInfo.GetValue(oldObject);
                    expandoObj[propertyInfo.Name] = propertyValue;
                }
                return (ObjectType)JsonConvert.DeserializeObject(JsonConvert.SerializeObject(expandoObj), typeof(ObjectType));
            }
            return (ObjectType)oldObject;
        }
        public static PropertyInfo[] GetPropertyInfos(object @object)
        {
            string[] propertiesToSkip = new string[] { "Status", "ActionHistory", "UpdatedHistory" };
            return @object.GetType().GetProperties().Where(x => x.PropertyType != typeof(object)
                && !propertiesToSkip.Contains(x.Name) && x.CustomAttributes.FirstOrDefault(y => y.AttributeType.Name
                == "NotMappedAttribute") == null).ToArray();
        }
        public static string GetActionNameInPassedForm(string actionName)
        {
            string lastLetterOfAction = actionName.Substring(actionName.Length - 1, 1);
            char[] lastTwoLetterOfAction = actionName.Substring(actionName.Length - 2, 2).ToCharArray();
            string[] letterToBeDouble = new string[] { "l" };
            if (actionName.ToLower() == "sent" || actionName.ToLower() == "student")
                return actionName;
            else if (actionName.ToLower() == "submit")
                actionName += "ted";
            else if (letterToBeDouble.Contains(lastLetterOfAction) && lastTwoLetterOfAction[0].ToString() != lastLetterOfAction)
                actionName += $"{lastLetterOfAction}ed";
            else if (lastLetterOfAction == "e")
                actionName += "d";
            else
                actionName += "ed";
            return actionName;
        }
        public static long?[] GetActionPerformer(string actionHistory)
        {
            ActionHistory history = JsonConvert.DeserializeObject<ActionHistory>(actionHistory);
            return new long?[]
            {
                history.CreatedBy,
                history.RequestedBy,
                history.SubmittedBy,
                history.CancelledBy,
                history.ForwardedBy,
                history.AuditedBy,
                history.ApprovedBy,
                history.RejectedBy,
                history.PublishedBy
            };
        }
        public async static Task<string> GetHistory(string actionHistory, string accessToken)
        {

            List<UserViewModel> lstUsers = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

            ActionHistory history = JsonConvert.DeserializeObject<ActionHistory>(actionHistory);
            string historyToReturn = "";
            bool isCommaSeperate = false;
            PropertyInfo[] propertyInfos = history.GetType().GetProperties();
            for (int i = 0; i < propertyInfos.Length; i++)
            {
                var propertyValue = propertyInfos[i].GetValue(history);

                if (propertyValue != null)
                {
                    isCommaSeperate = false;
                    string propertyName = propertyInfos[i].Name;
                    string str = "";
                    string lst2Letter = propertyName.Substring(propertyName.Length - 2, 2);
                    if (lst2Letter.ToLower() == "by")
                    {
                        if ((long)propertyValue > 0)
                        {
                            isCommaSeperate = i > 0 && !string.IsNullOrEmpty(historyToReturn);
                            //str += AppHelper.SplitCamelCase(propertyName) + ": " + userRepository.Get((long)propertyValue).FullName;
                            str += AppHelper.SplitCamelCase(propertyName) + ": " + lstUsers.Find(x => x.UserId == (long)propertyValue).FullName;
                        }
                    }
                    else if (lst2Letter.ToLower() == "te")
                    {
                        if ((DateTime)propertyValue > new DateTime(01, 01, 01))
                            str += " on " + Formater.FormatDateTimeddMMyyyyHHMMSSmm((DateTime)propertyValue);
                    }
                    else if (lst2Letter.ToLower() == "on")
                    {
                        str += " for " + propertyValue;
                    }
                    historyToReturn += (isCommaSeperate ? ", " : "") + str;
                }
            }
            return historyToReturn;
        }
    }
}
