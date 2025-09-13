using System.Reflection;

namespace GreenLeafServiceHelper.ViewModels
{
    public class BaseViewModel
    {
        public long? Id { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public byte? Status { get; set; }
        public string ActionName { get; set; }
        public string ActionHistory { get; set; }
        public long?[] Actions { get; set; }
        public object this[string propertyName]
        {
            get
            {
                PropertyInfo propertyInfo = this.GetType().GetProperties().FirstOrDefault(x => x.Name == propertyName);
                if (propertyInfo != null)
                {
                    var value = propertyInfo.GetValue(this);
                    if (value == null)
                    {
                        if (propertyInfo.PropertyType == typeof(string))
                        {
                            return null;
                        }
                        return Convert.ToInt64(0);
                    }
                    return value;
                }
                return null;
            }
        }
    }
}
