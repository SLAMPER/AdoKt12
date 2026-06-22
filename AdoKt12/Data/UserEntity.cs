using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AdoKt12.Data;

[Table("users")]
[PrimaryKey(nameof(Id))]
public class UserEntity
{
	[Column("id")]
	public int Id { get; set; }

	[Required(ErrorMessage = "User name is required")]
	[StringLength(50)]
	[Column("user_name")]
	public string Username { get; set; } = string.Empty;

	[Required(ErrorMessage = "Email is required")]
	[EmailAddress(ErrorMessage = "Invalid email")]
	[StringLength(100)]
	[Column("email")]
	public string Email { get; set; } = string.Empty;

	public UserProfileEntity? Profile { get; set; }
}
