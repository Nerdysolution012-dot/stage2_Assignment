namespace StudentRecordAPI.Repository;



public enum ServiceResultType
{
    Success,
    BadRequest,
    NotFound,
    Conflict
}

public class ServiceResult
{
    public bool IsSuccessful { get; set; }

    public ServiceResultType ResultType { get; set; }

    public string? Message { get; set; }

    public static ServiceResult Success()
    {
        return new ServiceResult
        {
            IsSuccessful = true,
            ResultType = ServiceResultType.Success
        };
    }

    public static ServiceResult BadRequest(string message)
    {
        return new ServiceResult
        {
            IsSuccessful = false,
            ResultType = ServiceResultType.BadRequest,
            Message = message
        };
    }

    public static ServiceResult NotFound(string message)
    {
        return new ServiceResult
        {
            IsSuccessful = false,
            ResultType = ServiceResultType.NotFound,
            Message = message
        };
    }

    public static ServiceResult Conflict(string message)
    {
        return new ServiceResult
        {
            IsSuccessful = false,
            ResultType = ServiceResultType.Conflict,
            Message = message
        };
    }
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; set; }

    public static ServiceResult<T> Success(T data)
    {
        return new ServiceResult<T>
        {
            IsSuccessful = true,
            ResultType = ServiceResultType.Success,
            Data = data
        };
    }

    public new static ServiceResult<T> BadRequest(string message)
    {
        return new ServiceResult<T>
        {
            IsSuccessful = false,
            ResultType = ServiceResultType.BadRequest,
            Message = message
        };
    }

    public new static ServiceResult<T> NotFound(string message)
    {
        return new ServiceResult<T>
        {
            IsSuccessful = false,
            ResultType = ServiceResultType.NotFound,
            Message = message
        };
    }

    public new static ServiceResult<T> Conflict(string message)
    {
        return new ServiceResult<T>
        {
            IsSuccessful = false,
            ResultType = ServiceResultType.Conflict,
            Message = message
        };
    }
}
