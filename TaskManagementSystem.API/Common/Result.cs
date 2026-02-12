namespace TaskManagementSystem.API.Common
{
    public struct Result<T>
    {
        public bool IsSuccess { get; }
        public string? Error { get; }
        public T? Response { get; }

        private Result(bool isSuccess, T? response, string? error)
        {
            IsSuccess = isSuccess;
            Response = response;
            Error = error;
        }

        public static Result<T> Success(T data)
            => new(true, data, null);

        public static Result<T> Failure(string error)
            => new(false, default, error);
    }
}
