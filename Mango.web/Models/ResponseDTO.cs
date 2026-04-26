namespace Mango.Web.Models
{
    public class ResponseDTO
    {
        public object? result { get; set; }
        public bool isSuccess { get; set; } = true;
        public string? errorMsg { get; set; }
    }
}
