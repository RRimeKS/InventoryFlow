using InventoryFlow.Auth.Api.Dtos;
using MediatR;

namespace InventoryFlow.Auth.Api.Features.Auth.Commands.Login
{
    public class LoginCommand : IRequest<AuthResponseDto>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
