using Microsoft.AspNetCore.Identity;
using safeusa.application.IRepository;
using safeusa.domain;

namespace safeusa.Persistence.Repository
{
    public class AuthformRepository : IAuthformRepository
    {
        private readonly UserManager<User> _users;
        private readonly SignInManager<User> _signIn;
        private readonly RoleManager<Role> _roles;

        public AuthformRepository(UserManager<User> users, SignInManager<User> signIn, RoleManager<Role> roles)
        {
            _users = users;
            _signIn = signIn;
            _roles = roles;
        }

        public async Task<List<string>> register(User user, string password, string role)
        {
            var created = await _users.CreateAsync(user, password);      // hashes the password
            if (!created.Succeeded) return Errors(created);

            var added = await _users.AddToRoleAsync(user, role);
            if (!added.Succeeded)
            {
                await _users.DeleteAsync(user);                           // don't leave a user without a role
                return Errors(added);
            }
            return new();
        }

        public Task<User?> findByEmail(string email) => _users.FindByEmailAsync(email);

        public Task<User?> findById(int id) => _users.FindByIdAsync(id.ToString());

        public async Task<passwordCheckResult> checkPassword(User user, string password)
        {
            // Counts failed attempts and locks the account after too many (options in persistenceServicesRegistration).
            var result = await _signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
            if (result.IsLockedOut) return passwordCheckResult.LockedOut;
            return result.Succeeded ? passwordCheckResult.Success : passwordCheckResult.WrongPassword;
        }

        public Task<IList<string>> getRoles(User user) => _users.GetRolesAsync(user);

        public Task<bool> roleExists(string role) => _roles.RoleExistsAsync(role);

        public async Task<List<string>> addToRole(User user, string role) => Errors(await _users.AddToRoleAsync(user, role));

        public async Task<List<string>> changePassword(User user, string currentPassword, string newPassword) =>
            Errors(await _users.ChangePasswordAsync(user, currentPassword, newPassword));

        public async Task<List<string>> update(User user) => Errors(await _users.UpdateAsync(user));

        private static List<string> Errors(IdentityResult result) =>
            result.Succeeded ? new() : result.Errors.Select(e => e.Description).ToList();
    }
}
