using Microsoft.AspNetCore.Mvc;
using PagamentosApi.Models;
using PagamentosApi.Services;
using PagamentosApi.DTOs;
using Microsoft.AspNetCore.Authorization;


namespace PagamentosApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAll()
        {
            var users = await _userService.GetAllAsync();

            var response = users.Select(u => new
            {
                u.Id,
                u.UserName,
                u.Email,
                u.Active
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<User>> Create([FromBody] UserDto dto)
        {
            var created = await _userService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, new
            {
                created.Id,
                created.UserName,
                created.Email,
                created.Active
            });
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost("verify")]
        public async Task<ActionResult> VerifyPassword([FromQuery] int id, [FromQuery] string password)
        {
            var valid = await _userService.VerifyPasswordAsync(id, password);
            return Ok(new { valid });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserDto dto)
        {
            var result = await _userService.UpdateAsync(id, dto);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
