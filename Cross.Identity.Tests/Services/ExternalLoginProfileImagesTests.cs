namespace Cross.Identity.Tests.Services;

[TestFixture]
public class ExternalLoginProfileImagesTests : EFTestsBase
{
    private ExternalLoginProfileImages _sut = null!;

    [SetUp]
    public override void Setup()
    {
        base.Setup();
        _sut = new ExternalLoginProfileImages(Context);
    }

    [Test]
    public async Task GivenConnectedWithAvatar_WhenGetConnectedAsync_ThenReturnsProviderAsync()
    {
        var userAccountId = Guid.NewGuid();
        var googleId = SeedProvider("Google");
        AddToDb(new UserAccountEntity
        {
            IsActive = true,
            Id = userAccountId,
            Email = "owner@example.com",
            UserName = "owner",
            NormalizedUserName = "owner",
            CreatedAt = DateTime.UtcNow,
            SecurityStamp = Guid.NewGuid(),
            ConcurrencyStamp = Guid.NewGuid(),
        });
        AddToDb(new UserExternalLoginEntity
        {
            UserAccountId = userAccountId,
            UserAccount = null!,
            ProviderId = googleId,
            ProviderEntity = null!,
            ProviderUserId = "google-sub-1",
            ProviderEmail = "linked@gmail.com",
            AvatarUrl = "https://example.com/avatar.png",
            CreatedAt = DateTime.UtcNow,
            ConcurrencyStamp = Guid.NewGuid(),
        });

        var result = await _sut.GetConnectedAsync(userAccountId, CancellationToken.None);

        result.AccountEmail.Should().BeNull();
        result.Images.Should().ContainSingle();
        result.Images[0].Provider.Should().Be("Google");
        result.Images[0].AvatarUrl.Should().Be("https://example.com/avatar.png");
    }

    [Test]
    public async Task GivenOnlyProfileUrl_WhenGetConnectedAsync_ThenUsesProfileUrlFallbackAsync()
    {
        var userAccountId = Guid.NewGuid();
        var googleId = SeedProvider("Google");
        AddToDb(new UserAccountEntity
        {
            IsActive = true,
            Id = userAccountId,
            Email = "owner@example.com",
            CreatedAt = DateTime.UtcNow,
            SecurityStamp = Guid.NewGuid(),
            ConcurrencyStamp = Guid.NewGuid(),
        });
        AddToDb(new UserExternalLoginEntity
        {
            UserAccountId = userAccountId,
            UserAccount = null!,
            ProviderId = googleId,
            ProviderEntity = null!,
            ProviderUserId = "google-sub-2",
            ProfileUrl = "https://example.com/profile",
            CreatedAt = DateTime.UtcNow,
            ConcurrencyStamp = Guid.NewGuid(),
        });

        var result = await _sut.GetConnectedAsync(userAccountId, CancellationToken.None);

        result.AccountEmail.Should().BeNull();
        result.Images.Should().ContainSingle();
        result.Images[0].AvatarUrl.Should().Be("https://example.com/profile");
    }

    [Test]
    public async Task GivenConnectedWithoutUrls_WhenGetConnectedAsync_ThenImagesEmptyAsync()
    {
        var userAccountId = Guid.NewGuid();
        var googleId = SeedProvider("Google");
        AddToDb(new UserAccountEntity
        {
            IsActive = true,
            Id = userAccountId,
            Email = "owner@example.com",
            CreatedAt = DateTime.UtcNow,
            SecurityStamp = Guid.NewGuid(),
            ConcurrencyStamp = Guid.NewGuid(),
        });
        AddToDb(new UserExternalLoginEntity
        {
            UserAccountId = userAccountId,
            UserAccount = null!,
            ProviderId = googleId,
            ProviderEntity = null!,
            ProviderUserId = "google-sub-3",
            CreatedAt = DateTime.UtcNow,
            ConcurrencyStamp = Guid.NewGuid(),
        });

        var result = await _sut.GetConnectedAsync(userAccountId, CancellationToken.None);

        result.AccountEmail.Should().BeNull();
        result.Images.Should().BeEmpty();
    }

    [Test]
    public async Task GivenUnknownUser_WhenGetConnectedAsync_ThenImagesEmptyAsync()
    {
        var result = await _sut.GetConnectedAsync(Guid.NewGuid(), CancellationToken.None);

        result.AccountEmail.Should().BeNull();
        result.Images.Should().BeEmpty();
    }

    [Test]
    public async Task GivenEmptyUserId_WhenGetConnectedAsync_ThenThrowsValidationAsync()
    {
        await FluentActions.Invoking(() => _sut.GetConnectedAsync(Guid.Empty, CancellationToken.None))
            .Should().ThrowAsync<ValidationException>()
            .WithMessage("*UserAccountId*");
    }

    private short SeedProvider(string name)
    {
        var provider = new ProviderEntity
        {
            Name = name,
            Scheme = name.ToLowerInvariant(),
            IsEnabled = true,
            CreatedAt = DateTime.UtcNow,
        };
        AddToDb(provider);
        return provider.Id;
    }
}
