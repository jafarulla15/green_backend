using Common.EntityModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ViewModels
{
    public class GetStudentDetailsDataViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string AcademicYearName { get; set; }
        public List<MonthlyIncome> MonthlyIncomes { get; set; }
        public List<Country> Countries { get; set; }
        public List<District> Districts { get; set; }
        public List<DistrictUpazila> Upazilas { get; set; }
        public List<DistrictPostOffice> PostOffices { get; set; }
        public List<Profession> Professions { get; set; }
        public List<EducationBoard> EducationBoards { get; set; }
        public List<RelationShip> RelationShip { get; set; }
    }
}
