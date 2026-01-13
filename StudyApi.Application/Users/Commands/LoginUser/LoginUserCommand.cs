using MediatR;
using StudyApi.Application.Users.Models;

namespace StudyApi.Application.Users.Commands.LoginUser;

public record LoginUserCommand(string Email, string Password) : IRequest<LoginResponseDto>;
