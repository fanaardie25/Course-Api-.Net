using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseApi2.Model
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Code { get; set; }
        [Column("discount_pct")]
        public decimal DiscountPct { get; set; }
        public int Quota { get; set; }

        [Column("expiry_date")]
        [DataType(DataType.DateTime)]
        public DateTime ExpiryDate { get; set; }
    }
}
