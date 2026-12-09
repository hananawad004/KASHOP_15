using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.common
{
    public enum ErrorType
    {
        None ,
        Validation,//400
        UnAuthorized,//401
        Forbidden,//403
        NotFound,//404
        Conflict//409

    }
    public class Result<T>
    {
        public bool IsSuccess { get;  }
        public List<string>? Error { get;  }
        public ErrorType ErrorType { get;  }
        public T? Data { get;  }

        private Result(bool isSuccess, ErrorType errorType, List<string>? errors, T? data)
        {
            IsSuccess = isSuccess;
            ErrorType = errorType;
            Error = errors;
            Data = data;
        }
        public static Result<T> Success(T data) => new Result<T>(true, ErrorType.None, [], data);

        public static Result<T> Validation(List<string> errors) =>new Result<T>(false, ErrorType.Validation, errors, default);
        public static Result<T> UnAuthorized(List<string> errors)=>new Result<T>(false, ErrorType.UnAuthorized, errors, default);
        public static Result<T> Forbidden(List<string> errors)=> new Result<T>(false, ErrorType.Forbidden, errors, default);
        public static Result<T> NotFound(List<string> errors) => new Result<T>(false, ErrorType.NotFound, errors, default);
        public static Result<T> Conflict(List<string> errors) => new Result<T>(false, ErrorType.Conflict, errors, default);



    }
    
   
    }
