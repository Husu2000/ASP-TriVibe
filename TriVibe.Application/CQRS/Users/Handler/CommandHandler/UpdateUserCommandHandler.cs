using MediatR;
using Microsoft.Extensions.Configuration;
using TriVibe.Application.CQRS.Users.Command.Response;
using TriVibe.Application.CQRS.Users.Command.Request;
using TriVibe.Common.Extensions;
using TriVibe.Common.GlobalResponse.Generics;
using TriVibe.Repository.Common;
namespace TriVibe.Application.CQRS.Users.Handler.CommandHandler;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommandRequest, ResponseModel<UpdateUserCommandResponse>>
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IConfiguration configuration;
	public UpdateUserCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
	{
		_unitOfWork = unitOfWork;
		this.configuration = configuration;
	}

	public async Task<ResponseModel<UpdateUserCommandResponse>> Handle(UpdateUserCommandRequest request, CancellationToken cancellationToken)
	{
		var user = await _unitOfWork.Users.GetByIdAsync(request.Id);
		if (user == null || user.IsDeleted)
		{
			throw new Exception("User not found");
		}
		user.UserName = request.UserName ?? user.UserName;
		user.FirstName = request.FirstName ?? user.FirstName;
		user.LastName = request.LastName ?? user.LastName;
		user.Email = request.Email ?? user.Email;
		user.BirthDate = request.BirthDate ?? user.BirthDate;
		if (!string.IsNullOrEmpty(request.Password))
		{

			user.PasswordHash = PasswordHasher.ComputeStringToSha256Hash(request.Password);
		}
		user.UpdatedDate = DateTime.Now;
		await _unitOfWork.Users.UpdateAsync(user);
		await _unitOfWork.SaveChangeAsync();

		var response = new UpdateUserCommandResponse
		{
			Id = user.Id,
			UserName = user.UserName,
			FirstName = user.FirstName,
			LastName = user.LastName,
			Email = user.Email,
			BirthDate = user.BirthDate,
			PasswordHash = user.PasswordHash
		};
		return new ResponseModel<UpdateUserCommandResponse>(response);
	}
}
