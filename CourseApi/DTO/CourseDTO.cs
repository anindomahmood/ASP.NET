using System.ComponentModel.DataAnnotations;

namespace CourseApi.DTO
{
    public class CourseDTO
    {
     public int Id { get; set; }
        public string Name { get; set; } = "";
        public string CourseCode { get; set; } = "";
    }

    //Response DTO for Course with Sections
    public class CourseDetailDTO : CourseDTO
    {
        public List<SectionDTO> Sections { get; set; } = new();
    }
}
//Input DTO for creating a new Course
public class CourseCreateDTO
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [StringLength(20)]
    public string CourseCode { get; set; } = "";
}

//PUT DTO for updating an existing Course
public class CourseUpdateDTO : CourseCreateDTO
{
}

