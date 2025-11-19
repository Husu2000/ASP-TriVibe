using TriVibe.Domain.Entities.BaseEntities;
using TriVibe.Domain.Entities.DTOs;

namespace TriVibe.Domain.Entities.Concretes;

public class FriendRequest : BaseEntity
{
    public string FriendUserName {get; set;}
    public bool IsAccepted { get; set; }
    public User User { get; set; }
    public Guid UserId { get; set; }

}
