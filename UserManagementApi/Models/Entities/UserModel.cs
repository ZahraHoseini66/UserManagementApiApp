using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UserManagementApi.Models.Entities;

[Table("users")]
public class UserModel
{
    [Key]
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public DateTime CreateAt { get; set; }
    public int Role { get; set; }
    public string Email { get; set; }
    public bool IsDeleted { get; set; }
}
public enum UserRole
{
    Admin = 1,
    User = 0
}
