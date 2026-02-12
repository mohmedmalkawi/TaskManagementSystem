namespace TaskManagmentSystem.Application
{
    public static class ApplicationErrors
    {
        public const string UserNotFound = "User Not Found";
        
        public const string TaskItemOwnerDoesNotFound = "Task Item Owner Does Not Found";
        
        public const string TaskItemNotFound = "Task Item Not Found";
       
        public const string TaskNotFound = "Task was not found";
        
        public const string RequestIsRequired = "Request Is Required";
        
        public const string EmailAlreadyExists = "Email already exists";
        
        public const string InternalServerError = "Internal Server Error";
        
        public const string AccessDenied = "Access denied";

        public static string MissingRequiredHeader(string headerName) =>
        $"Missing required header: {headerName}";
        
        public static string MissingRequiredField(string fieldName) =>
        $"Missing required field: {fieldName}";

        public static string ExceedPageSizeLimit(int maxPageSize) =>
        $"PageSize must not exceed max size limit {maxPageSize}";
       
        public static string ExceedLengthLimit(string fieldName, int maxLength) =>
        $"{fieldName} exceeds the maximum allowed length of {maxLength}";

        public static string BelowMinimumLength(string fieldName, int minLength) =>
        $"{fieldName} must be at least {minLength} characters long";
        
        public static string InvalidValue(string field) =>
        $"{field} has an invalid value";

        public static string InvalidUserRole(string userRole) =>
        $"Invalid user role: {userRole}";

        public static string InvalidUserId(string userId) =>
        $"Invalid user Id: {userId}";

        public static string InvalidEmail(string fieldName) =>
        $"{fieldName} is not a valid email address";
    }
}
