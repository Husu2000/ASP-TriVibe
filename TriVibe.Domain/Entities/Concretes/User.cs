using NUlid;
using TriVibe.Domain.Entities.BaseEntities;
using TriVibe.Domain.Entities.DTOs;
using System.ComponentModel.DataAnnotations;
using ServiceStack.DataAnnotations;

namespace TriVibe.Domain.Entities.Concretes;

public class User:BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    [Unique]
    public string UserName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string PhoneNumber { get; set; }
    public bool Gender { get; set; }
    public DateTime BirthDate { get; set; }
    public Room Room { get; set; }
    public Guid? RoomId { get; set; }
    public List<Friendship> Friendships { get; set; }
    public List<FriendRequest> FriendRequests { get; set; }

    // Role property added to support role-based access control.
    // Default to "User". Use "Admin" for elevated privileges.
    public string Role { get; set; } = "User";
}
