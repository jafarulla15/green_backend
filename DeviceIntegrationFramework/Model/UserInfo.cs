namespace BioMetrixCore
{
    public class UserInfo
    {
        public string BiometricUserNo { get; set; }
        public int MachineNumber { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public string Password { get; set; }
        public int FingerIndex { get; set; }
        public string TmpData { get; set; }
        public byte Privelage { get; set; }
        public bool Enabled { get; set; }
        public byte Status { get; set; }
    }
}
