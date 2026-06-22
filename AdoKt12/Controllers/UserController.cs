using AdoKt12.Data;
using AdoKt12.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdoKt12.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : Controller
{
	private readonly AppDbContext _context;

	public UserController(AppDbContext context)
	{
		_context = context;
	}

	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<UserDto>), 200)]
	public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
	{
		return await _context.Users
			.AsNoTracking()
			.Include(u => u.Profile)
			.Select(x => new UserDto
			{
				Id = x.Id,
				Username = x.Username,
				Email = x.Email,
				FirstName = x.Profile != null ? x.Profile.FirstName : null,
				LastName = x.Profile != null ? x.Profile.LastName : null,
			})
			.ToListAsync();
	}

	[HttpGet("{id:int}")]
	[ProducesResponseType(404)]
	[ProducesResponseType(typeof(UserDto), 200)]
	public async Task<ActionResult<UserDto>> GetUser(int id)
	{
		var user = await _context.Users
			.Include(u => u.Profile)
			.FirstOrDefaultAsync(u => u.Id == id);

		if (user == null)
		{
			return NotFound("Not found user");
		}

		var userDto = new UserDto
		{
			Id = user.Id,
			Username = user.Username,
			Email = user.Email,
			FirstName = user.Profile?.FirstName,
			LastName = user.Profile?.LastName,
		};

		return Ok(userDto);
	}

	[HttpPost]
	[ProducesResponseType(typeof(UserDto), 201)]
	public async Task<ActionResult<UserDto>> CreateUser(UserCreateUpdateDto userDto)
	{
		var user = new UserEntity
		{
			Username = userDto.Username,
			Email = userDto.Email,
			Profile = new UserProfileEntity
			{
				FirstName = userDto.FirstName,
				LastName = userDto.LastName,
			},
		};

		_context.Users.Add(user);
		await _context.SaveChangesAsync();

		var createdUserDto = new UserDto
		{
			Id = user.Id,
			Username = user.Username,
			Email = user.Email,
			FirstName = user.Profile.FirstName,
			LastName = user.Profile.LastName,
		};

		return CreatedAtAction(nameof(GetUser), new { id = user.Id }, createdUserDto);
	}

	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	[HttpPut("{id:int}")]
	public async Task<IActionResult> UpdateUser(int id, UserCreateUpdateDto userDto)
	{
		var user = await _context.Users
			.Include(u => u.Profile)
			.FirstOrDefaultAsync(u => u.Id == id);

		if (user == null)
		{
			return NotFound("Not found user");
		}

		user.Username = userDto.Username;
		user.Email = userDto.Email;

		if (user.Profile != null)
		{
			user.Profile.FirstName = userDto.FirstName;
			user.Profile.LastName = userDto.LastName;
		}
		else
		{
			user.Profile = new UserProfileEntity
			{
				FirstName = userDto.FirstName,
				LastName = userDto.LastName,
			};
		}

		try
		{
			await _context.SaveChangesAsync();
		}
		catch (DbUpdateConcurrencyException)
		{
			if (!UserExists(id))
			{
				return NotFound();
			}

			throw;
		}

		return NoContent();
	}

	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	[HttpDelete("{id:int}")]
	public async Task<IActionResult> DeleteUser(int id)
	{
		var user = await _context.Users.FindAsync(id);
		if (user == null)
		{
			return NotFound("Not found user");
		}

		_context.Users.Remove(user);
		await _context.SaveChangesAsync();

		return NoContent();
	}

	private bool UserExists(int id)
	{
		return _context.Users.Any(e => e.Id == id);
	}
}
