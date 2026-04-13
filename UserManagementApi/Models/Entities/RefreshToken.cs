using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace UserManagementApi.Models.Entities;

[Table("RefreshTokens")]
public class RefreshToken
{
    [Key]
    public int Id { get; set; }
    public string Token { get; set; }
    public int UserId { get; set; }
    public DateTime ExpireAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime CreateAt { get; set; }
}
