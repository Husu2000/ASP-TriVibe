using MediatR;
using TriVibe.Application.CQRS.Auth.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;

namespace TriVibe.Application.CQRS.Auth.Command.Request;

public class LoginUserCommandRequest: IRequest<ResponseModel<LoginUserCommandResponse>>
{
    public string Email { get; set; }
    public string Password { get; set; }
}
