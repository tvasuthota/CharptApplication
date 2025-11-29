using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharptApp
{
    public class APIResponse
    {
        public ResultStatus Status { get; set; }
        public Object? Data { get; set; }
        public string? Message { get; set; }
    }
    public struct Result<T>
    {
        public ResultStatus Status { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public struct ResultList<T>
    {
        public ResultStatus Status { get; set; }
        public string Message { get; set; }
        public List<T> Data { get; set; }
    }


    public enum ResultStatus
    {
        Success = 200,
        Error = 100,
        NotFound = 300,
        Warning = 400,
        InProcess = 500,
        AlreadyExist = 600
    };


}
