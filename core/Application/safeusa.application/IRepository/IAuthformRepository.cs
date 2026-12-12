<<<<<<< HEAD
﻿using safeusa.application.DTO.User;
=======
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779
using safeusa.domain;

namespace safeusa.application.IRepository
{
    /// <summary>Users, passwords and roles, implemented with ASP.NET Core Identity (UserManager / SignInManager).</summary>
    public interface IAuthformRepository
    {
        /// <summary>Creates the user with a hashed password and adds the role. Returns the errors; empty = success.</summary>
        Task<List<string>> register(User user, string password, string role);

        Task<User?> findByEmail(string email);
        Task<User?> findById(int id);

        /// <summary>Checks the password. 5 wrong passwords lock the account for 5 minutes.</summary>
        Task<passwordCheckResult> checkPassword(User user, string password);

        Task<IList<string>> getRoles(User user);
        Task<bool> roleExists(string role);
        Task<List<string>> addToRole(User user, string role);

        Task<List<string>> changePassword(User user, string currentPassword, string newPassword);
        Task<List<string>> update(User user);
    }

    public enum passwordCheckResult
    {
        Success,
        WrongPassword,
        LockedOut
    }
}
