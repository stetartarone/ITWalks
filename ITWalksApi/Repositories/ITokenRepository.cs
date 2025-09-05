using Microsoft.AspNetCore.Identity;
using System.Runtime.InteropServices;

namespace ITWalksApi.Repositories
{
    public interface ITokenRepository
    {
        string CreateJWTToken(IdentityUser user, List<string> ruoli);
    }
}
