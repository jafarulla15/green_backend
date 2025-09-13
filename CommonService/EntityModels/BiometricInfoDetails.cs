using Common.Models;

namespace Common.EntityModels
{
    public class BiometricInfoDetails : PrimaryKeyModel
    {
        public long BiometricInfoId { get; set; }
        public byte FingerIndex { get; set; }
        public string TempData { get; set; }
    }
}
