using System.Diagnostics.Contracts;

namespace week1.DTOS.Response
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; } 
        
        public string? Token { get; set; }
    }
}