namespace Cross.Identity.Services.ExternalOAuth;

/// <summary>
/// Lean EF read for connected OAuth avatars. Skips provider catalog merge and CanUnlink email rules.
/// </summary>
internal sealed class ExternalLoginProfileImages : IExternalLoginProfileImages
{
    private readonly IdentityContext _context;

    public ExternalLoginProfileImages(IdentityContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<ExternalLoginProfileImagesDto> GetConnectedAsync(
        Guid userAccountId,
        CancellationToken cancellationToken = default)
    {
        if (userAccountId == Guid.Empty)
            throw new ValidationException("UserAccountId is required to list external profile images.");

        // Single round-trip: avatars only. AccountEmail is omitted — hosts that need email
        // use ICommunicationEndpointService (Users/Get) or ExternalLoginGetAll overview.
        var rows = await _context.UsersExternalLogins
            .AsNoTracking()
            .Where(x => x.UserAccountId == userAccountId)
            .Where(x => x.AvatarUrl != null || x.ProfileUrl != null)
            .Select(x => new
            {
                Provider = x.ProviderEntity.Name,
                AvatarUrl = x.AvatarUrl ?? x.ProfileUrl,
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var images = rows
            .Where(x => !string.IsNullOrWhiteSpace(x.AvatarUrl))
            .Select(x => new ExternalProfileImageDto
            {
                Provider = x.Provider,
                AvatarUrl = x.AvatarUrl!,
            })
            .ToList();

        return new ExternalLoginProfileImagesDto
        {
            AccountEmail = null,
            Images = images,
        };
    }
}
