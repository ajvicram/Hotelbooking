using static Mango.Web.Utility.SD;

namespace Mango.Web.Models
{
    public class RequestDTO
    {
        public ApiType ApiType { get; set; } = ApiType.GET;
        public string url { get; set; }
        public object? Data { get; set;  }
        public string AccessToken { get; set; }
    }
}
