using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace CharptApp
{
    public class GlobalConstants
    {
        public static readonly JsonSerializerOptions JsonSerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true
        };
        public const int DBErrorCode = 50000;
        #region Countries
        public const string GetCountries = "SELECT * FROM dbo.MST_Country WHERE ISACTIVE=1";
        public const string GetCountriesByID = "SELECT * FROM dbo.MST_Country WHERE ISACTIVE=1 AND CountryID=@P0";
        public const string AddCountry = "INSERT INTO MST_Country(Country,CountryCode,Alpha3Code,CountryPhoneExt,CreatedBy,CreatedOn)VALUES(@P1,@P2,@P3,@P4,@P5,@P6)";
        public const string UpdateCountry = "UPDATE MST_Country SET Country=@P1,CountryCode=@P2,Alpha3Code=@P3,CountryPhoneExt=@P4,LastUpdatedBy=@P5,LastUpdatedOn=@P6 WHERE CountryID=@P0";
        #endregion
        #region Users
        public const string GetLoginUsers = "SELECT UserID,FirstName,UserName,UserEmail,MobileNumber,UserTypeID from Users where (UserName=@P0 OR  MobileNumber=@P0) AND Password=@P1 AND IsActive=1 ";
        #endregion
        #region State
        public const string GetState = "SELECT * FROM dbo.MST_State WHERE ISACTIVE=1 AND CountryID=@P0";
        #endregion
    }
}
