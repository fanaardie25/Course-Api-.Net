namespace CourseApi2.DTO
{
    public class CouponResponse
    {
        public int CouponId { get; set; }
        public string CouponCode { get; set; }
        public decimal DiscountValue { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int Quota { get; set; }
    }
}
