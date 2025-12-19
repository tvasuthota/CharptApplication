using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CharptApp.Infra;
using CharptApp.Models;

namespace CharptApp
{
    public class AdminServices : IAdminServices
    {
        public IAdminRepository _adminRepository;
        private JWTService _jwtService;
        public AdminServices(IAdminRepository adminRepository, JWTService jwtService)
        {
            _adminRepository = adminRepository;
            _jwtService = jwtService;
        }
        public async Task<APIResponse> GetCountries()
        {
            return await _adminRepository.GetCounties();
        }

        public async Task<APIResponse> GetCountiesByID(int CountryID)
        {
            return await _adminRepository.GetCountiesByID(CountryID);
        }
        public async Task<APIResponse> AddorUpdateCountry(MSTCountry obj)
        {
            return await _adminRepository.AddorUpdateCountry(obj);
        }
        public async Task<APIResponse> GetLoginUser(string username, string password)
        {
            APIResponse res = new APIResponse() { Data = null, Message = "Invalid user", Status = ResultStatus.Error };
            var data = await _adminRepository.GetLoginUser(username, password);
            if (data.Data != null)
            {
                var token = _jwtService.GenetateTokenWithPrivateKeys((Users)data.Data, 30000);
                if (!string.IsNullOrEmpty(token))
                {
                    res.Data = token; res.Message = "Valid user"; res.Status = ResultStatus.Success;
                }
            }
            return await Task.FromResult(res);
        }
        #region State
        public async Task<APIResponse> GetState(int countryID)
        {
            return await _adminRepository.GetState(countryID);
        }
        #endregion
    }
}
