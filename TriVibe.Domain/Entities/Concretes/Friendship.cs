using TriVibe.Domain.Entities.BaseEntities;
namespace TriVibe.Domain.Entities.Concretes;

public class Friendship : BaseEntity
{
	public Guid UserId { get; set; }
	public User User { get; set; }

	public Guid FriendId { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
