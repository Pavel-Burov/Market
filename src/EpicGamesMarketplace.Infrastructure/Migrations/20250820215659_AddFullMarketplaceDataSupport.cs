using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EpicGamesMarketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFullMarketplaceDataSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountListings_PromoCodes_PromoCodeId",
                table: "AccountListings");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_ReferralSources_ReferralSourceId",
                table: "Purchases");

            migrationBuilder.DropTable(
                name: "ReferralSources");

            migrationBuilder.DropTable(
                name: "PromoCodes");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_ReferralSourceId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_AccountListings_PromoCodeId",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "ReferralSourceId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "PromoCodeId",
                table: "AccountListings");

            migrationBuilder.AddColumn<Guid>(
                name: "RelatedEntityId",
                table: "Transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Purchases",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "SellerId",
                table: "Purchases",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Cookies",
                table: "EpicAccountData",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OldEmail",
                table: "EpicAccountData",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "EpicAccountData",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccountAnalytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EstimatedDemand = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PriceCompetitiveness = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RecommendedCategory = table.Column<int>(type: "integer", nullable: false),
                    SimilarListingsCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    AverageMarketPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    PriceRangeMin = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    PriceRangeMax = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountAnalytics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountAnalytics_AccountListings_AccountListingId",
                        column: x => x.AccountListingId,
                        principalTable: "AccountListings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountMetadata",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcessingTime = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CheckerVersion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ApiVersion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SuccessRate = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    DataCompleteness = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountMetadata", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountMetadata_AccountListings_AccountListingId",
                        column: x => x.AccountListingId,
                        principalTable: "AccountListings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountProcessingData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PromoCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    AccountDomain = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MarketStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "pending"),
                    ItemId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MarketItemId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MarketUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    MarketError = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ProcessingStarted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Verified = table.Column<bool>(type: "boolean", nullable: false),
                    VerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AccountValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Categories = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryValues = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoldAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    HoldUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountProcessingData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountProcessingData_AccountListings_AccountListingId",
                        column: x => x.AccountListingId,
                        principalTable: "AccountListings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EpicGames",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    EstimatedValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    OriginalPriceRub = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    OriginalPriceUsd = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    EpicAccountDataId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EpicGames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EpicGames_EpicAccountData_EpicAccountDataId",
                        column: x => x.EpicAccountDataId,
                        principalTable: "EpicAccountData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_SellerId",
                table: "Purchases",
                column: "SellerId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountAnalytics_AccountListingId",
                table: "AccountAnalytics",
                column: "AccountListingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountAnalytics_AverageMarketPrice",
                table: "AccountAnalytics",
                column: "AverageMarketPrice");

            migrationBuilder.CreateIndex(
                name: "IX_AccountAnalytics_EstimatedDemand",
                table: "AccountAnalytics",
                column: "EstimatedDemand");

            migrationBuilder.CreateIndex(
                name: "IX_AccountAnalytics_PriceCompetitiveness",
                table: "AccountAnalytics",
                column: "PriceCompetitiveness");

            migrationBuilder.CreateIndex(
                name: "IX_AccountAnalytics_RecommendedCategory",
                table: "AccountAnalytics",
                column: "RecommendedCategory");

            migrationBuilder.CreateIndex(
                name: "IX_AccountMetadata_AccountListingId",
                table: "AccountMetadata",
                column: "AccountListingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountMetadata_ApiVersion",
                table: "AccountMetadata",
                column: "ApiVersion");

            migrationBuilder.CreateIndex(
                name: "IX_AccountMetadata_CheckerVersion",
                table: "AccountMetadata",
                column: "CheckerVersion");

            migrationBuilder.CreateIndex(
                name: "IX_AccountMetadata_Timestamp",
                table: "AccountMetadata",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_AccountProcessingData_AccountListingId",
                table: "AccountProcessingData",
                column: "AccountListingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountProcessingData_MarketStatus",
                table: "AccountProcessingData",
                column: "MarketStatus");

            migrationBuilder.CreateIndex(
                name: "IX_AccountProcessingData_ProcessedAt",
                table: "AccountProcessingData",
                column: "ProcessedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AccountProcessingData_ProcessingStarted",
                table: "AccountProcessingData",
                column: "ProcessingStarted");

            migrationBuilder.CreateIndex(
                name: "IX_AccountProcessingData_Verified",
                table: "AccountProcessingData",
                column: "Verified");

            migrationBuilder.CreateIndex(
                name: "IX_EpicGames_EpicAccountDataId",
                table: "EpicGames",
                column: "EpicAccountDataId");

            migrationBuilder.CreateIndex(
                name: "IX_EpicGames_Name",
                table: "EpicGames",
                column: "Name");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Users_SellerId",
                table: "Purchases",
                column: "SellerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_Users_SellerId",
                table: "Purchases");

            migrationBuilder.DropTable(
                name: "AccountAnalytics");

            migrationBuilder.DropTable(
                name: "AccountMetadata");

            migrationBuilder.DropTable(
                name: "AccountProcessingData");

            migrationBuilder.DropTable(
                name: "EpicGames");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_SellerId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "RelatedEntityId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "SellerId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "Cookies",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "OldEmail",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "EpicAccountData");

            migrationBuilder.AddColumn<Guid>(
                name: "ReferralSourceId",
                table: "Purchases",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PromoCodeId",
                table: "AccountListings",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PromoCodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InfluencerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    TotalCommissionEarned = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsageCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromoCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromoCodes_Users_InfluencerId",
                        column: x => x.InfluencerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReferralSources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InfluencerId = table.Column<Guid>(type: "uuid", nullable: false),
                    PromoCodeId = table.Column<Guid>(type: "uuid", nullable: true),
                    TrackedDomainId1 = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    SourceValue = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    TotalClicks = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    TotalCommissionEarned = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    TotalConversions = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    TrackedDomainId = table.Column<Guid>(type: "uuid", nullable: true),
                    Type = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferralSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferralSources_PromoCodes_PromoCodeId",
                        column: x => x.PromoCodeId,
                        principalTable: "PromoCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReferralSources_TrackedDomains_TrackedDomainId",
                        column: x => x.TrackedDomainId,
                        principalTable: "TrackedDomains",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReferralSources_TrackedDomains_TrackedDomainId1",
                        column: x => x.TrackedDomainId1,
                        principalTable: "TrackedDomains",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReferralSources_Users_InfluencerId",
                        column: x => x.InfluencerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_ReferralSourceId",
                table: "Purchases",
                column: "ReferralSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_PromoCodeId",
                table: "AccountListings",
                column: "PromoCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_Code",
                table: "PromoCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_ExpiresAt",
                table: "PromoCodes",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_InfluencerId",
                table: "PromoCodes",
                column: "InfluencerId");

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_InfluencerId_IsActive",
                table: "PromoCodes",
                columns: new[] { "InfluencerId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_IsActive",
                table: "PromoCodes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_InfluencerId",
                table: "ReferralSources",
                column: "InfluencerId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_PromoCodeId",
                table: "ReferralSources",
                column: "PromoCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_TrackedDomainId",
                table: "ReferralSources",
                column: "TrackedDomainId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_TrackedDomainId1",
                table: "ReferralSources",
                column: "TrackedDomainId1");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_Type_SourceValue",
                table: "ReferralSources",
                columns: new[] { "Type", "SourceValue" });

            migrationBuilder.AddForeignKey(
                name: "FK_AccountListings_PromoCodes_PromoCodeId",
                table: "AccountListings",
                column: "PromoCodeId",
                principalTable: "PromoCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_ReferralSources_ReferralSourceId",
                table: "Purchases",
                column: "ReferralSourceId",
                principalTable: "ReferralSources",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
