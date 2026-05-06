using System.ComponentModel.DataAnnotations;

namespace week1.DTOS.Request
{
    public class LoginDTOs
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }
}