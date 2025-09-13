using System;

namespace Common.ViewModels
{
    public class BusinessRelativeViewModel
    {
        public long? Id { get; set; }
        public long? OrganizationId { get; set; }
        public long? ShopId { get; set; }
        public string BusinessRelativeNo { get; set; }
        public string Name { get; set; }
        public int RelationshipId { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public byte? Status { get; set; }
    }
    public class BusinessRelativeDetailsViewModel : BusinessRelativeViewModel
    {
        public string RelationshipName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
    }
}
