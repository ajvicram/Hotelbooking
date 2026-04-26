using Mango.Web.Models;
using Mango.Web.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mango.Web.Controllers
{
    public class CouponController : Controller
    {
        private readonly ICouponService _couponService;
        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }
        public async Task<IActionResult> CouponIndex()
        {
            List<CouponDTO>? list = new();

            ResponseDTO? response = await _couponService.GetAllCouponAsync();

            if (response != null && response.isSuccess)
            {
                list = JsonConvert.DeserializeObject<List<CouponDTO>>(Convert.ToString(response.result));
            }
            return View(list);
        }
        public async Task<IActionResult> CouponCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CouponCreate(CouponDTO model)
        {
            if (ModelState.IsValid)
            {
                ResponseDTO? response = await _couponService.CreateCouponAsync(model);
                if (response != null && response.isSuccess)
                {
                    return RedirectToAction(nameof(CouponIndex));
                }
            }
            return View();

        }
        public async Task<IActionResult> CouponDelete(int Id)
        {
            //List<CouponDTO>? list = new();

            ResponseDTO? response = await _couponService.GetCouponByIdAsync(Id);

            if (response != null && response.isSuccess)
            {
                CouponDTO? list = JsonConvert.DeserializeObject<CouponDTO>(Convert.ToString(response.result));
                return View(list);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CouponDelete(CouponDTO couponDto)
        {
            //List<CouponDTO>? list = new();

            ResponseDTO? response = await _couponService.DeleteCouponAsync(couponDto.Id);

            if (response != null && response.isSuccess)
            {
                TempData["success"] = "Coupon Deleted Successfully";
                return RedirectToAction(nameof(CouponIndex));
                
            }
            else
            {
                TempData["error"] = "Coupon has not been deleted";
            }
            return NotFound();
        }
    }
}
