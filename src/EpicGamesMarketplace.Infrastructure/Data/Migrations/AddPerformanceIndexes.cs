using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EpicGamesMarketplace.Infrastructure.Data.Migrations
{
    /// <summary>
    /// Migration to add performance indexes for frequently queried fields
    /// </summary>
    public partial class AddPerformanceIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Index for category filtering (most common filter)
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Category_Status_IsDeleted",
                table: "AccountListings",
                columns: new[] { "Category", "Status", "IsDeleted" });

            // Index for seller queries
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_SellerId_IsDeleted",
                table: "AccountListings",
                columns: new[] { "SellerId", "IsDeleted" });

            // Index for status filtering
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Status_IsDeleted_CreatedAt",
                table: "AccountListings",
                columns: new[] { "Status", "IsDeleted", "CreatedAt" });

            // Index for featured listings
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_IsFeatured_Status_IsDeleted",
                table: "AccountListings",
                columns: new[] { "IsFeatured", "Status", "IsDeleted" });

            // Index for price range queries
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Price_Status_IsDeleted",
                table: "AccountListings",
                columns: new[] { "Price", "Status", "IsDeleted" });

            // Index for promo code tracking
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_PromoCodeId_IsDeleted",
                table: "AccountListings",
                columns: new[] { "PromoCodeId", "IsDeleted" });

            // Composite index for common search patterns
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Category_Status_IsFeatured_CreatedAt",
                table: "AccountListings",
                columns: new[] { "Category", "Status", "IsFeatured", "CreatedAt" });

            // Full-text search indexes for PostgreSQL
            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS IX_AccountListings_FullText_Title_Description 
                ON ""AccountListings"" 
                USING GIN (to_tsvector('english', ""Title"" || ' ' || ""Description""));
            ");

            // Index for tags full-text search
            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS IX_Tags_FullText_Name 
                ON ""Tags"" 
                USING GIN (to_tsvector('english', ""Name""));
            ");

            // Index for user email lookups (authentication)
            migrationBuilder.CreateIndex(
                name: "IX_Users_Email_IsDeleted",
                table: "Users",
                columns: new[] { "Email", "IsDeleted" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            // Index for API key lookups
            migrationBuilder.CreateIndex(
                name: "IX_ApiKeys_KeyHash_IsActive",
                table: "ApiKeys",
                columns: new[] { "KeyHash", "IsActive" });

            // Index for promo code lookups
            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_Code_IsActive",
                table: "PromoCodes",
                columns: new[] { "Code", "IsActive" });

            // Index for purchase history queries
            migrationBuilder.CreateIndex(
                name: "IX_Purchases_BuyerId_CreatedAt",
                table: "Purchases",
                columns: new[] { "BuyerId", "CreatedAt" });

            // Index for transaction history
            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserId_Type_CreatedAt",
                table: "Transactions",
                columns: new[] { "UserId", "Type", "CreatedAt" });

            // Index for refresh token lookups
            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token_IsRevoked_ExpiresAt",
                table: "RefreshTokens",
                columns: new[] { "Token", "IsRevoked", "ExpiresAt" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop custom indexes
            migrationBuilder.DropIndex(
                name: "IX_AccountListings_Category_Status_IsDeleted",
                table: "AccountListings");

            migrationBuilder.DropIndex(
                name: "IX_AccountListings_SellerId_IsDeleted",
                table: "AccountListings");

            migrationBuilder.DropIndex(
                name: "IX_AccountListings_Status_IsDeleted_CreatedAt",
                table: "AccountListings");

            migrationBuilder.DropIndex(
                name: "IX_AccountListings_IsFeatured_Status_IsDeleted",
                table: "AccountListings");

            migrationBuilder.DropIndex(
                name: "IX_AccountListings_Price_Status_IsDeleted",
                table: "AccountListings");

            migrationBuilder.DropIndex(
                name: "IX_AccountListings_PromoCodeId_IsDeleted",
                table: "AccountListings");

            migrationBuilder.DropIndex(
                name: "IX_AccountListings_Category_Status_IsFeatured_CreatedAt",
                table: "AccountListings");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email_IsDeleted",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_ApiKeys_KeyHash_IsActive",
                table: "ApiKeys");

            migrationBuilder.DropIndex(
                name: "IX_PromoCodes_Code_IsActive",
                table: "PromoCodes");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_BuyerId_CreatedAt",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_UserId_Type_CreatedAt",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_RefreshTokens_Token_IsRevoked_ExpiresAt",
                table: "RefreshTokens");

            // Drop full-text search indexes
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS IX_AccountListings_FullText_Title_Description;");
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS IX_Tags_FullText_Name;");
        }
    }
}