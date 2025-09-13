using System;
using System.Collections.Generic;
using System.Text;

namespace CommonBLL
{
    public class Messages
    {
        public void GetMessages()
        {
            List<Message> messages = new List<Message>
            {
                //new Message{ Id = 1, Msg = "Dear " + applicant.ApplicantsName + ",\n" +
                //        "Your application for class " + className.Name + " has been submitted successfully with id " + applicant.ApplicantNo +
                //        " & fee " + feeCollection.Amount + " has been received\n" +
                //        "-" + institute.InstituteName   }
            };
        }
    }
    public class Message
    {
        public int Id { get; set; }
        public string Msg { get; set; }
    }
}
