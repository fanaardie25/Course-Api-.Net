using CourseApi2.Data;
using CourseApi2.DTO;
using CourseApi2.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;
using System.Security.Claims;

namespace CourseApi2.Controllers
{
    [ApiController]
    [Route("/api/courses")]
    public class CourseController: ControllerBase
    {
        private readonly CourseApi2DbContext _context;

        public CourseController(CourseApi2DbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var course = _context.Courses.Select(c => new CourseResponse
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                Price = c.Price,
            }).ToList();

            return Ok(new
            {
                data = course
            });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var course = _context.Courses.Where(c => c.Id == id).Include(c => c.Module).Select(c => new CourseDetailResponse
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                Price = c.Price,
                Duration = c.Duration,

                Modules = c.Module.Select(m => m.Title).ToList()
            });

            if(course == null) return NotFound();

            return Ok(new
            {
                data = course
            });
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public IActionResult Create(CourseRequest request)
        {
            if (request.Modules.Count < 3) return UnprocessableEntity("modules at least 3 data");

            if (request.Price <= 0 || request.Duration <= 0) return UnprocessableEntity("price dan duration harus lebih dari 0");

            Course course = new Course
            {
                Title = request.Title,
                Description = request.Description,
                Price = request.Price,
                Duration = request.Duration,
                Module = request.Modules.Select(m => new Module
                {
                    Title = m
                }).ToList()
            };

            _context.Courses.Add(course);
            _context.SaveChanges();

            CourseCreateResponse response = new CourseCreateResponse
            {
                CourseId = course.Id,
                Description = course.Description,
                Title = course.Title,
                Price = course.Price,
                Duration = course.Duration,
                Modules = course.Module.Select(m => m.Title).ToList()
            };

            return Ok(new
            {
                message = "Course created succcessfully",
                data = response
            });
        }

        [HttpPut("{courseId}")]
        public IActionResult Update(int courseId,CourseUpdateRequest request)
        {
            if (request.Modules.Count < 3) return UnprocessableEntity("modules at least 3 data");

            if (request.Price <= 0 || request.Duration <= 0) return UnprocessableEntity("price dan duration harus lebih dari 0");

            var course = _context.Courses.FirstOrDefault(c => c.Id == courseId);

            course.Title = request.Title;
            course.Description = request.Description;
            course.Price = request.Price;
            course.Duration = request.Duration;
            course.Module = request.Modules.Select(m => new Module
            {
                Title = m
            }).ToList();

            _context.SaveChanges();

            CourseCreateResponse response = new CourseCreateResponse
            {
                CourseId = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                Duration = course.Duration,
                Modules = course.Module.Select(m => m.Title).ToList()
            };

            return Ok(new
            {
                message = "Course Updated Successfully",
                data = response
            });
        }

        [Authorize]
        [HttpPost("{courseId}/purchase")]
        public IActionResult PurchasePost(int courseId,PurchaseRequest request)
        {
            int user = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
           var course = _context.Courses.FirstOrDefault(c =>  c.Id == courseId);

            if(course == null) return NotFound("course tidak ditemukan");

            decimal discount = 0;
            int couponId = 0;
          

            if (request.couponCode != null)
            {
                var coupon = _context.Coupons.FirstOrDefault(c => c.Code == request.couponCode);
                if(coupon == null) return NotFound("Coupon tidak dtemukan");
                discount = coupon.DiscountPct;
                couponId = coupon.Id;
            }

            decimal ammount = discount > 0 ? course.Price * (discount / 100) : 0;

            decimal finalPrice = course.Price - ammount;

            Purchase purchase = new Purchase
            {
                UserId = user,
                CourseId = courseId,
                CouponId = couponId > 0 ? couponId : null,
                PricePaid = finalPrice,
                PaymentMethod = request.PaymentMethod,
                PurchasedAt = DateTime.Now
            };

            _context.Purchases.Add(purchase);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Course purchased successfully",
                data = new
                {
                    purchaseId = purchase.Id,
                    courseId = course.Id,
                    userId = user,
                    purchaseDate = purchase.PurchasedAt,
                    paymentMethod = request.PaymentMethod,
                    originalPrice = course.Price,
                    discountApplied = discount,
                    paidAmmount = finalPrice,
                }
            });
        }
    }
}
