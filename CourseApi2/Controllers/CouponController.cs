using CourseApi2.Data;
using CourseApi2.DTO;
using CourseApi2.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CourseApi2.Controllers
{
    [ApiController]
    [Route("api/coupons")]
    public class CouponController : ControllerBase
    {
        private readonly CourseApi2DbContext _context;

        public CouponController(CourseApi2DbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "admin")]
        [HttpGet]
        public IActionResult GetAll()
        {
            var coupons = _context.Coupons.Select(c => new CouponResponse
            {
                CouponId = c.Id,
                CouponCode = c.Code,
                DiscountValue = c.DiscountPct,
                ExpiryDate = c.ExpiryDate,
                Quota = c.Quota,
            }).ToList();

            return Ok(new
            {
                data = coupons
            });
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public IActionResult Create(CouponRequest request)
        {
            bool ExistCoupon = _context.Coupons.Any(c => c.Code == request.CouponCode);

            if (ExistCoupon) return UnprocessableEntity("Coupon Sudah ada");

            if (request.DiscountValue < 0 || request.Quota < 0) return UnprocessableEntity("Quota or discount value must be higther than 0");

            if (request.ExpiryDate <= DateTime.Now)
            {
                return UnprocessableEntity("Tanggal harus lebih dari waktu sekarang.");
            }
            ;

            Coupon coupon = new Coupon
            {
                Code = request.CouponCode,
                DiscountPct = request.DiscountValue,
                ExpiryDate = request.ExpiryDate,
                Quota = request.Quota
            };

            _context.Coupons.Add(coupon);
            _context.SaveChanges();

            return Ok(new
            {
                message = "caoupon created successfully",
                data = coupon
            });
        }

        [HttpPut("{couponId}")]
        public IActionResult Update(int couponId, [FromBody] CouponRequest request)
        {
           

            var coupon = _context.Coupons.FirstOrDefault(c => c.Id == couponId);

            if (coupon == null) return NotFound("coupon tidak ditemukan");

            if (string.IsNullOrWhiteSpace(request.CouponCode))
                return UnprocessableEntity("Coupon code wajib diisi");

            if (request.DiscountValue <= 0)
                return UnprocessableEntity("Discount harus lebih dari 0");

            if (request.Quota < 0)
                return UnprocessableEntity("Quota tidak boleh minus");

            if (request.ExpiryDate <= DateTime.UtcNow)
                return UnprocessableEntity("Expiry date harus di masa depan");

            bool duplicate = _context.Coupons
                .Any(c => c.Code == request.CouponCode && c.Id != couponId);

            if (duplicate)
                return UnprocessableEntity("Coupon code sudah dipakai");


            coupon.Code = request.CouponCode;
            coupon.DiscountPct = request.DiscountValue;
            coupon.ExpiryDate = request.ExpiryDate;
            coupon.Quota = request.Quota;

            _context.SaveChanges();

            return Ok(new
            {
                message = "Coupon updated successfully",
                data = new
                {
                    couponId = coupon.Id,
                    couponCode = coupon.Code,
                    discountValue = coupon.DiscountPct,
                    expiryDate = coupon.ExpiryDate,
                    quota = coupon.Quota
                }
            });
        }
    }
}
