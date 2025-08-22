using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EpicGamesMarketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImprovedDatabaseStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop old complex structure and create optimized tables
            
            // Drop existing foreign key constraints first
            migrationBuilder.DropForeignKey(
                name: "FK_EpicAccountData_AccountListings_AccountListingId",
                table: "EpicAccountData");
                
            migrationBuilder.DropForeignKey(
                name: "FK_FortniteAccountData_AccountListings_AccountListingId",
                table: "FortniteAccountData");
                
            migrationBuilder.DropForeignKey(
                name: "FK_AccountProcessingData_AccountListings_AccountListingId",
                table: "AccountProcessingData");
                
            migrationBuilder.DropForeignKey(
                name: "FK_AccountMetadata_AccountListings_AccountListingId",
                table: "AccountMetadata");

            // Drop old tables that will be consolidated
            migrationBuilder.DropTable(name: "AccountProcessingData");
            migrationBuilder.DropTable(name: "AccountMetadata");
            migrationBuilder.DropTable(name: "AccountAnalytics");

            // Update AccountListings table with consolidated fields
            migrationBuilder.AddColumn<string>(
                name: "AccountEmail",
                table: "AccountListings",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccountPassword",
                table: "AccountListings",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailPassword",
                table: "AccountListings",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccountId",
                table: "AccountListings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalValue",
                table: "AccountListings",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ProcessingStatus",
                table: "AccountListings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "pending");

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessedAt",
                table: "AccountListings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "AccountListings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "AccountListings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SoldAt",
                table: "AccountListings",
                type: "datetime2",
                nullable: true);

            // Simplify EpicAccountData table
            migrationBuilder.DropColumn(
                name: "TotalCostRub",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "TotalCostUsd",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "FormattedTotalRub",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "FormattedTotalUsd",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "EmailPassword",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "OldEmail",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "EpicAccountData");

            migrationBuilder.DropColumn(
                name: "Cookies",
                table: "EpicAccountData");

            // Simplify FortniteAccountData
            migrationBuilder.DropColumn(
                name: "TypeCounts",
                table: "FortniteAccountData");

            // Create optimized indexes
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Category_Status",
                table: "AccountListings",
                columns: new[] { "Category", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Price",
                table: "AccountListings",
                column: "Price");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_ProcessingStatus",
                table: "AccountListings",
                column: "ProcessingStatus");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_IsVerified",
                table: "AccountListings",
                column: "IsVerified");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_IsFeatured",
                table: "AccountListings",
                column: "IsFeatured");

            // Create improved transactions table structure
            migrationBuilder.CreateTable(
                name: "WalletTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BalanceBefore = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BalanceAfter = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PaymentReference = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PurchaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletTransactions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WalletTransactions_Purchases_PurchaseId",
                        column: x => x.PurchaseId,
                        principalTable: "Purchases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            // Create comprehensive indexes for wallet transactions
            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_UserId_Type",
                table: "WalletTransactions",
                columns: new[] { "UserId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_Status",
                table: "WalletTransactions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_CreatedAt",
                table: "WalletTransactions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_PurchaseId",
                table: "WalletTransactions",
                column: "PurchaseId");

            // Optimize Users table
            migrationBuilder.CreateIndex(
                name: "IX_Users_Role_IsInfluencer",
                table: "Users",
                columns: new[] { "Role", "IsInfluencer" });

            // Optimize Purchases table
            migrationBuilder.CreateIndex(
                name: "IX_Purchases_BuyerId_Status",
                table: "Purchases",
                columns: new[] { "BuyerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_SellerId_Status", 
                table: "Purchases",
                columns: new[] { "SellerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_CompletedAt",
                table: "Purchases",
                column: "CompletedAt");

            // Create account statistics view for better performance
            migrationBuilder.Sql(@"
                CREATE VIEW AccountStatistics AS
                SELECT 
                    al.Id,
                    al.SellerId,
                    al.Category,
                    al.Status,
                    al.Price,
                    al.TotalValue,
                    al.CreatedAt,
                    al.IsFeatured,
                    al.IsVerified,
                    COUNT(p.Id) as PurchaseCount,
                    AVG(CAST(p.Amount as float)) as AveragePrice,
                    fad.FortniteValue,
                    fad.TotalItems as FortniteItemCount,
                    ead.TotalValue as EpicGamesValue,
                    ead.TotalGames as EpicGamesCount
                FROM AccountListings al
                LEFT JOIN Purchases p ON al.Id = p.AccountListingId AND p.Status = 'Completed'
                LEFT JOIN FortniteAccountData fad ON al.Id = fad.AccountListingId
                LEFT JOIN EpicAccountData ead ON al.Id = ead.AccountListingId
                WHERE al.IsDeleted = 0
                GROUP BY al.Id, al.SellerId, al.Category, al.Status, al.Price, al.TotalValue, 
                         al.CreatedAt, al.IsFeatured, al.IsVerified, fad.FortniteValue, 
                         fad.TotalItems, ead.TotalValue, ead.TotalGames
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop view
            migrationBuilder.Sql("DROP VIEW IF EXISTS AccountStatistics");
            
            // Drop new table
            migrationBuilder.DropTable(name: "WalletTransactions");
            
            // Remove added columns from AccountListings
            migrationBuilder.DropColumn(name: "AccountEmail", table: "AccountListings");
            migrationBuilder.DropColumn(name: "AccountPassword", table: "AccountListings");
            migrationBuilder.DropColumn(name: "EmailPassword", table: "AccountListings");
            migrationBuilder.DropColumn(name: "AccountId", table: "AccountListings");
            migrationBuilder.DropColumn(name: "TotalValue", table: "AccountListings");
            migrationBuilder.DropColumn(name: "ProcessingStatus", table: "AccountListings");
            migrationBuilder.DropColumn(name: "ProcessedAt", table: "AccountListings");
            migrationBuilder.DropColumn(name: "IsVerified", table: "AccountListings");
            migrationBuilder.DropColumn(name: "VerifiedAt", table: "AccountListings");
            migrationBuilder.DropColumn(name: "SoldAt", table: "AccountListings");
            
            // Recreate old tables (simplified recreation)
            migrationBuilder.CreateTable(
                name: "AccountProcessingData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountListingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PromoCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountDomain = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MarketStatus = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "pending"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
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

            // Restore fields to EpicAccountData
            migrationBuilder.AddColumn<string>(
                name: "AccountId",
                table: "EpicAccountData",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "EpicAccountData", 
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}

