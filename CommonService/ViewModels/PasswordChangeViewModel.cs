using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class PasswordChangeViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Url { get; set; }
    }
}
