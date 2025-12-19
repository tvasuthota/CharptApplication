using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CharptApp.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private IAdminServices _services;
        public AdminController(IAdminServices services)
        {
            _services = services;
        }
        #region Countries
        [Authorize]
        [HttpGet("getcountris")]
        public async Task<APIResponse> GetCountries()
        {
            return (await _services.GetCountries());
        }
        [HttpGet("getcountrybyid")]
        public async Task<APIResponse> GetCountiesByID(int CountryID)
        {
            return await _services.GetCountiesByID(CountryID);
        }
        [HttpPost("addupdatecountry")]
        public async Task<APIResponse> AddorUpdateCountry(MSTCountry obj)
        {
            return await _services.AddorUpdateCountry(obj);
        }
        #endregion
        #region LoginUser
        [AllowAnonymous]
        [HttpGet("getloginuser")]
        public async Task<APIResponse> GetLoginUser(string username, string password)
        {
            return await _services.GetLoginUser(username, password.Trim());
        }
        #endregion
        #region State
        [HttpGet("getstate")]
        public async Task<APIResponse> GetState(int countryID)
        {
            return await _services.GetState(countryID);
        }
        #endregion
    }
}
