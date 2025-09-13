using GreenLeafServiceHelper.ViewModels;

namespace CommonBLL
{
    public class MessageSettingDataStructure
    {

        public static List<MessageSettingData> GetMessageSettingDataStructure()
        {
            List<MessageSettingData> messageSettingDataStructures = new List<MessageSettingData>()
            {
                new MessageSettingData
                {
                    TableName = "Applicant",
                    ActionNames = new List<ValueAndId>()
                    {
                        new ValueAndId{Id = 1, Name = "On Approve" },
                        new ValueAndId{Id = 2, Name = "On Submit" },
                        new ValueAndId{Id = 3, Name = "On Reject" },
                        new ValueAndId{Id = 4, Name = "On Admission Test Result" }
                    },
                    Mobiles = new List<PropertyValue>()
                    {
                        new PropertyValue(){ NameToShow = "Applicant Mobile", PropertyName = "MobileNo" },
                        new PropertyValue(){ NameToShow = "Father's Mobile", PropertyName = "BasicInfo:FatherMobileNo" },
                        new PropertyValue(){ NameToShow = "Mother's Moblie", PropertyName = "BasicInfo:MotherMobileNo" },
                        new PropertyValue(){ NameToShow = "Gurdian Mobile", PropertyName = "GardianInfo:MobileNo" }
                    }
                },
                //new MessageSettingData
                //{
                //    TableName = "Admission Test",
                //    ActionNames = new List<ValueAndId>()
                //    {
                //        new ValueAndId{Id = 1, Name = "On Approve" },
                //        new ValueAndId{Id = 2, Name = "On Submit" },
                //        new ValueAndId{Id = 3, Name = "On Reject" },
                //        new ValueAndId{Id = 4, Name = "On Admission Test Result" }
                //    },
                //    Mobiles = new List<PropertyValue>()
                //    {
                //        new PropertyValue(){ NameToShow = "Applicant Mobile", PropertyName = "MobileNo" },
                //        new PropertyValue(){ NameToShow = "Father's Mobile", PropertyName = "BasicInfo:FatherMobileNo" },
                //        new PropertyValue(){ NameToShow = "Mother's Moblie", PropertyName = "BasicInfo:MotherMobileNo" },
                //        new PropertyValue(){ NameToShow = "Gurdian Mobile", PropertyName = "GardianInfo:MobileNo" }
                //    }
                //},
                new MessageSettingData
                {
                    TableName = "Student",
                    ActionNames = new List<ValueAndId>()
                    {
                        new ValueAndId{Id = 5, Name = "On Import" },
                        new ValueAndId{Id = 6, Name = "On Student" },
                        new ValueAndId{Id = 7, Name = "On Reject" },
                        new ValueAndId{Id = 8, Name = "On Pass" },
                        new ValueAndId{Id = 9, Name = "On Expel" },
                        new ValueAndId{Id = 10, Name = "On Terminate" },
                        new ValueAndId{Id = 11, Name = "On Transfer" },
                        new ValueAndId{Id = 12, Name = "On Fee Payable" },
                        new ValueAndId{Id = 13, Name = "On Fee Collection" },
                        new ValueAndId{Id = 14, Name = "On Add in Dining Boarder" },
                        new ValueAndId{Id = 15, Name = "On Allowcate Donation" },
                        new ValueAndId{Id = 16, Name = "On Distribute Donation" },
                        new ValueAndId{Id = 17, Name = "On Dining Bill Collection" },
                        new ValueAndId{Id = 18, Name = "On Dining Bill Generate" },
                        new ValueAndId{Id = 19, Name = "On Bio-Metric Attendance" },
                        new ValueAndId{Id = 20, Name = "On Class Attendance" }
                    },
                    Mobiles = new List<PropertyValue>()
                    {
                        new PropertyValue(){ NameToShow = "Student Mobile", PropertyName = "MobileNo" },
                        new PropertyValue(){ NameToShow = "Father's Mobile", PropertyName = "StudentBasicInfo>FatherMobileNo" },
                        new PropertyValue(){ NameToShow = "Mother's Moblie", PropertyName = "StudentBasicInfo>MothersMobileNo" },
                        new PropertyValue(){ NameToShow = "Gurdian Mobile", PropertyName = "StudentGurdianDetails>MobileNo" }
                    }
                },
                new MessageSettingData
                {
                    TableName = "Employee",
                    ActionNames = new List<ValueAndId>()
                    {
                        new ValueAndId{Id = 21, Name = "On Add in Dining Boarder" },
                        new ValueAndId{Id = 22, Name = "On Dining Bill Collection" },
                        new ValueAndId{Id = 23, Name = "On Dining Bill Generate" }
                    },
                    Mobiles = new List<PropertyValue>()
                    {
                        new PropertyValue(){ NameToShow = "Employee Mobile", PropertyName = "MobileNo" }
                    }
                },
                //new MessageSettingData
                //{
                //    TableName = "User",
                //    ActionNames = new List<string>(){ "On User Create Request", "On Login OTP", "On Complete User Account",
                //    "On Voucher Audit", "On Vhoucher Reject", "On Voucher Approved", "On Internal Transfer" },
                //    Mobiles = new List<PropertyValue>()
                //    {
                //        new PropertyValue(){ NameToShow = "Applicant Mobile", PropertyName = "MobileNo" },
                //        new PropertyValue(){ NameToShow = "Father's Mobile", PropertyName = "BasicInfo:FatherMobileNo" },
                //        new PropertyValue(){ NameToShow = "Mother's Moblie", PropertyName = "BasicInfo:MothersMobileNo" },
                //        new PropertyValue(){ NameToShow = "Gurdian Mobile", PropertyName = "GardianInfo:MobileNo" }
                //    }
                //},
                new MessageSettingData
                {
                    TableName = "External Dining Boarder",
                    ActionNames = new List<ValueAndId>()
                    {
                        new ValueAndId{Id = 24, Name = "On Add in Dining Boarder" },
                        new ValueAndId{Id = 25, Name = "On Dining Bill Collection" },
                        new ValueAndId{Id = 26, Name = "On Dining Bill Generate" }
                    },
                    Mobiles = new List<PropertyValue>()
                    {
                        new PropertyValue(){ NameToShow = "Dining Boarder Mobile", PropertyName = "MobileNo" }
                    }
                },
                //new MessageSettingData
                //{
                //    TableName = "Survice Provider",
                //    ActionNames = new List<string>(){ "On Approve", "On Submit", "On Rejecte" },
                //    Mobiles = new List<PropertyValue>()
                //    {
                //        new PropertyValue(){ NameToShow = "Applicant Mobile", PropertyName = "MobileNo" },
                //        new PropertyValue(){ NameToShow = "Father's Mobile", PropertyName = "BasicInfo:FatherMobileNo" },
                //        new PropertyValue(){ NameToShow = "Mother's Moblie", PropertyName = "BasicInfo:MothersMobileNo" },
                //        new PropertyValue(){ NameToShow = "Gurdian Mobile", PropertyName = "GardianInfo:MobileNo" }
                //    }
                //},
                //new MessageSettingData
                //{
                //    TableName = "External Person",
                //    ActionNames = new List<string>(){ "On Approve", "On Submit", "On Rejecte" },
                //    Mobiles = new List<PropertyValue>()
                //    {
                //        new PropertyValue(){ NameToShow = "Applicant Mobile", PropertyName = "MobileNo" },
                //        new PropertyValue(){ NameToShow = "Father's Mobile", PropertyName = "BasicInfo:FatherMobileNo" },
                //        new PropertyValue(){ NameToShow = "Mother's Moblie", PropertyName = "BasicInfo:MothersMobileNo" },
                //        new PropertyValue(){ NameToShow = "Gurdian Mobile", PropertyName = "GardianInfo:MobileNo" }
                //    }
                //},
                //new MessageSettingData
                //{
                //    TableName = "Supplier Company",
                //    ActionNames = new List<string>(){ "On Approve", "On Submit", "On Rejecte" },
                //    Mobiles = new List<PropertyValue>()
                //    {
                //        new PropertyValue(){ NameToShow = "Applicant Mobile", PropertyName = "MobileNo" },
                //        new PropertyValue(){ NameToShow = "Father's Mobile", PropertyName = "BasicInfo:FatherMobileNo" },
                //        new PropertyValue(){ NameToShow = "Mother's Moblie", PropertyName = "BasicInfo:MothersMobileNo" },
                //        new PropertyValue(){ NameToShow = "Gurdian Mobile", PropertyName = "GardianInfo:MobileNo" }
                //    }
                //},
                new MessageSettingData
                {
                    TableName = "Instant Message",
                    ActionNames = new List<ValueAndId>()
                    {
                        new ValueAndId{Id = 27, Name = "On Send Instant Message" },
                    },
                    Mobiles = new List<PropertyValue>()
                    {
                        new PropertyValue(){ NameToShow = "Send Instant Mobile Message", PropertyName = "MobileNo" }
                    }
                },
            };

            return messageSettingDataStructures;
        }
    }
    public class MessageSettingData
    {
        public string TableName { get; set; }
        public List<ValueAndId> ActionNames { get; set; }
        public List<PropertyValue> Mobiles { get; set; }
    }
}
