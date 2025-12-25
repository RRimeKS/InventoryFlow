using MediatR;

namespace InventoryFlow.Auth.Api.Features.Auth.Commands.Register
{
    public class RegisterCommand : IRequest<Guid>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }
}
