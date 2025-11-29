using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Dapper;

using Microsoft.Data.SqlClient;
namespace CharptApp
{
    public class DBHelper
    {
        public AppSetting _appSetting;
        
        public DBHelper(AppSetting appSetting)
        {
            _appSetting = appSetting
                ;
        }
        public async Task<Result<T>> QueryAsync<T>(string query, object param = null, CommandType commandType = CommandType.Text)
        {
            if (string.IsNullOrEmpty(query))
            {
                return new Result<T>() { Status = ResultStatus.Warning, Message = "Query is null", };
            }
            using SqlConnection conn = new SqlConnection(_appSetting.ConnectionString);
            await conn.OpenAsync();
            var result = await conn.QueryAsync<T>(query, param);
            await conn.CloseAsync();
            if (result != null)
                return new Result<T>() { Data = result.SingleOrDefault(), Status = ResultStatus.Success, Message = "Success" };

            else
                return new Result<T>() { Status = ResultStatus.NotFound, Message = "Data Not Found" };
        }
        public async Task<ResultList<T>> QueryAsyncList<T>(string query, object param = null, CommandType commandType = CommandType.Text)
        {
            if (string.IsNullOrEmpty(query))
            {
                return new ResultList<T>() { Status = ResultStatus.Warning, Message = "Query is null", };
            }
            using SqlConnection conn = new SqlConnection("Server=SAMA028;Database=MilSmile;User Id=sa;Password=Admin123;Encrypt=False;MultipleActiveResultSets=true;");
            await conn.OpenAsync();
            var result = await conn.QueryAsync<T>(query, param);
            await conn.CloseAsync();
            if (result != null)
                return new ResultList<T>() { Data = result.ToList(), Status = ResultStatus.Success, Message = "Success" };

            else
                return new ResultList<T>() { Status = ResultStatus.NotFound, Message = "Data Not Found" };
        }
        public Result<T> Query<T>(string query, object param = null, CommandType commandType = CommandType.Text)
        {
            if (string.IsNullOrEmpty(query))
            {
                return new Result<T>() { Status = ResultStatus.NotFound, Message = "Data Not Found" };
            }
            using SqlConnection conn = new SqlConnection(_appSetting.ConnectionString);
             conn.Open();
            var result =  conn.Query<T>(query, param);
             conn.Close();
            if (result!=null)
                return new Result<T>() { Data = result.FirstOrDefault(), Status = ResultStatus.Success, Message = "Success" };

            else
                return new Result<T>() { Status = ResultStatus.NotFound, Message = "Data Not Found" };
        }
        public ResultList<T> QueryList<T>(string query, object param = null, CommandType commandType = CommandType.Text)
        {
            if (string.IsNullOrEmpty(query))
            {
                return new ResultList<T>() { Status = ResultStatus.NotFound, Message = "Data Not Found" };
            }
            using SqlConnection conn = new SqlConnection(_appSetting.ConnectionString);
            conn.Open();
            var result = conn.Query<T>(query, param);
            conn.Close();
            if (result != null)
                return new ResultList<T>() { Data = result.ToList(), Status = ResultStatus.Success, Message = "Success" };

            else
                return new ResultList<T>() { Status = ResultStatus.NotFound, Message = "Data Not Found" };
        }

        

        public Result<T> Query<T>(string sqlQuery, object param = null, CommandType commandType = CommandType.Text, string connectionString = null)
        {
            if (string.IsNullOrEmpty(sqlQuery))
            {
                return new Result<T>() { Status = ResultStatus.Warning, Message = "Query is null" };
            }
            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            var result = conn.Query<T>(sqlQuery, param);
            if (result != null)
                return new Result<T>() { Data = result.SingleOrDefault(), Status = ResultStatus.Success, Message = "Success" };
            else
                return new Result<T>() { Status = ResultStatus.NotFound, Message = "Data Not Found" };
        }
        public async Task<Result<T>> QueryJsonAsync<T>(string sqlQuery, object param = null)
        {
            try
            {
                if (string.IsNullOrEmpty(sqlQuery))
                    return new Result<T>() { Status = ResultStatus.Warning, Message = "Query is null", };
                using SqlConnection conn = new SqlConnection(_appSetting.ConnectionString);
                await conn.OpenAsync();
                var result = await conn.QueryAsync<string>(sqlQuery, param);
                await conn.CloseAsync();
                if (result != null && result.FirstOrDefault() != null)
                {
                    var output = JsonSerializer.Deserialize<T>(string.Join(string.Empty, result), GlobalConstants.JsonSerializerOptions);
                    return new Result<T>() { Data = output, Status = ResultStatus.Success, Message = "Success" };

                }
                else
                    return new Result<T>() { Status = ResultStatus.NotFound, Message = "Data Not Found" };
            }
            catch (SqlException e)
            {
                if (e.Number == GlobalConstants.DBErrorCode)
                {
                    //throw new CustomException(new Result { Status = System.Net.HttpStatusCode.BadRequest, Message = e.Message });
                }
                return new Result<T> { Status = ResultStatus.Error, Message = e.Message };
            }
            catch (Exception ex)
            {
                return new Result<T>() { Status = ResultStatus.Warning, Message = ex.Message };
            }
        }

        public async Task<Result<T>> ExecuteAsync<T>(string sqlQuery, object param = null, CommandType commandType = CommandType.Text)
        {
            try
            {
                if (string.IsNullOrEmpty(sqlQuery))
                {
                    return new Result<T>() { Status = ResultStatus.Warning, Message = "Query is null", };
                }
                else
                {
                    using SqlConnection conn = new SqlConnection(_appSetting.ConnectionString);
                    await conn.OpenAsync();
                    using var transaction = await conn.BeginTransactionAsync();
                    try
                    {
                        var result = await conn.QueryAsync<dynamic>(sqlQuery,
                param,
                transaction: transaction,   // <--- FIX HERE
                commandType: commandType);
                        await transaction.CommitAsync();
                        await conn.CloseAsync();
                        return new Result<T>()
                        {
                            Data =await result.SingleOrDefault(),
                            Status = ResultStatus.Success,
                            Message = "Success"
                        };
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        return new Result<T>()
                        {
                            // Data = "Exception",
                            Status = ResultStatus.Warning,
                            Message = ex.Message

                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return new Result<T>()
                {
                    // Data = "Exception",
                    Status = ResultStatus.Warning,
                    Message = ex.Message

                };
            }
        }

        public Result<bool> Execute<T>(string sqlQuery, List<DynamicParameters> param = null, CommandType commandType = CommandType.Text)
        {
            try
            {
                if (string.IsNullOrEmpty(sqlQuery))
                    return new Result<bool>() { Status = ResultStatus.Warning, Message = "Query is null", };
                else
                    using (SqlConnection conn = new SqlConnection(_appSetting.ConnectionString))
                    {
                        conn.Open();
                        using var transaction = conn.BeginTransaction();
                        try
                        {
                            foreach (var dynamicParameter in param)
                            {
                                conn.Query<dynamic>(sqlQuery, dynamicParameter, transaction);
                            }
                            transaction.Commit();
                            conn.Close();
                            return new Result<bool>()
                            {
                                Data = true,
                                Status = ResultStatus.Success,
                                Message = "Success"
                            };
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return new Result<bool>()
                            {
                                Data = false,
                                Status = ResultStatus.Warning,
                                Message = ex.Message

                            };
                        }
                    }
            }
            catch (Exception ex)
            {
                return new Result<bool>()
                {
                    Data = false,
                    Status = ResultStatus.Warning,
                    Message = ex.Message

                };
            }
        }
        private static IDbConnection CreateConnection(RDBMSProvider rdbmsProvider, string connectionString)
        {
            IDbConnection connection = null;

            switch (rdbmsProvider)
            {
                case RDBMSProvider.MSSQLServer:
                    connection = new SqlConnection(connectionString);
                    break;

                default:
                    break;
            }

            return connection;
        }
    }
   
    public enum RDBMSProvider
    {
        MSSQLServer,
        MySQL,
        PostgreSQL,
        Oracle,
        Firebird,
        SQLite
    }
    public enum DataRetriveTypeEnum
    {
        FirstOrDefault,
        List
    }
}
