using TriVibe.Domain.Entities.BaseEntities;

namespace TriVibe.Domain.Entities.DTOs;

public class FriendDTO:BaseDTO
{

    public string UserName { get; set; }
    public bool Gender { get; set; }


}
