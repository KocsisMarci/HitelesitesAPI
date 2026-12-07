using Argon2Sharp;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Validation;
using HitelesitesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesIdentity
{
    public class HitelesitesPasswordValidator : IResourceOwnerPasswordValidator
    {
        HitelesitContext _context;
        public HitelesitesPasswordValidator(HitelesitContext context)
        {
            _context = context;
        }



        public async Task ValidateAsync(ResourceOwnerPasswordValidationContext context)
        {
            User? user = await _context.Users.FirstOrDefaultAsync(u => u.LoginName == context.UserName);

            // Ellenőrizd a paraméterek sorrendjét a VerifyPhcString definíciójában!
            if (user == null || !user.Active || !Argon2PhcFormat.VerifyPhcString(context.Password, user.Hash).IsValid)
            {
                context.Result = new GrantValidationResult(
                    TokenRequestErrors.InvalidGrant,
                    "Hibás felhasználónév vagy jelszó.");
                return;
            }

            context.Result = new GrantValidationResult(
                subject: user.Id.ToString(),
                authenticationMethod: "custom_argon2");
        }

        public Task ValidateAsync(ResourceOwnerPasswordValidationContext context, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
    
}
