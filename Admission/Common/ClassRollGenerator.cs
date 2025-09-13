using Admission.Models;
using Admission.Repository;
using Common.EntityModels;
using Common.Models;

namespace CommonBLL
{
    public class ClassRollGenerator
    {
        public async static Task<string> GenerateClassRoll(long academicYearId, long classSettingId, UserAuthorization token)
        {
            string rollNo = null;
            if (academicYearId > 0 && classSettingId > 0)
            {
                AdmissionDbContext dbContext = new AdmissionDbContext();
                Repository<Student> repository = new Repository<Student>(dbContext);

                List<Student> students = await repository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                && x.AcademicYearId == academicYearId && x.ClassSettingId == classSettingId);
                if (students.Count > 0)
                    rollNo = (students.Max(x => Convert.ToInt32(x.ClassRoll)) + 1).ToString();
                else
                    rollNo = 1.ToString();
            }
            return rollNo;
        }
    }
}
