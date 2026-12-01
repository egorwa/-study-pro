using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using StudyPro.Models;

namespace StudyPro.Features.Account;

public sealed class ApplicationUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser>
{
    public ApplicationUserClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        IOptions<IdentityOptions> optionsAccessor)
        : base(userManager, optionsAccessor)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        var existingNameClaim = identity.FindFirst(ClaimTypes.Name);
        if (existingNameClaim is not null)
            identity.RemoveClaim(existingNameClaim);

        identity.AddClaim(new Claim(ClaimTypes.Name, $"{user.Name} {user.LastName}".Trim()));
        return identity;
    }
}
