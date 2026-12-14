using System.ComponentModel.DataAnnotations;

namespace CourseApi.Model
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

    }
}
