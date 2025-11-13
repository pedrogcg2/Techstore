namespace TechStoreModel.Utils;

public class Result<T>
{
    public T Value { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    
    public bool IsError => !string.IsNullOrEmpty(ErrorMessage);

    public static Result<T> Success(T value)
    {
        return new  Result<T> { Value = value };
    }

    public static Result<T> Failure(string errorMessage)
    {
        return new  Result<T> { Value = default(T), ErrorMessage = errorMessage };
    }

}

public class Result
{
    public bool IsError => !string.IsNullOrEmpty(ErrorMessage);
    public string ErrorMessage { get; set; } = string.Empty;
    
    public static Result Success()
    {
        return new Result();
    }

    public static Result Failure(string errorMessage)
    {
        return new Result(){ ErrorMessage = errorMessage };
    }
}

