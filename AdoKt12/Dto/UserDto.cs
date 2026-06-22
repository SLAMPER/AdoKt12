using System.ComponentModel.DataAnnotations;

namespace AdoKt12.Dto;

public class UserDto
{
	public int Id { get; set; }
	public string Username { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string? FirstName { get; set; }
	public string? LastName { get; set; }
}

public class UserCreateUpdateDto
{
	[Required(ErrorMessage = "User name is required")]
	[StringLength(50)]
	public string Username { get; set; } = string.Empty;

	[Required(ErrorMessage = "Email is required")]
	[EmailAddress(ErrorMessage = "Invalid email")]
	[StringLength(100)]
	public string Email { get; set; } = string.Empty;

	[StringLength(50)]
	public string? FirstName { get; set; }

	[StringLength(50)]
	public string? LastName { get; set; }
}
