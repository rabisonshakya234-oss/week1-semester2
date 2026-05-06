using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Identity;

namespace week1.Entities
{
    public class User : IdentityUser
    {

        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;
        public string? Password { get; set; } 

        public string? gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }


    }
