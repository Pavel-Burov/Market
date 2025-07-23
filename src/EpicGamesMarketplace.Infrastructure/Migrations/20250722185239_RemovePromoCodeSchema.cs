using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EpicGamesMarketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemovePromoCodeSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop foreign key constraints first
            migrationBuilder.DropForeignKey(
                name: "FK_AccountListings_PromoCodes_PromoCodeId",
                table: "AccountListings");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_ReferralSources_ReferralSourceId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_PromoCodes_PromoCodeId",
                table: "ReferralSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_TrackedDomains_TrackedDomainId",
                table: "ReferralSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_TrackedDomains_TrackedDomainId1",
                table: "ReferralSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_Users_InfluencerId",
                table: "ReferralSources");

            // Drop indexes
            migrationBuilder.DropIndex(
                name: "IX_AccountListings_PromoCodeId",
                table: "AccountListings");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_ReferralSourceId",
                table: "Purchases");

            // Drop PromoCodeId column from AccountListings table
            migrationBuilder.DropColumn(
                name: "PromoCodeId",
                table: "AccountListings");

            // Drop ReferralSourceId column from Purchases table
            migrationBuilder.DropColumn(
                name: "ReferralSourceId",
                table: "Purchases");

            // Drop ReferralSources table
            migrationBuilder.DropTable(
                name: "ReferralSources");

            // Drop PromoCodes table
            migrationBuilder.DropTable(
                name: "PromoCodes");

            // Drop TrackedDomains table (related to referral functionality)
            migrationBuilder.DropTable(
                name: "TrackedDomains");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Recreate TrackedDomains table
            migrationBuilder.CreateTable(
                name: "TrackedDomains",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Domain = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    ClickCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    ConversionCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    InfluencerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackedDomains", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrackedDomains_Users_InfluencerId",
                        column: x => x.InfluencerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Recreate PromoCodes table
            migrationBuilder.CreateTable(
                name: "PromoCodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsageCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    TotalCommissionEarned = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    InfluencerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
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

            // Recreate ReferralSources table
            migrationBuilder.CreateTable(
                name: "ReferralSources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    SourceValue = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    InfluencerId = table.Column<Guid>(type: "uuid", nullable: false),
                    PromoCodeId = table.Column<Guid>(type: "uuid", nullable: true),
                    TrackedDomainId = table.Column<Guid>(type: "uuid", nullable: true),
                    TrackedDomainId1 = table.Column<Guid>(type: "uuid", nullable: true),
                    TotalClicks = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    TotalConversions = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    TotalCommissionEarned = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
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

            // Add PromoCodeId column back to AccountListings table
            migrationBuilder.AddColumn<Guid>(
                name: "PromoCodeId",
                table: "AccountListings",
                type: "uuid",
                nullable: true);

            // Add ReferralSourceId column back to Purchases table
            migrationBuilder.AddColumn<Guid>(
                name: "ReferralSourceId",
                table: "Purchases",
                type: "uuid",
                nullable: true);

            // Recreate indexes
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_PromoCodeId",
                table: "AccountListings",
                column: "PromoCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_ReferralSourceId",
                table: "Purchases",
                column: "ReferralSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_Code",
                table: "PromoCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_InfluencerId",
                table: "PromoCodes",
                column: "InfluencerId");

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_InfluencerId_IsActive",
                table: "PromoCodes",
                columns: new[] { "InfluencerId", "IsActive" });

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
                name: "IX_TrackedDomains_InfluencerId",
                table: "TrackedDomains",
                column: "InfluencerId");

            // Recreate foreign key constraints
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
