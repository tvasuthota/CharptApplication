using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharptApp
{
    public interface IAdminRepository
    {
        #region Country
        Task<APIResponse> GetCounties();
        Task<APIResponse> GetCountiesByID(int CountryID);
        Task<APIResponse> AddorUpdateCountry(MSTCountry obj);
        #endregion
        #region UserLogin
        Task<APIResponse> GetLoginUser(string username, string password);
        #endregion
        #region State
        Task<APIResponse> GetState(int countryID);
        #endregion
    }
}
