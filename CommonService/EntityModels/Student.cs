using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class Student : BaseModel
    {
        public string ApplicantNo { get; set; }
        public string StudentNo { get; set; }
        public string ApplyingInfo { get; set; }
        //for filter data in list
        public long AcademicYearId { get; set; }
        public long ClassSettingId { get; set; }
        public string ClassRoll { get; set; }
        public string StudentName { get; set; }
        public string BasicInfo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string GardianInfo { get; set; }
        public string EducationalQualification { get; set; }
        public string ExtraQualification { get; set; }
        public string Address { get; set; }
        public DateTime LatestStudentDate { get; set; }
        public string StudentHistory { get; set; }
        public byte Status { get; set; }
        [NotMapped]
        public StudentBasicInfoJson ObjBasicInfo
        {
            get
            {
                if (BasicInfo != null)
                    return JsonConvert.DeserializeObject<StudentBasicInfoJson>(BasicInfo);
                else
                    return new StudentBasicInfoJson();
            }
            set => BasicInfo = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public List<StudentPrevEduQualJson> ObjEducationalQualification
        {
            get
            {
                if (EducationalQualification != null)
                    return JsonConvert.DeserializeObject<List<StudentPrevEduQualJson>>(EducationalQualification);
                else
                    return new List<StudentPrevEduQualJson>();
            }
            set => EducationalQualification = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public StudentAddressJson ObjAddress
        {
            get
            {
                if (Address != null)
                    return JsonConvert.DeserializeObject<StudentAddressJson>(Address);
                else
                    return new StudentAddressJson();
            }
            set => Address = JsonConvert.SerializeObject(value);
        }
    }
}

