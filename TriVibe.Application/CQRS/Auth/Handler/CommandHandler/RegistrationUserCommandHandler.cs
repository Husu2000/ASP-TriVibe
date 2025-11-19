using MediatR;
using Microsoft.Extensions.Configuration;
using TriVibe.Application.CQRS.Auth.Command.Request;
using TriVibe.Application.CQRS.Auth.Command.Response;
using TriVibe.Common.Extensions;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Domain.Entities.Concretes;
using TriVibe.Repository.Common;

namespace TriVibe.Application.CQRS.Auth.Handler.CommandHandler;

public class RegistrationUserCommandHandler : IRequestHandler<RegistrationUserCommandRequest, ResponseModel<RegistrationUserCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    public RegistrationUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<ResponseModel<RegistrationUserCommandResponse>> Handle(RegistrationUserCommandRequest request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
        if (user != null)
            throw new Exception("This email is already registered");
        var hashedPassword = PasswordHasher.ComputeStringToSha256Hash(request.Password);
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.UserName,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = hashedPassword,
        };
        await _unitOfWork.Users.RegisterAsync(newUser);
        await _unitOfWork.SaveChangeAsync();
        var response = new RegistrationUserCommandResponse
        {
            Id = newUser.Id,
            Firstname = newUser.FirstName,
            Lastname = newUser.LastName,
            Email = newUser.Email,
            UserName = newUser.UserName,
            PhoneNumber = newUser.PhoneNumber
        };
        return new ResponseModel<RegistrationUserCommandResponse>(response);
    }
}
