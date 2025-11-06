using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Shared.Mongo.Interfaces;
using UsersService.Models;

namespace UsersService.Controllers
{
    [ApiController]
    [Route("api/users")]
    public sealed class UsersController : ControllerBase
    {
        private readonly IMongoRepository<User> _repo;

        public UsersController(IMongoRepository<User> repo) => _repo = repo;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
        {
            if(string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)) return BadRequest("Username and password are required");

            var exists = await _repo.Collection.Find(u => u.Username == request.Username).AnyAsync(ct);
            if (exists) return Conflict("Username already exists");

            var user = new User
            {
                Username = request.Username,
                Password = request.Password,
                Role = string.IsNullOrWhiteSpace(request.Role) ? "reader" : request.Role
            };

            await _repo.Insert(user, ct);
            return CreatedAtAction(nameof(GetById), new { id = user.Id.ToString() }, UserReponse.From(user));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id, CancellationToken ct)
        {
            var user = await _repo.Get(id, ct);
            return user is null ? NotFound() : Ok(UserReponse.From(user));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id, CancellationToken ct)
        {
            var ok = await _repo.Delete(id, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
