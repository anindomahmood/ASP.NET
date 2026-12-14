using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;    

namespace CourseApi.Model
{
    public class Section
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, StringLength(20)]
        public string Room { get; set; } = "";

        //One Section belongs to one Course
        //Foreign Key + Navigation Property
        public int CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
