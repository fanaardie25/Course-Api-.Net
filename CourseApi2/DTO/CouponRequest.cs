namespace CourseApi2.DTO
{
    public class CouponRequest
    {
        public string CouponCode { get; set; }
        public decimal DiscountValue { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int Quota { get; set; }
    }
}
