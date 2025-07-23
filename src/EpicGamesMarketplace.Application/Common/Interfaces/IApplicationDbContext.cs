using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<UserProfile> UserProfiles { get; }
    DbSet<AccountListing> AccountListings { get; }
    DbSet<EpicAccountData> EpicAccountData { get; }
    DbSet<FortniteAccountData> FortniteAccountData { get; }
    DbSet<FortniteItem> FortniteItems { get; }
    DbSet<TrackedDomain> TrackedDomains { get; }
    DbSet<Purchase> Purchases { get; }
    DbSet<Screenshot> Screenshots { get; }
    DbSet<Tag> Tags { get; }
    DbSet<Transaction> Transactions { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}