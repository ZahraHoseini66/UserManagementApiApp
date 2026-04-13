using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagementApi.Models.DTOs;

[NotMapped]
public class ResetPasswordRequest
{
	
		public string ResetToken { get; set; }
		public string Username { get; set; }
		public string NewPassword { get; set; }
	
}
