namespace M40331.Blazor.Services
{
    public class ApiResponse<T>
    {
        public List<T> Data { get; set; } = new();
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
