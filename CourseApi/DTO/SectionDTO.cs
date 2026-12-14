using System.ComponentModel.DataAnnotations;

namespace CourseApi.DTO
{
    public class SectionDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Room { get; set; } = "";
        public int CourseId { get; set; }
    }
}

//Create DTO for Section
public class SectionCreateDTO
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Required, StringLength(20)]
    public string Room { get; set; } = "";

}

public class SectionUpdateDTO : SectionCreateDTO
{
   
}

