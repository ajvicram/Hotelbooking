using Microsoft.Identity.Client;

namespace HotelBooking.Services.CouponAPI.Model.DTO
{
    public class ResponseDTO
    {
        public object? result { get; set; }
        public bool isSuccess { get; set; } = true;
        public string? errorMsg { get; set; }
    }
}
