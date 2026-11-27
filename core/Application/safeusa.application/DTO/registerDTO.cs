namespace safeusa.application.DTO
{
    public class registerDTO
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string? Username { get; set; }      // falls back to Email if empty
        public string Name { get; set; } = "";
        public string family { get; set; } = "";
        public string Country { get; set; } = "";
        public string? phoneNumber { get; set; }
        public DateTime Date { get; set; }
        // No Role: the server assigns "Customer". Only an Admin can change roles.
    }
}
