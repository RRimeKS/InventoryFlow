using InventoryFlow.Auth.Api.Dtos;
using InventoryFlow.Auth.Api.Entities;
using InventoryFlow.Auth.Api.Repositories;
using InventoryFlow.Auth.Api.Services;
using MediatR;

namespace InventoryFlow.Auth.Api.Features.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
    {
        private readonly IRepository<User> _repository;
        private readonly IJwtService _jwtService;

        public LoginCommandHandler(IRepository<User> repository, IJwtService jwtService)
        {
            _repository = repository;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // Kullanıcıyı bul
            var user = await _repository.GetFirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
            {
                throw new UnauthorizedAccessException("Email veya şifre hatalı.");
            }

            // Kullanıcı aktif mi?
            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException("Hesabınız aktif değil.");
            }

            // Şifreyi doğrula
            var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException("Email veya şifre hatalı.");
            }

            // JWT token oluştur
            var token = _jwtService.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role
            };
        }
    }
}
