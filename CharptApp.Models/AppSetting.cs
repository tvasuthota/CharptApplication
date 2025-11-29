using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CharptApp
{
    public class AppSetting
    {
        public string? ConnectionString { get; set; }
        public string? SigningKey { get; set; }
        public string? EncryptingKey { get; set; }
        public string? TokenexpireInHrs { get; set; }
        public string? SecretKey { get; set; }
        public string? Issuer { get; set; }
        public string? Audience { get; set; }
    }
    public class UserValidationResponse
    {
        public bool Isvalid { get; set; }

        public string? JsonData { get; set; }

        public DateTime TokenExpire { get; set; }
    }
    public class UserValidationRequest
    {
        public string? DeviceId { get; set; }

        public string? SecretKey { get; set; }

        public string? TokenData { get; set; }
    }
    public class UserPassWordRequest
    {
        public Guid? VendorID { get; set; }
        public string? UserID { get; set; }
        public string? PINValue { get; set; }
        public string? Password { get; set; }
    }
    public class JWTResponse
    {
        public string? TokenString { get; set; }
        public int Status { get; set; }
    }
    public class JWTRequest
    {
        public int ExpireSeconds { get; set; }   // 60*60*60=5 days  
        public string? TokenData { get; set; }
    }
    public interface IJWTModel
    {
        Claim[] Claims { get; set; }
        int ExpireMinutes { get; set; }
    }

    public class JWTModel : IJWTModel
    {
        public int ExpireMinutes { get; set; } = 10080; // 7 days.
        public Claim[] Claims { get; set; }
    }
}
