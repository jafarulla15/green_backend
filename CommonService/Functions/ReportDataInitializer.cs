using System;
using System.Reflection;
using System.Threading.Tasks;

namespace CommonBLL
{
    public class ReportDataInitializer
    {
        public static async Task<string> InitializeData(object data, string html)
        {
            PropertyInfo[] propertyInfo = data.GetType().GetProperties();
            foreach (var item in propertyInfo)
            {
                if (item.PropertyType.IsClass && item.PropertyType != typeof(string))
                {
                    Type type = item.PropertyType;
                    PropertyInfo[] nestedPropertyInfo = item.PropertyType.GetProperties();
                    var nestedPropertyValue = item.GetValue(data);
                    foreach (var nestedItem in nestedPropertyInfo)
                    {
                        string replaceableString = '(' + nestedItem.Name + ')';
                        if (html.Contains(replaceableString))
                        {
                            var val = nestedItem.GetValue(nestedPropertyValue);
                            html = html.Replace(replaceableString,
                                val == null ? "N/A" : val.ToString());
                        }
                    }
                }
                else
                {
                    string replaceableString = '(' + item.Name + ')';
                    if (html.Contains(replaceableString))
                    {
                        var val = item.GetValue(data);
                        html = html.Replace(replaceableString,
                            val == null ? "N/A" : val.ToString());
                    }
                }
            }
            return html;
        }
    }
}
