using System.ComponentModel.DataAnnotations.Schema;

namespace CourseApi2.Model
{
    public class Purchase
    {
        public int Id { get; set; }
        [Column("user_id")]
        public int UserId { get; set; }
        [Column("course_id")]
        public int CourseId { get; set; }
        [Column("coupon_id")]
        public int? CouponId { get; set; }
        [Column("price_paid")]
        public decimal PricePaid { get; set; }
        [Column("payment_method")]
        public string PaymentMethod { get; set; }
        [Column("purchased_at")]
        public DateTime PurchasedAt { get; set; } 

        public Coupon Coupon { get; set; }
        public Course Course { get; set; }
    }
}
