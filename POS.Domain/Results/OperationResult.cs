namespace POS.Domain.Results;

public class OperationResult<T>
{
    public bool IsSuccess { get; private set; }
    public string? ErrorMessage { get; private set; }
    public T? Data { get; private set; }

    private OperationResult() { }

    public static OperationResult<T> Success(T data) => new OperationResult<T> { IsSuccess = true, Data = data };
    public static OperationResult<T> Failure(string? errorMessage = null) => new OperationResult<T> { IsSuccess = false, ErrorMessage = errorMessage };
}
