using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EpicGamesMarketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAccountListingStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountAnalytics");

            migrationBuilder.DropTable(
                name: "AccountMetadata");

            migrationBuilder.DropTable(
                name: "AccountProcessingData");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "Cookies",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "EmailPassword",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "FormattedTotalRub",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "FormattedTotalUsd",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "OldEmail",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "TotalCostRub",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "TotalCostUsd",
                table: "EpicAccountData");

            migrationBuilder.AddColumn<string>(
                name: "AccountEmail",
                table: "AccountListings",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccountId",
                table: "AccountListings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccountPassword",
                table: "AccountListings",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailPassword",
                table: "AccountListings",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "AccountListings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessedAt",
                table: "AccountListings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProcessingStatus",
                table: "AccountListings",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "pending");

            migrationBuilder.AddColumn<DateTime>(
                name: "SoldAt",
                table: "AccountListings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalValue",
                table: "AccountListings",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "AccountListings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WalletTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    BalanceBefore = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BalanceAfter = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentMethod = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PaymentReference = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    PurchaseId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletTransactions_Purchases_PurchaseId",
                        column: x => x.PurchaseId,
                        principalTable: "Purchases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WalletTransactions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_IsVerified",
                table: "AccountListings",
                column: "IsVerified");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_ProcessingStatus",
                table: "AccountListings",
                column: "ProcessingStatus");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_CreatedAt",
                table: "WalletTransactions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_ProcessedAt",
                table: "WalletTransactions",
                column: "ProcessedAt");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_PurchaseId",
                table: "WalletTransactions",
                column: "PurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_Status",
                table: "WalletTransactions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_UserId_Type",
                table: "WalletTransactions",
                columns: new[] { "UserId", "Type" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WalletTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AccountListings_IsVerified",
                table: "AccountListings");

            migrationBuilder.DropIndex(
                name: "IX_AccountListings_ProcessingStatus",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "AccountEmail",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "AccountPassword",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "EmailPassword",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "ProcessedAt",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "ProcessingStatus",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "SoldAt",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "TotalValue",
                table: "AccountListings");

            migrationBuilder.DropColumn(
                name: "VerifiedAt",
                table: "AccountListings");

            migrationBuilder.AddColumn<string>(
                name: "AccountId",
                table: "EpicAccountData",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Cookies",
                table: "EpicAccountData",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "EpicAccountData",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmailPassword",
                table: "EpicAccountData",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FormattedTotalRub",
                table: "EpicAccountData",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FormattedTotalUsd",
                table: "EpicAccountData",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OldEmail",
                table: "EpicAccountData",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "EpicAccountData",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "EpicAccountData",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCostRub",
                table: "EpicAccountData",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCostUsd",
                table: "EpicAccountData",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "AccountAnalytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    AverageMarketPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EstimatedDemand = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    PriceCompetitiveness = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PriceRangeMax = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    PriceRangeMin = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    RecommendedCategory = table.Column<int>(type: "integer", nullable: false),
                    SimilarListingsCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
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
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApiVersion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CheckerVersion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataCompleteness = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    ProcessingTime = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SuccessRate = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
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
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountDomain = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AccountValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Categories = table.Column<string>(type: "text", nullable: false),
                    CategoryValues = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    HoldUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    ItemId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MarketError = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    MarketItemId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MarketStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "pending"),
                    MarketUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProcessingStarted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PromoCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SoldAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TotalValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Verified = table.Column<bool>(type: "boolean", nullable: false),
                    VerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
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
        }
    }
}
