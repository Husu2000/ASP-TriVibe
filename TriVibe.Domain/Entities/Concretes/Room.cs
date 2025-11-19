using TriVibe.Domain.Entities.BaseEntities;

namespace TriVibe.Domain.Entities.Concretes;

public class Room : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string VideoLink { get; set; }
    public string RoomPassword { get; set; }
    public string RoomCode { get; set; }
    public int Capacity { get; set; }
    public bool Visibility { get; set; } = true;
    public List<User> Users { get; set; }
    public Guid RoomLeaderId { get; set; }

}
