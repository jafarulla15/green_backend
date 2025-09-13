using System;
using System.Collections.Generic;
using System.Text;

namespace GreenLeafServiceHelper.Attributes
{
    public class JsonDataAttribute : Attribute
    {
        public List<JsonDataOptions> Types = new List<JsonDataOptions>();

        public JsonDataAttribute(params string[] types)
        {
            foreach (var type in types)
            {
                string[] split = type.Split(':');
                Type propType = Type.GetType($"MERP.EntityFramworkDAL.EntityModels.{split[1]}, MERP.EntityFramworkDAL");
                Types.Add(new JsonDataOptions() 
                {
                    IsJsonArray = Convert.ToBoolean(split[0]),
                    JsonColumnName = split[2],
                    ReferenceType = propType,
                    FieldName = split.Length > 3? split[3]: null
                });
            }
        }
    }
    public class JsonDataOptions
    {
        public bool IsJsonArray { get; set; }
        public Type ReferenceType { get; set; }
        public string JsonColumnName { get; set; }
        public string FieldName { get; set; }
    }
}
