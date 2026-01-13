using MediatR;
using StudyApi.Application.Abstractions.Repositories;
using StudyApi.Application.Users.Models;
using StudyApi.Domain.Entities;
using BCrypt.Net;
using System;
using System.Threading;
using System.Threading.Tasks;


namespace StudyApi.Application.Users.Commands
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUserRepository _repo;

        public CreateUserHandler(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            // Verifica se já existe usuário com mesmo email
            var existing = await _repo.GetByEmailAsync(request.Email, cancellationToken);
            if (existing != null)
                throw new InvalidOperationException("Já existe um usuário com esse email.");

            // Cria usuário usando o construtor da entidade Domain
            var entity = new User(
                request.Nome,
                request.Email,
                HashPassword(request.Password)
            );

            // Salva no banco
            var id = await _repo.CreateAsync(entity, cancellationToken);

            // Retorna DTO
            return new UserDto(
                entity.Id,
                entity.Nome,
                entity.Email,
                entity.IsActive,
                entity.CreateDate,
                entity.UpdateDate
            );
        }

        private static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
    }
}
