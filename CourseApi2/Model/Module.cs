using System.ComponentModel.DataAnnotations.Schema;

namespace CourseApi2.Model
{
    public class Module
    {
        public int Id { get; set; }
        [Column("course_id")]
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }

        public Course Course { get; set; }
    }
}
