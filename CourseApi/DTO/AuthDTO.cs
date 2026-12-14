using System.ComponentModel.DataAnnotations;

namespace CourseApi.DTO
{
    public class AuthDTO
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = "";
        [Required, StringLength(100)]
        public string Password { get; set; } = "";
    }
}

public class LoginDTO
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Required, StringLength(100)]
    public string Password { get; set; } = "";
}
