namespace safeusa.application.DTO
{
    // User edits their own profile. Email and password changes go through Identity.
    public class updateUserDTO
    {
        public string Name { get; set; } = "";
        public string family { get; set; } = "";
        public string Country { get; set; } = "";
        public string? PhoneNumber { get; set; }
    }
}
