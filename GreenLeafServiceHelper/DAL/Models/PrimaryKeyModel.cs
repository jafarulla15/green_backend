using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace GreenLeafServiceHelper.Models
{
    public class PrimaryKeyModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long Id { get; set; }

        [NotMapped]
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
                        if (propertyInfo.PropertyType == typeof(string) || propertyInfo.PropertyType == typeof(DateTime?))
                        {
                            return null;
                        }
                        return Convert.ToInt64(0);
                    }
                    return value;
                }
                return null;
            }
            set
            {
                PropertyInfo propertyInfo = this.GetType().GetProperties().FirstOrDefault(x => x.Name == propertyName);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(this, value);
                }
            }
        }
    }
}
