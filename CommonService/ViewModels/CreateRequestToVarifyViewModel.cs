using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class CreateRequestToVarifyViewModel: BaseViewModel
    {
        public string UserCreateRequestNo { get; set; }
        public string PersonName { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public DateTime CodeGenerateDate { get; set; }
        public bool IsVerified { get; set; }
        public bool IsExpired { get; set; }
        public string Password { get; set; }
        public string PersonTypeName { get; set; }
        public long UserAccessRightTypeId { get; set; }
    }
}
