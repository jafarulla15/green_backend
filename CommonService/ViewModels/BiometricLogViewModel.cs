using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class BiometricLogViewModel : BaseViewModel
    {
        public string BiometricLogNo { get; set; }
        public string BiometricDeviceId { get; set; }
        public long AttendentId { get; set; }
        public DateTime LogDateTime { get; set; }
        public byte BiometricType { get; set; }
    }
    public class BiometricLogDetailsViewModel: BiometricLogViewModel
    {
        public string DeviceName { get; set; }
        public string DateString { get; set; }
        public string AttendentName { get; set; }
        public string BiometricTypeString { get; set; }
    }
}
