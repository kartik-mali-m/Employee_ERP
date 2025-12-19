using Employee_ERP.Models;

namespace Employee_ERP.Helpers
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}


