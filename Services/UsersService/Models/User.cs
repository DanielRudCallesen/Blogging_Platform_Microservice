using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Shared.Mongo.Interfaces;

namespace UsersService.Models
{
    public sealed class User : IEntity
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } = "reader";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }

    public sealed record CreateUserRequest(string Username, string Password, string Role);
    public sealed record UserReponse(string Id, string Username, string Role, DateTime CreatedAt)
    {
        public static UserReponse From(User u) => new(u.Id.ToString(), u.Username, u.Role, u.CreatedAt);
    }
}
