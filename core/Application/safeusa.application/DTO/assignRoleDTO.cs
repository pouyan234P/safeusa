namespace safeusa.application.DTO
{
    // Admin only: add a user to a role.
    public class assignRoleDTO
    {
        public int UserId { get; set; }
        public string RoleName { get; set; } = "";
    }
}
