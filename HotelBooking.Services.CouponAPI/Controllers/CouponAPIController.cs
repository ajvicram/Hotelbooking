using AutoMapper;
using HotelBooking.Services.CouponAPI.DATA;
using HotelBooking.Services.CouponAPI.Model;
using HotelBooking.Services.CouponAPI.Model.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace HotelBooking.Services.CouponAPI.Controllers
{
    [Route("api/coupon")]
    [ApiController]
    public class CouponAPIController : Controller
    {
        public readonly AppDbContext dbContext;
        public readonly IMapper _profile;
        private ResponseDTO _response;

        public CouponAPIController(AppDbContext appDbContext, IMapper profile)
        {
            dbContext = appDbContext;
            _profile = profile;
            _response = new ResponseDTO();
        }
        [HttpGet]
        public ResponseDTO Get()
        {
            IEnumerable<Coupon> coupons = null;
            try
            {
                coupons = dbContext.Coupons.ToList();
                _response.result = coupons;
            }
            catch (Exception ex)
            {
                _response.isSuccess = false;
                _response.errorMsg = ex.Message;

            }
            return _response;
        }
        [HttpGet]
        [Route("{id:int}")]
        public ResponseDTO GetById(int id)
        {
            Coupon coupons = null;
            try
            {
                coupons = dbContext.Coupons.First(c=>c.Id == id);
                CouponDTO couponDTO = _profile.Map<CouponDTO>(coupons);
                _response.result = couponDTO;

            }
            catch (Exception ex)
            {
                _response.isSuccess = false;
                _response.errorMsg = ex.Message;
            }
            return _response;
        }
        [HttpPost]
        public ResponseDTO PostByCode([FromBody] CouponDTO coupon) 
        {
            try
            {
                if (coupon != null)
                {
                    Coupon resCoupon = _profile.Map<Coupon>(coupon);
                    dbContext.Coupons.Add(resCoupon);
                    dbContext.SaveChanges();
                    _response.result = coupon;
                }
            }
            catch (Exception ex)
            {
                _response.isSuccess = false;
                _response.errorMsg = ex.Message;
            }
            
            return _response;
        }
        [HttpPut]
        public ResponseDTO updateByCode(CouponDTO coupondto)
        {
            try
            {
                //Coupon coupons = dbContext.Coupons.First(c => c.Id == coupondto.Id);
                Coupon coupon = _profile.Map<Coupon>(coupondto);    
                dbContext.Coupons.Update(coupon);
                dbContext.SaveChanges();
                _response.result = coupon;
                
            }
            catch(Exception ex)
            {
                _response.isSuccess = false;
                _response.errorMsg = ex.Message;
            }
            return _response;
        }
        [HttpDelete]
        [Route("{id:int}")]
        public ResponseDTO DeleteCopuonById(int id) 
        {   
            try
            {
                Coupon coupon = dbContext.Coupons.First(c => c.Id == id);
                dbContext.Coupons.Remove(coupon);
                dbContext.SaveChanges();
                _response.result = coupon;
            }
            catch(Exception ex)
            {
                _response.isSuccess=false;
                _response.errorMsg = ex.Message;
            }
            return _response; 
        }
    }
}
