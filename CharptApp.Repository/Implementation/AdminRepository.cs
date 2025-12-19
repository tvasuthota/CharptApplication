
using CharptApp.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace CharptApp
{
    public class AdminRepository : IAdminRepository
    {
        public DBHelper _dbhelper;
        public AdminRepository(DBHelper dBHelper)
        {
            _dbhelper = dBHelper;
        }
        #region Country
        public async Task<APIResponse> GetCounties()
        {
            var result = await _dbhelper.QueryAsyncList<MSTCountry>(GlobalConstants.GetCountries);
            if (result.Data != null)
            {
                return new APIResponse { Data = result.Data, Message = "Records found", Status = ResultStatus.Success };
            }
            return new APIResponse { Data = null, Message = "Records not found", Status = ResultStatus.NotFound };
        }
        public async Task<APIResponse> GetCountiesByID(int CountryID)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@P0", CountryID);
            var result = await _dbhelper.QueryAsync<MSTCountry>(GlobalConstants.GetCountriesByID, queryParameters);
            if (result.Data != null)
            {
                return new APIResponse { Data = result.Data, Message = "Records found", Status = ResultStatus.Success };
            }
            return new APIResponse { Data = null, Message = "Records not found", Status = ResultStatus.NotFound };
        }
        public async Task<APIResponse> AddorUpdateCountry(MSTCountry obj)
        {
            APIResponse res = new APIResponse { Status = ResultStatus.Error, Message = "Invalide request", Data = null };
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@P0", obj.CountryID);
            queryParameters.Add("@P1", obj.Country);
            queryParameters.Add("@P2", obj.CountryCode);
            queryParameters.Add("@P3", obj.Alpha3Code);
            queryParameters.Add("@P4", obj.CountryPhoneExt);
            queryParameters.Add("@P5", obj.CreatedBy);
            queryParameters.Add("@P6", DateTime.Now);
            if (obj.CountryID > 0)
            {
                var re = await _dbhelper.ExecuteAsync<int>(GlobalConstants.UpdateCountry, queryParameters);
                if (re.Data > 0)
                {
                    res = new APIResponse { Data = re.Data, Message = "Country updated successfully", Status = ResultStatus.Success };
                }
                else
                {
                    res = new APIResponse { Data = re.Data, Message = "Country not updated ", Status = ResultStatus.NotFound };
                }
            }
            else
            {
                var re = await _dbhelper.ExecuteAsync<int>(GlobalConstants.AddCountry, queryParameters);
                if (re.Data > 0)
                {
                    res = new APIResponse { Data = re.Data, Message = "Country added successfully", Status = ResultStatus.Success };
                }
                else
                {
                    res = new APIResponse { Data = re.Data, Message = "Country not added ", Status = ResultStatus.NotFound };
                }
            }
            return await Task.FromResult(res);
        }
        #endregion
        #region User
        public async Task<APIResponse> GetLoginUser(string username, string password)
        {
            APIResponse res = new APIResponse() { Data = null, Message = "Invalid data", Status = ResultStatus.Error };
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@P0", username);
            queryParameters.Add("@P1", password);
            var re = _dbhelper.Query<Users>(GlobalConstants.GetLoginUsers, queryParameters, CommandType.Text);
            if (re.Data != null)
            {
                res = new APIResponse { Data = re.Data, Message = "User found", Status = ResultStatus.Success };
            }
            else
            {
                res = new APIResponse { Data = null, Message = "User not found", Status = ResultStatus.Error };
            }
            return await Task.FromResult(res);
        }

        #endregion
        #region State
        public async Task<APIResponse> GetState(int countryID)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@P0", countryID);
            var result = await _dbhelper.QueryAsyncList<MSTState>(GlobalConstants.GetState,queryParameters);
            if (result.Data != null)
            {
                return new APIResponse { Data = result.Data, Message = "Records found", Status = ResultStatus.Success };
            }
            return new APIResponse { Data = null, Message = "Records not found", Status = ResultStatus.NotFound };
        }
        #endregion
    }
}
