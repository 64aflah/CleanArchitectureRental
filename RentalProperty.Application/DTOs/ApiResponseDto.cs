namespace RentalProperty.Application.DTOs
{
    /// <summary>
    /// Generic response DTO for API responses
    /// </summary>
    public class ApiResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }

    /// <summary>
    /// Generic list response DTO for paginated or non-paginated lists
    /// </summary>
    public class ApiListResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public IEnumerable<T>? Data { get; set; }
        public int TotalCount { get; set; }
    }
}
