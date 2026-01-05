namespace ProductCategoryManagementSystem.Helper
{
    public class ApiResponse<T>
    {
        public string Message { get; set; }
        public bool Status { get; set; }
        public T Data { get; set; }

      public static ApiResponse<T> Success(string message,T Data)
        {
            return new ApiResponse<T>
            {
                Message = message,
                Status = true,
                Data = Data
            };
        }

        public static ApiResponse<T> Failure(string message)
        {
            return new ApiResponse<T>
            {
                Message = message,
                Status = false,
                Data = default(T)
            };
        }
    }
}
