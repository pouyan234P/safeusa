namespace safeusa.application.DTO
{
    public class loginResultDTO
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }          // UTC; log in again after this
        public getUserDTO? User { get; set; }
        public List<string> Errors { get; set; } = new();

        public static loginResultDTO Ok(string token, DateTime expiresAt, getUserDTO user) =>
            new() { Success = true, Token = token, ExpiresAt = expiresAt, User = user };
        public static loginResultDTO Fail(params string[] errors) => new() { Success = false, Errors = errors.ToList() };
    }
}
