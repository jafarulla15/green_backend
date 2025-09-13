using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class EducationBoard : BaseModel
    {
        public string EducationBoardNo { get; set; }
        public string BoardUniversityName { get; set; }
        public byte BoardOrUniversityType { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
        
    }
}
