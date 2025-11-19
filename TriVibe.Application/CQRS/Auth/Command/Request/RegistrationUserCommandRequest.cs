using MediatR;
using TriVibe.Application.CQRS.Auth.Command.Response;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Domain.Entities.Enums;

namespace TriVibe.Application.CQRS.Auth.Command.Request;

public class RegistrationUserCommandRequest: IRequest<ResponseModel<RegistrationUserCommandResponse>>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public UserRole UserType { get; set; }


}