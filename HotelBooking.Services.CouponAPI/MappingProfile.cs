using AutoMapper;
using HotelBooking.Services.CouponAPI.Model;
using HotelBooking.Services.CouponAPI.Model.DTO;

namespace HotelBooking.Services.CouponAPI
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Coupon, CouponDTO>();
            CreateMap<CouponDTO, Coupon>();
        }
    }
}
