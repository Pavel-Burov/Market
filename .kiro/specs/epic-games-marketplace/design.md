# Epic Games Marketplace MVP Architecture Design

## Overview

The Epic Games and Fortnite account marketplace MVP is built using Clean Architecture with ASP.NET Core 9. The architecture is divided into four main layers: Domain, Application, Infrastructure, and API. The system uses a modular approach with separation by domain areas and includes a comprehensive influencer referral system.

## Architecture

### Project Structure

```
EpicGamesMarketplace/
├── src/
│   ├── EpicGamesMarketplace.Domain/           # Domain layer
│   │   ├── Entities/                          # Domain entities
│   │   ├── ValueObjects/                      # Value objects
│   │   ├── Enums/                            # Enumerations
│   │   ├── Interfaces/                       # Repository interfaces
│   │   └── Events/                           # Domain events
│   │
│   ├── EpicGamesMarketplace.Application/      # Application layer
│   │   ├── Common/                           # Common components
│   │   │   ├── Interfaces/                   # Service interfaces
│   │   │   ├── Models/                       # DTOs and models
│   │   │   ├── Mappings/                     # AutoMapper profiles
│   │   │   └── Behaviors/                    # MediatR behaviors
│   │   ├── Features/                         # Features by modules
│   │   │   ├── Auth/                         # Authentication
│   │   │   ├── Users/                        # User management
│   │   │   ├── Accounts/                     # Account listings
│   │   │   ├── Payments/                     # Payment processing
│   │   │   ├── Referrals/                    # Influencer referrals
│   │   │   └── Admin/                        # Administration
│   │   └── Services/                         # Application services
│   │
│   ├── EpicGamesMarketplace.Infrastructure/   # Infrastructure layer
│   │   ├── Data/                             # Data access
│   │   │   ├── Contexts/                     # DbContext
│   │   │   ├── Configurations/               # EF configurations
│   │   │   ├── Repositories/                 # Repository implementations
│   │   │   └── Migrations/                   # Database migrations
│   │   ├── Services/                         # External services
│   │   ├── Caching/                          # Redis caching
│   │   ├── Messaging/                        # RabbitMQ + MassTransit
│   │   └── Identity/                         # JWT and authentication
│   │
│   └── EpicGamesMarketplace.API/              # API layer
│       ├── Controllers/                      # API controllers
│       ├── Middleware/                       # Custom middleware
│       ├── Filters/                          # Action filters
│       ├── Extensions/                       # Service extensions
│       └── Configuration/                    # Configuration setup
│
└── tests/                                    # Test projects
    ├── EpicGamesMarketplace.UnitTests/
    ├── EpicGamesMarketplace.IntegrationTests/
    └── EpicGamesMarketplace.ArchitectureTests/
```

### Technology Stack

- **Framework**: ASP.NET Core 9
- **Database**: PostgreSQL with Entity Framework Core + Dapper for complex queries
- **Caching**: Redis (StackExchange.Redis)
- **Messaging**: RabbitMQ + MassTransit
- **Search**: PostgreSQL Full-Text Search
- **Authentication**: JWT + Refresh Tokens + API Keys
- **Mapping**: AutoMapper
- **Validation**: FluentValidation
- **Mediator**: MediatR

## Components and Interfaces

### Domain Entities

```csharp
// User entity with balance for referral payouts
public class User : BaseEntity
{
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public UserRole Role { get; set; }
    public decimal Balance { get; set; }
    public UserProfile Profile { get; set; }
    public List<ApiKey> ApiKeys { get; set; }
    
    // Influencer-specific properties
    public bool IsInfluencer { get; set; }
    public decimal CommissionRate { get; set; }
    public List<PromoCode> PromoCodes { get; set; }
    public List<TrackedDomain> TrackedDomains { get; set; }
}

// Account listing with referral tracking
public class AccountListing : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public AccountCategory Category { get; set; }
    public AccountStatus Status { get; set; }
    public Guid SellerId { get; set; }
    public EpicAccountData EpicData { get; set; }
    public FortniteAccountData FortniteData { get; set; }
    public List<Screenshot> Screenshots { get; set; }
    public List<Tag> Tags { get; set; }
    
    // Referral tracking - which promo code was used when creating this listing
    public Guid? PromoCodeId { get; set; }
    public PromoCode PromoCode { get; set; }
}

// Promo code for influencer tracking
public class PromoCode : BaseEntity
{
    public string Code { get; set; }
    public Guid InfluencerId { get; set; }
    public User Influencer { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int UsageCount { get; set; }
    public decimal TotalCommissionEarned { get; set; }
}

// Domain tracking for influencer referrals
public class TrackedDomain : BaseEntity
{
    public string Domain { get; set; }
    public Guid InfluencerId { get; set; }
    public User Influencer { get; set; }
    public bool IsActive { get; set; }
    public int ClickCount { get; set; }
    public int ConversionCount { get; set; }
}

// Purchase transaction with commission tracking
public class Purchase : BaseEntity
{
    public Guid BuyerId { get; set; }
    public User Buyer { get; set; }
    public Guid AccountListingId { get; set; }
    public AccountListing AccountListing { get; set; }
    public decimal Amount { get; set; }
    public PurchaseStatus Status { get; set; }
    
    // Referral tracking
    public Guid? ReferralSourceId { get; set; }
    public ReferralSource ReferralSource { get; set; }
    public decimal? CommissionAmount { get; set; }
    public bool CommissionPaid { get; set; }
}

// Referral source tracking (promo code or domain)
public class ReferralSource : BaseEntity
{
    public ReferralType Type { get; set; } // PromoCode or Domain
    public string SourceValue { get; set; } // Code or domain name
    public Guid InfluencerId { get; set; }
    public User Influencer { get; set; }
}

// Epic Games account data
public class EpicAccountData : BaseEntity
{
    public string AccountId { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string EmailPassword { get; set; }
    public decimal TotalValue { get; set; }
    public List<string> Games { get; set; }
}

// Fortnite account data with detailed items
public class FortniteAccountData : BaseEntity
{
    public decimal FortniteValue { get; set; }
    public int TotalItems { get; set; }
    public List<FortniteItem> Items { get; set; }
    public Dictionary<string, int> TypeCounts { get; set; }
}

// Fortnite item details
public class FortniteItem : BaseEntity
{
    public string ItemId { get; set; }
    public string Name { get; set; }
    public string Rarity { get; set; }
    public string Type { get; set; }
    public string IconUrl { get; set; }
}
```

### Key Interfaces

```csharp
// Repository interfaces
public interface IUserRepository : IRepository<User>
{
    Task<User> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<List<User>> GetInfluencersAsync();
}

public interface IAccountListingRepository : IRepository<AccountListing>
{
    Task<IEnumerable<AccountListing>> GetByCategoryAsync(AccountCategory category);
    Task<IEnumerable<AccountListing>> SearchAsync(string query);
    Task<IEnumerable<AccountListing>> GetBySellerAsync(Guid sellerId);
    Task<IEnumerable<AccountListing>> GetByPromoCodeAsync(Guid promoCodeId);
}

public interface IPromoCodeRepository : IRepository<PromoCode>
{
    Task<PromoCode> GetByCodeAsync(string code);
    Task<List<PromoCode>> GetByInfluencerAsync(Guid influencerId);
    Task<bool> CodeExistsAsync(string code);
}

public interface IPurchaseRepository : IRepository<Purchase>
{
    Task<List<Purchase>> GetByBuyerAsync(Guid buyerId);
    Task<List<Purchase>> GetByInfluencerAsync(Guid influencerId);
    Task<decimal> GetTotalCommissionByInfluencerAsync(Guid influencerId);
}

// Service interfaces
public interface IAuthService
{
    Task<AuthResult> LoginAsync(LoginRequest request);
    Task<AuthResult> RegisterAsync(RegisterRequest request);
    Task<AuthResult> RefreshTokenAsync(string refreshToken);
    Task RevokeTokenAsync(string refreshToken);
}

public interface IAccountService
{
    Task<AccountListingDto> CreateListingAsync(CreateAccountListingRequest request);
    Task<IEnumerable<AccountListingDto>> GetCatalogAsync(AccountCategory? category);
    Task<AccountListingDto> GetByIdAsync(Guid id);
}

public interface IReferralService
{
    Task<ReferralTrackingResult> TrackReferralAsync(string source, ReferralType type);
    Task<CommissionResult> CalculateCommissionAsync(Guid purchaseId);
    Task ProcessCommissionPayoutAsync(Guid influencerId);
    Task<ReferralStatsDto> GetInfluencerStatsAsync(Guid influencerId);
}

public interface IApiKeyService
{
    Task<bool> ValidateApiKeyAsync(string apiKey);
    Task<ApiKey> CreateApiKeyAsync(Guid userId, string name);
    Task RevokeApiKeyAsync(Guid apiKeyId);
}
```

## Data Models

### API Request/Response Models

```csharp
// Create account listing request (matches your specified format)
public class CreateAccountListingRequest
{
    public Guid SellerId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string AccountId { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string EmailPassword { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public decimal FortniteValue { get; set; }
    public int OutfitCount { get; set; }
    public List<FortniteItemDto> Outfits { get; set; }
    public int BackpackCount { get; set; }
    public int PickaxeCount { get; set; }
    public int GliderCount { get; set; }
    public int WrapCount { get; set; }
    public int EmoteCount { get; set; }
    public int TotalItems { get; set; }
    public Dictionary<string, int> TypeCounts { get; set; }
    public decimal EpicGamesValue { get; set; }
    public int TotalGames { get; set; }
    public List<string> Games { get; set; }
    public List<string> EpicGamesTitles { get; set; }
    public decimal TotalCostRub { get; set; }
    public decimal TotalCostUsd { get; set; }
    public string FormattedTotalRub { get; set; }
    public string FormattedTotalUsd { get; set; }
    public List<string> Screenshots { get; set; }
    public List<string> Tags { get; set; }
    public bool IsNegotiable { get; set; }
    public bool IsFeatured { get; set; }
    
    // Optional promo code for referral tracking
    public string PromoCode { get; set; }
}

// API response (matches your specified format)
public class CreateAccountListingResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public Guid? ListingId { get; set; }
    public string ListingUrl { get; set; }
    public string Status { get; set; }
    public string Error { get; set; }
}

// Referral tracking models
public class ReferralTrackingResult
{
    public bool Success { get; set; }
    public Guid? ReferralSourceId { get; set; }
    public string InfluencerName { get; set; }
    public decimal CommissionRate { get; set; }
}

public class CommissionResult
{
    public decimal CommissionAmount { get; set; }
    public Guid InfluencerId { get; set; }
    public string ReferralSource { get; set; }
}

public class ReferralStatsDto
{
    public int TotalReferrals { get; set; }
    public decimal TotalCommissionEarned { get; set; }
    public decimal PendingCommission { get; set; }
    public List<PromoCodeStatsDto> PromoCodes { get; set; }
    public List<DomainStatsDto> TrackedDomains { get; set; }
}
```

### Entity Framework Configuration

```csharp
public class AccountListingConfiguration : IEntityTypeConfiguration<AccountListing>
{
    public void Configure(EntityTypeBuilder<AccountListing> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.Price).HasPrecision(18, 2);
        
        // Full-text search configuration
        builder.HasIndex(x => new { x.Title, x.Description })
               .HasMethod("GIN")
               .IsTsVectorExpressionIndex("english");
               
        // Relationships
        builder.HasOne<User>()
               .WithMany()
               .HasForeignKey(x => x.SellerId);
               
        builder.HasOne(x => x.PromoCode)
               .WithMany()
               .HasForeignKey(x => x.PromoCodeId)
               .IsRequired(false);
               
        // Owned entities for complex data
        builder.OwnsOne(x => x.EpicData, epic =>
        {
            epic.Property(e => e.Games)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null));
        });
        
        builder.OwnsOne(x => x.FortniteData, fortnite =>
        {
            fortnite.OwnsMany(f => f.Items, item =>
            {
                item.Property(i => i.ItemId).IsRequired();
                item.Property(i => i.Name).HasMaxLength(100);
                item.Property(i => i.Type).HasMaxLength(50);
                item.Property(i => i.Rarity).HasMaxLength(50);
            });
            
            fortnite.Property(f => f.TypeCounts)
                   .HasConversion(
                       v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                       v => JsonSerializer.Deserialize<Dictionary<string, int>>(v, (JsonSerializerOptions)null));
        });
    }
}

public class PromoCodeConfiguration : IEntityTypeConfiguration<PromoCode>
{
    public void Configure(EntityTypeBuilder<PromoCode> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.HasIndex(x => x.Code).IsUnique();
        
        builder.HasOne(x => x.Influencer)
               .WithMany(u => u.PromoCodes)
               .HasForeignKey(x => x.InfluencerId);
               
        builder.Property(x => x.TotalCommissionEarned).HasPrecision(18, 2);
    }
}

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.CommissionAmount).HasPrecision(18, 2);
        
        builder.HasOne(x => x.Buyer)
               .WithMany()
               .HasForeignKey(x => x.BuyerId);
               
        builder.HasOne(x => x.AccountListing)
               .WithMany()
               .HasForeignKey(x => x.AccountListingId);
               
        builder.HasOne(x => x.ReferralSource)
               .WithMany()
               .HasForeignKey(x => x.ReferralSourceId)
               .IsRequired(false);
    }
}
```

## Error Handling

### Global Exception Middleware

```csharp
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        var errorResponse = exception switch
        {
            ValidationException => new { Success = false, Error = "Validation error", Details = exception.Message },
            UnauthorizedAccessException => new { Success = false, Error = "Unauthorized access" },
            NotFoundException => new { Success = false, Error = "Resource not found" },
            InvalidApiKeyException => new { Success = false, Error = "Invalid API key" },
            InsufficientBalanceException => new { Success = false, Error = "Insufficient balance" },
            _ => new { Success = false, Error = "Internal server error" }
        };

        response.StatusCode = exception switch
        {
            ValidationException => 400,
            UnauthorizedAccessException => 401,
            InvalidApiKeyException => 401,
            NotFoundException => 404,
            InsufficientBalanceException => 402,
            _ => 500
        };

        await response.WriteAsync(JsonSerializer.Serialize(errorResponse));
    }
}
```

### Request Validation

```csharp
public class CreateAccountListingValidator : AbstractValidator<CreateAccountListingRequest>
{
    public CreateAccountListingValidator()
    {
        RuleFor(x => x.SellerId).NotEmpty().WithMessage("Seller ID is required");
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200).WithMessage("Title is required and must not exceed 200 characters");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Valid email is required");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Account password is required");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0");
        RuleFor(x => x.CategoryId).InclusiveBetween(1, 10).WithMessage("Invalid category");
        
        // Validate promo code if provided
        RuleFor(x => x.PromoCode)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.PromoCode))
            .WithMessage("Promo code must not exceed 50 characters");
    }
}
```

## Testing Strategy

### Unit Tests

```csharp
[TestClass]
public class ReferralServiceTests
{
    private readonly Mock<IPromoCodeRepository> _promoCodeRepositoryMock;
    private readonly Mock<IReferralSourceRepository> _referralSourceRepositoryMock;
    private readonly ReferralService _service;

    public ReferralServiceTests()
    {
        _promoCodeRepositoryMock = new Mock<IPromoCodeRepository>();
        _referralSourceRepositoryMock = new Mock<IReferralSourceRepository>();
        _service = new ReferralService(_promoCodeRepositoryMock.Object, _referralSourceRepositoryMock.Object);
    }

    [TestMethod]
    public async Task TrackReferralAsync_ValidPromoCode_ReturnsSuccess()
    {
        // Arrange
        var promoCode = new PromoCode 
        { 
            Id = Guid.NewGuid(), 
            Code = "TESTCODE", 
            InfluencerId = Guid.NewGuid(),
            IsActive = true 
        };
        
        _promoCodeRepositoryMock.Setup(r => r.GetByCodeAsync("TESTCODE"))
                               .ReturnsAsync(promoCode);

        // Act
        var result = await _service.TrackReferralAsync("TESTCODE", ReferralType.PromoCode);

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual(promoCode.Id, result.ReferralSourceId);
    }

    [TestMethod]
    public async Task CalculateCommissionAsync_ValidPurchase_ReturnsCorrectAmount()
    {
        // Arrange
        var purchase = new Purchase 
        { 
            Amount = 100m,
            ReferralSource = new ReferralSource 
            { 
                Influencer = new User { CommissionRate = 0.05m } 
            }
        };

        // Act
        var result = await _service.CalculateCommissionAsync(purchase.Id);

        // Assert
        Assert.AreEqual(5m, result.CommissionAmount); // 5% of 100
    }
}
```

### Integration Tests

```csharp
[TestClass]
public class AccountsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AccountsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [TestMethod]
    public async Task AddAccount_WithPromoCode_TracksReferral()
    {
        // Arrange
        var request = new CreateAccountListingRequest 
        { 
            SellerId = Guid.NewGuid(),
            Title = "Test Account",
            Email = "test@example.com",
            Password = "password123",
            Price = 100m,
            CategoryId = 1,
            PromoCode = "INFLUENCER123"
        };
        
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        content.Headers.Add("X-API-Key", "test-api-key");

        // Act
        var response = await _client.PostAsync("/api/add_account", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CreateAccountListingResponse>(responseContent);
        
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.ListingId);
        
        // Verify referral tracking was applied
        // Additional verification logic here
    }
}
```

## Security

### JWT Configuration

```csharp
public class JwtSettings
{
    public string SecretKey { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public int AccessTokenExpirationMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}

public class JwtService : IJwtService
{
    private readonly JwtSettings _settings;

    public JwtService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("IsInfluencer", user.IsInfluencer.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
```

### API Key Authentication

```csharp
public class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationSchemeOptions>
{
    private const string ApiKeyHeaderName = "X-API-Key";
    private readonly IApiKeyService _apiKeyService;

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<ApiKeyAuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IApiKeyService apiKeyService)
        : base(options, logger, encoder, clock)
    {
        _apiKeyService = apiKeyService;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ApiKeyHeaderName, out var apiKeyHeaderValues))
        {
            return AuthenticateResult.NoResult();
        }

        var providedApiKey = apiKeyHeaderValues.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(providedApiKey))
        {
            return AuthenticateResult.NoResult();
        }

        var isValidApiKey = await _apiKeyService.ValidateApiKeyAsync(providedApiKey);
        if (!isValidApiKey)
        {
            return AuthenticateResult.Fail("Invalid API key");
        }

        var claims = new[] { new Claim("ApiKey", providedApiKey) };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);

        return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
    }
}
```

## Performance and Caching

### Redis Caching with Referral Data

```csharp
public class CachedAccountService : IAccountService
{
    private readonly IAccountService _accountService;
    private readonly IDistributedCache _cache;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(15);

    public CachedAccountService(IAccountService accountService, IDistributedCache cache)
    {
        _accountService = accountService;
        _cache = cache;
    }

    public async Task<IEnumerable<AccountListingDto>> GetCatalogAsync(AccountCategory? category)
    {
        var cacheKey = $"catalog:{category?.ToString() ?? "all"}";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult))
        {
            return JsonSerializer.Deserialize<IEnumerable<AccountListingDto>>(cachedResult);
        }

        var result = await _accountService.GetCatalogAsync(category);
        var serializedResult = JsonSerializer.Serialize(result);
        
        await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration
        });

        return result;
    }

    public async Task<AccountListingDto> CreateListingAsync(CreateAccountListingRequest request)
    {
        // Create the listing
        var result = await _accountService.CreateListingAsync(request);
        
        // Invalidate catalog cache since new listing was added
        await InvalidateCatalogCacheAsync();
        
        return result;
    }

    private async Task InvalidateCatalogCacheAsync()
    {
        var cacheKeys = new[] { "catalog:all", "catalog:Fortnite", "catalog:EpicGames" };
        var tasks = cacheKeys.Select(key => _cache.RemoveAsync(key));
        await Task.WhenAll(tasks);
    }
}
```

### PostgreSQL Full-Text Search

```csharp
public class AccountListingRepository : IAccountListingRepository
{
    private readonly ApplicationDbContext _context;

    public AccountListingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AccountListing>> SearchAsync(string query)
    {
        // Use PostgreSQL Full-Text Search for better performance
        return await _context.AccountListings
            .Where(x => EF.Functions.ToTsVector("english", x.Title + " " + x.Description)
                       .Matches(EF.Functions.PlainToTsQuery("english", query)))
            .OrderByDescending(x => EF.Functions.TsRank(
                EF.Functions.ToTsVector("english", x.Title + " " + x.Description),
                EF.Functions.PlainToTsQuery("english", query)))
            .Include(x => x.PromoCode)
            .ThenInclude(x => x.Influencer)
            .ToListAsync();
    }

    public async Task<IEnumerable<AccountListing>> GetByPromoCodeAsync(Guid promoCodeId)
    {
        return await _context.AccountListings
            .Where(x => x.PromoCodeId == promoCodeId)
            .Include(x => x.EpicData)
            .Include(x => x.FortniteData)
            .ToListAsync();
    }
}
```

## Referral System Implementation

### Domain Tracking Middleware

```csharp
public class ReferralTrackingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IReferralService _referralService;

    public ReferralTrackingMiddleware(RequestDelegate next, IReferralService referralService)
    {
        _next = next;
        _referralService = referralService;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check if request comes from a tracked domain
        var referer = context.Request.Headers["Referer"].FirstOrDefault();
        if (!string.IsNullOrEmpty(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var refererUri))
        {
            var domain = refererUri.Host;
            var trackingResult = await _referralService.TrackReferralAsync(domain, ReferralType.Domain);
            
            if (trackingResult.Success)
            {
                // Store referral info in session for later use during purchase
                context.Session.SetString("ReferralSourceId", trackingResult.ReferralSourceId.ToString());
                context.Session.SetString("ReferralType", ReferralType.Domain.ToString());
            }
        }

        await _next(context);
    }
}
```

This design provides a comprehensive foundation for the Epic Games marketplace with proper influencer referral tracking, English-focused architecture, and scalable patterns for future growth.