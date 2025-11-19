namespace TriVibe.Application.CQRS.Auth.Command.Response;

public class RegistrationUserCommandResponse
{
    public Guid Id { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Token { get; set; }
}
