//using Common.EntityModels;
//using Common.Models;
//using Common.MongoDbModels;
//using Common.Repository;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CommonBLL
//{
//    public class ClassRollGenerator
//    {
//        public async static Task<string> GenerateClassRoll(long academicYearId, long classSettingId, UserAuthorization token)
//        {
//            string rollNo = null;
//            if (academicYearId > 0 && classSettingId > 0)
//            {
//                //SQL server connection instance
//                MERPDbContext mERPDbContext = new MERPDbContext();
//                //MongoDb connection instance
//                //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
//                Repository<Student> repository = new Repository<Student>(mERPDbContext);

//                List<Student> students = await repository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
//                && x.AcademicYearId == academicYearId && x.ClassSettingId == classSettingId);
//                if (students.Count > 0)
//                    rollNo = (students.Max(x => Convert.ToInt32(x.ClassRoll)) + 1).ToString();
//                else
//                    rollNo = 1.ToString();
//            }
//            return rollNo;
//        }
//    }
//}
