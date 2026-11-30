namespace Cross.Identity.Dtos;

/// <summary>
/// Lean result of <see cref="Services.ExternalOAuth.IExternalLoginProfileImages.GetConnectedAsync"/>:
/// connected OAuth avatar options (<c>AccountEmail</c> unset on this path).
/// </summary>
public sealed class ExternalLoginProfileImagesDto
{
    /// <summary>
    /// Reserved for hosts that combine this DTO with other reads.
    /// Lean <c>GetConnectedAsync</c> leaves this unset.
    /// </summary>
    public string? AccountEmail { get; init; }

    /// <summary>
    /// Connected providers that have a non-empty avatar or profile URL
    /// (<c>AvatarUrl ?? ProfileUrl</c>, same fallback as overview mapping).
    /// </summary>
    public IReadOnlyList<ExternalProfileImageDto> Images { get; init; } =
        Array.Empty<ExternalProfileImageDto>();
}

/// <summary>
/// One connected OAuth provider avatar option for host profile-image UI.
/// </summary>
public sealed class ExternalProfileImageDto
{
    /// <summary>Provider key (for example <c>Google</c>, <c>Microsoft</c>).</summary>
    public required string Provider { get; init; }

    /// <summary>Avatar URL (<c>AvatarUrl ?? ProfileUrl</c> from <c>UsersExternalLogins</c>).</summary>
    public required string AvatarUrl { get; init; }
}
