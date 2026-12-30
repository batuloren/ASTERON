using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.Shared.Results
{
    public class DataResult<T>
    {
       public bool IsSuccess {  get; set; }

       public string? Message { get; set; }

       public T? Data { get; set; }

       public static DataResult<T> Success (T data, string? message  = null)
        {
            return new DataResult<T>
            {
                IsSuccess = true,
                Data = data,
                Message = message
            };
        }

        public static DataResult<T> Failure(string message)
        {
            return new DataResult<T>
            {
                IsSuccess = false,
                Data = default,
                Message = message
            };
        }
    }
}
