namespace Cross.Identity.Services.ExternalOAuth;

/// <summary>
/// Lean read of connected OAuth avatar URLs for host profile UI (for example Users/Get).
/// Host must authorize <c>userAccountId</c> before calling.
/// Full provider overview / unlink rules stay on <c>IExternalLoginService.GetAllAsync</c> (internal) and the ExternalLoginGetAll flow.
/// </summary>
public interface IExternalLoginProfileImages
{
    /// <summary>
    /// Returns connected providers that have an avatar or profile URL.
    /// <see cref="ExternalLoginProfileImagesDto.AccountEmail"/> is always null on this lean path;
    /// use communication endpoints or ExternalLoginGetAll for account email.
    /// </summary>
    /// <param name="userAccountId">Local user account id (host must authorize the caller for this account).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Connected image options (<c>AccountEmail</c> unset).</returns>
    /// <exception cref="FluentValidation.ValidationException">UserAccountId is empty.</exception>
    Task<ExternalLoginProfileImagesDto> GetConnectedAsync(
        Guid userAccountId,
        CancellationToken cancellationToken = default);
}
