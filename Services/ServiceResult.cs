namespace PALearn.Services;

public record ServiceResult(bool Succeeded, bool IsNotFound = false, string? Error = null, long? Id = null)
{
    public static ServiceResult Ok(long? id = null) => new(true, Id: id);
    public static ServiceResult NotFound() => new(false, IsNotFound: true);
    public static ServiceResult Fail(string error) => new(false, Error: error);
}