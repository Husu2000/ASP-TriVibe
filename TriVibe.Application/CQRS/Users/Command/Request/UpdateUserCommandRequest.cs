using MediatR;
using TriVibe.Application.CQRS.Users.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;
namespace TriVibe.Application.CQRS.Users.Command.Request;

public class UpdateUserCommandRequest : IRequest<ResponseModel<UpdateUserCommandResponse>>
{
	public Guid Id { get; set; }
	public string? UserName { get; set; }
	public string? FirstName { get; set; }
	public string? LastName { get; set; }
	public string? Email { get; set; }
	public string? Password { get; set; }
	public DateTime? BirthDate { get; set; }
}