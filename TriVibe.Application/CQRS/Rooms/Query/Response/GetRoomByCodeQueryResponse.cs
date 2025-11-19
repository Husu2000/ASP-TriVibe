namespace TriVibe.Application.CQRS.Rooms.Query.Response;

public class GetRoomByCodeQueryResponse
{
 public Guid Id { get; set; }
 public string Name { get; set; }
 public string RoomCode { get; set; }
 public int Capacity { get; set; }
}
