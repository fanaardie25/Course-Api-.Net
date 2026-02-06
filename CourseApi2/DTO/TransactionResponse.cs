namespace CourseApi2.DTO
{
    public class TransactionResponse
    {
        public int TransactionId { get; set; }
        public string CourseTitle { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal Amount { get; set; }
        public string CouponCode { get; set; }
        public decimal PaidAmmount { get; set; }
    }
}
