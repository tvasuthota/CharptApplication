using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharptApp.Models
{
    public class Users
    {
        public int? UserID { get; set; }
        public string? FirstName { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; } = "";
        public string? MobileNumber { get; set; } = "";
        public short? UserTypeID { get; set; } = 0;
    }
}
