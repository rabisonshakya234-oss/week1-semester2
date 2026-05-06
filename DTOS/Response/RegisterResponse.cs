namespace week1.DTOS.Response
{
    public  class RegisterResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
    }
}