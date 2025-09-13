using System;
namespace Common.ViewModels
{
    public class FeedBackViewModel
    {
        public long Id { get; set; }
        public long OrganizationId { get; set; }
        public long ShopId { get; set; }
        public string FeedBackNo { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public byte? Status { get; set; }
    }
}
