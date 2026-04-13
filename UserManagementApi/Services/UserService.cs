using Microsoft.AspNetCore.Identity;
using UserManagementApi.Models.Entities;

namespace UserManagementApi.Services
{
    public class UserService
    {
		public string HashePassword(UserModel user , string password)
		{ 
		var hasher = new PasswordHasher<UserModel>();
		return hasher.HashPassword(user, password);
			// To verify the password when the user tries to login:
			// Example usage (for demonstration only):
			// var verificationResult = hasher.VerifyHashedPassword(user, user.Password, "4563");
			// verificationResult is of type PasswordVerificationResult, not string

		}

	}
}
