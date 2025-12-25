using InventoryFlow.Auth.Api.Entities;

namespace InventoryFlow.Auth.Api.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
