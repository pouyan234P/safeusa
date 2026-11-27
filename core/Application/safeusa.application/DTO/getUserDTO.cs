namespace safeusa.application.DTO
{
    public class getUserDTO
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Name { get; set; } = "";
        public string family { get; set; } = "";
        public string Country { get; set; } = "";
        public string? PhoneNumber { get; set; }
        public DateTime Date { get; set; }
        public bool CurrentStatus { get; set; }
        public List<string> Roles { get; set; } = new();
        // Never return PasswordHash, SecurityStamp or other Identity fields.
    }
}
