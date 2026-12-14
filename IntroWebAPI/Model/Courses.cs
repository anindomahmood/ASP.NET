using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntroWebAPI.Model
{
    [Table("Courses")]
    public class Courses
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Credit { get; set; } = string.Empty;
    
        
    }
}