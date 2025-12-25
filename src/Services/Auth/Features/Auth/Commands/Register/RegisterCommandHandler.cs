using InventoryFlow.Auth.Api.Entities;
using InventoryFlow.Auth.Api.Repositories;
using MediatR;

namespace InventoryFlow.Auth.Api.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Guid>
    {
        private readonly IRepository<User> _repository;

        public RegisterCommandHandler(IRepository<User> repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            // Email zaten kayıtlı mı kontrol et
            var existingUser = await _repository.GetFirstOrDefaultAsync(u => u.Email == request.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Bu email adresi zaten kayıtlı.");
            }

            // Şifreyi hashle
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Email = request.Email,
                PasswordHash = passwordHash,
                FullName = request.FullName,
                Role = "User" // Varsayılan rol
            };

            await _repository.AddAsync(user);

            return user.Id;
        }
    }
}
