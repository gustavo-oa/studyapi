using MediatR;
using StudyApi.Application.Abstractions.Repositories;
using StudyApi.Application.Users.Models;
using System.Threading;
using System.Threading.Tasks;

namespace StudyApi.Application.Users.Commands.LoginUser
{
    public class LoginUserHandler : IRequestHandler<LoginUserCommand, LoginResponseDto>
    {
        private readonly IUserRepository _repo;

        public LoginUserHandler(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<LoginResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repo.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null)
                throw new Exception("Usuário não encontrado.");

            bool isValid = BCrypt.Net.BCrypt.Verify(request.Password, user.SenhaHash);
            if (!isValid)
                throw new Exception("Senha inválida.");

            // Retorna dados básicos — sem token
            return new LoginResponseDto(user.Id, user.Nome, user.Email, "");
        }
    }
}
