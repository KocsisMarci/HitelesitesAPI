using Duende.IdentityServer.Extensions;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using HitelesitesAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HitelesitesIdentity
{
    public class HitelesitesProfileService : IProfileService
    {
        private readonly HitelesitContext _context;

        public HitelesitesProfileService(HitelesitContext context)
        {
            _context = context;
        }

        public Task GetProfileDataAsync(ProfileDataRequestContext context)
            => GetProfileDataAsync(context, CancellationToken.None);

        public async Task GetProfileDataAsync(ProfileDataRequestContext context, CancellationToken ct)
        {
            if (!TryGetUserId(context.Subject, out int userId)) return;

            // Csak a szükséges két mezőt kérjük le a DB-ből (nem töltjük be a jelszó hash-t)
            var userData = await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new { u.LoginName, u.Status })
                .FirstOrDefaultAsync(ct);

            if (userData == null) return;

            context.IssuedClaims.AddRange(
            [
                new Claim("name", userData.LoginName),
            new Claim("role", userData.Status)
            ]);
        }

        public Task IsActiveAsync(IsActiveContext context)
            => IsActiveAsync(context, CancellationToken.None);

        public async Task IsActiveAsync(IsActiveContext context, CancellationToken ct)
        {
            if (!TryGetUserId(context.Subject, out int userId))
            {
                context.IsActive = false;
                return;
            }

            // Gyors SQL EXISTS ellenőrzés a teljes rekord betöltése nélkül
            context.IsActive = await _context.Users
                .AnyAsync(u => u.Id == userId && u.Active, ct);
        }

        private static bool TryGetUserId(ClaimsPrincipal subject, out int userId)
            => int.TryParse(subject.GetSubjectId(), out userId);
    }

}
