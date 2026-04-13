using UserManagementApi.Models.Entities;

namespace UserManagementApi.Services.Interfaces;

public interface IEmailService
{
	Task SendResetPasswordEmail(string email, ResetPasswordToken resetToken);
	//Task means this method is asynchronous — it does work without blocking your app.
}
