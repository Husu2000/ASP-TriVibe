using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MediatR;
using Microsoft.Extensions.Configuration;
using TriVibe.Application.CQRS.Auth.Command.Request;
using TriVibe.Application.CQRS.Auth.Command.Response;
using TriVibe.Common.Extensions;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Domain.Helpers;
using TriVibe.Repository.Common;

namespace TriVibe.Application.CQRS.Auth.Handler.CommandHandler;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommandRequest, ResponseModel<LoginUserCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration configuration;
     
    public LoginUserCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        this.configuration = configuration;
    }
    public async Task<ResponseModel<LoginUserCommandResponse>> Handle(LoginUserCommandRequest request, CancellationToken cancellationToken)
    {
        var loginProvider = Guid.NewGuid().ToString();  //muxtelif brauzerlerde login olma
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
        var hashedPassword = PasswordHasher.ComputeStringToSha256Hash(request.Password);
        if (user == null || user.PasswordHash != hashedPassword)
            throw new Exception("Email or Password is incorrect");
        var authClaims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FirstName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("LoginProvider", loginProvider),
            // Add role claim so JWT contains user's role (e.g. "Admin" or "User")
            new Claim(ClaimTypes.Role, user.Role ?? "User")
        };
        var token = TokenService.CreateToken(authClaims, configuration);
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        var response = new LoginUserCommandResponse
        {
            Token = tokenString,
            ExpiredDate = token.ValidTo,
        };
        return new ResponseModel<LoginUserCommandResponse>(response);
    }
}
