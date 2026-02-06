namespace CourseApi2.DTO
{
    public class CourseDetailResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public List<string> Modules { get; set; }
    }
}
