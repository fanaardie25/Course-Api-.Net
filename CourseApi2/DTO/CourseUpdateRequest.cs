namespace CourseApi2.DTO
{
    public class CourseUpdateRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Instructor { get; set; }
        public int Duration { get; set; }

        public List<string> Modules { get; set; }
        public bool Active { get; set; }
    }
}
