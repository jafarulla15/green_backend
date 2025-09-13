using Common.EntityModels;
using Education.Models;
using Education.Repository;

namespace CommonBLL
{
    public class AppDataBLL
    {
        //this class should be used to insert all common and constant data in database that need to our application
        public async static void SeedData()
        {
            try
            {
                //SQL server connection instance
                EducationDbContext dbContext = new EducationDbContext();
                Repository<Fees> feeRepository = new Repository<Fees>(dbContext);
                IEnumerable<Fees> existingFees = await feeRepository.GetAsync();
                if (existingFees.Count() == 0)
                {
                    List<Fees> fees = new List<Fees>
                        {
                            new Fees{ Id = 1, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}", CampusId = 0, InstituteId = 0,
                                FeeName = "Application Fee", Status = 1},
                            new Fees{ Id = 2, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}", CampusId = 0, InstituteId = 0,
                                FeeName = "Admission Test Fee", Status = 1},
                            new Fees{ Id = 3, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}", CampusId = 0, InstituteId = 0,
                                FeeName = "Admission Fee", Status = 1},
                            new Fees{ Id = 4, ActionHistory = "{\"CreatedBy\":1,\"CreatedDate\": \"" + DateTime.UtcNow.ToString() + "\"}", CampusId = 0, InstituteId = 0,
                                FeeName = "Session Fee", Status = 1}
                        };
                    await feeRepository.AddRangeAsync(fees);
                }
            }
            //}
            catch (Exception e)
            {

            }
        }
    }
}
