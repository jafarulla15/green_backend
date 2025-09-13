using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
    public class AppModule
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<AppForm> AppForms { get; set; }
    }
    public class AppForm
    {
        public int Id { get; set; }
        public int AppModuleId { get; set; }
        public string Name { get; set; }
        public bool IsChecked { get; set; }
        public List<AppFormAction> AppFormActions { get; set; }
    }
    public class AppFormAction
    {
        public int Id { get; set; }
        public bool IsChecked { get; set; }
        public int AppFormId { get; set; }
        public string Name { get; set; }
    }
}
