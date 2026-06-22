using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AdoKt12.Data;

[Table("user_profiles")]
[PrimaryKey(nameof(Id))]
public class UserProfileEntity
{
	[Column("id")]
	public int Id { get; set; }

	[StringLength(50)]
	[Column("first_name")]
	public string? FirstName { get; set; }

	[StringLength(50)]
	[Column("last_name")]
	public string? LastName { get; set; }

	[Required]
	[Column("fk_user_id")]
	public int FkUserId { get; set; }

	public UserEntity? User { get; set; }
}
