using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace POAALRequests.Models
{
    public class ValidateUserRequest
    {
        public string ApplicationKey { get; set; }
        public int DomainId { get; set; }           // or string if the API returns it as text
        public string Otp { get; set; }
        public DateTime ExpiresAtUtc { get; set; }  // ISO 8601 is fine for DateTime
        public int TtlSeconds { get; set; }
    }

    public class ValidateUserResponse
    {
        public bool IsValid { get; set; }      
        public string Message { get; set; }

    }



}