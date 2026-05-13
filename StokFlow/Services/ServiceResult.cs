namespace StokFlow.Services;

public class ServiceResult
{
    public bool Success { get; init; }
    public string? Message { get; init; }

    public static ServiceResult Ok()
    {
        return new ServiceResult { Success = true };
    }

    public static ServiceResult Fail(string message)
    {
        return new ServiceResult
        {
            Success = false,
            Message = message
        };
    }
}
