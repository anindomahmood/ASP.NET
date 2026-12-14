using System.ComponentModel.DataAnnotations;
namespace CourseApi.Model
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [StringLength(20)]
        public string CourseCode { get; set; } = "";

        //One Course can have many Sections
        public List<Section> Sections { get; set; } = new();
    }
}
