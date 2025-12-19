using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharptApp
{
    public class MSTCountry
    {
        public short CountryID { get; set; }
        public string? Country { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryPhoneExt { get; set; }
        public string? Alpha3Code { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int CreatedBy { get; set; }
    }
    public class MSTState
    {
        public short StateID { get; set; }
        public string State { get; set; }
        public short CountryID { get; set; }
        public string? Description { get; set; }
    }
}
