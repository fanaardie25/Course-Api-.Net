namespace CourseApi2.DTO
{
    public class CourseRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; }

        public List<string> Modules { get; set; }
    }
}
