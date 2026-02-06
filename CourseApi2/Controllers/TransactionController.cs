using CourseApi2.Data;
using CourseApi2.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CourseApi2.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    public class TransactionController: ControllerBase
    {
        private readonly CourseApi2DbContext _context;

        public TransactionController(CourseApi2DbContext context)
        {
            _context = context;
        }

        [Authorize()]
        [HttpGet]
        public IActionResult Get()
        {
            string role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            if (role == "admin")
            {
                var transactions = _context.Purchases.Include(p => p.Course).Include(p => p.Coupon).Select(p => new TransactionResponse
                {
                    TransactionId = p.Id,
                    CourseTitle = p.Course.Title,
                    PurchaseDate = p.PurchasedAt,
                    Amount = p.Course.Price,
                    CouponCode = p.Coupon.Code,
                    PaidAmmount = p.PricePaid
                }).ToList();

                return Ok(new
                {
                    data = transactions
                });
            }
            else
            {

                var transactions = _context.Purchases.Include(p => p.Course).Include(p => p.Coupon).Where(p => p.UserId == userId).Select(p => new TransactionResponse
                {
                    TransactionId = p.Id,
                    CourseTitle = p.Course.Title,
                    PurchaseDate = p.PurchasedAt,
                    Amount = p.Course.Price,
                    CouponCode = p.Coupon.Code,
                    PaidAmmount = p.PricePaid
                }).ToList();

                return Ok(new
                {
                    data = transactions
                });
            }
        }
    }
}
