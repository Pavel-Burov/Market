using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EpicGamesMarketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    Balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    IsInfluencer = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CommissionRate = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false, defaultValue: 0m),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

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

            migrationBuilder.CreateTable(
                name: "AccountListings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false, defaultValue: "Pending"),
                    IsNegotiable = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsFeatured = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    SellerId = table.Column<Guid>(type: "uuid", nullable: false),
                    PromoCodeId = table.Column<Guid>(type: "uuid", nullable: true),

                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountListings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountListings_PromoCodes_PromoCodeId",
                        column: x => x.PromoCodeId,
                        principalTable: "PromoCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AccountListings_Users_SellerId",
                        column: x => x.SellerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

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

            migrationBuilder.CreateTable(
                name: "AccountListingTags",
                columns: table => new
                {
                    AccountListingsId = table.Column<Guid>(type: "uuid", nullable: false),
                    TagsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountListingTags", x => new { x.AccountListingsId, x.TagsId });
                    table.ForeignKey(
                        name: "FK_AccountListingTags_AccountListings_AccountListingsId",
                        column: x => x.AccountListingsId,
                        principalTable: "AccountListings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountListingTags_Tags_TagsId",
                        column: x => x.TagsId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EpicAccountData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Password = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    EmailPassword = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    TotalValue = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    TotalGames = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Games = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'[]'::jsonb"),
                    EpicGamesTitles = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'[]'::jsonb"),
                    TotalCostRub = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    TotalCostUsd = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    FormattedTotalRub = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: ""),
                    FormattedTotalUsd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: ""),
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EpicAccountData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EpicAccountData_AccountListings_AccountListingId",
                        column: x => x.AccountListingId,
                        principalTable: "AccountListings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FortniteAccountData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FortniteValue = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    TotalItems = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    OutfitCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    BackpackCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    PickaxeCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    GliderCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    WrapCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    EmoteCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    TypeCounts = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FortniteAccountData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FortniteAccountData_AccountListings_AccountListingId",
                        column: x => x.AccountListingId,
                        principalTable: "AccountListings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Screenshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Order = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Screenshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Screenshots_AccountListings_AccountListingId",
                        column: x => x.AccountListingId,
                        principalTable: "AccountListings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Purchases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false, defaultValue: "Pending"),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    BuyerId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferralSourceId = table.Column<Guid>(type: "uuid", nullable: true),
                    CommissionAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    CommissionPaid = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CommissionPaidAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TransactionId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PaymentMethod = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Purchases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Purchases_AccountListings_AccountListingId",
                        column: x => x.AccountListingId,
                        principalTable: "AccountListings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Purchases_ReferralSources_ReferralSourceId",
                        column: x => x.ReferralSourceId,
                        principalTable: "ReferralSources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Purchases_Users_BuyerId",
                        column: x => x.BuyerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FortniteItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Rarity = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IconUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    FortniteAccountDataId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FortniteItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FortniteItems_FortniteAccountData_FortniteAccountDataId",
                        column: x => x.FortniteAccountDataId,
                        principalTable: "FortniteAccountData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Category",
                table: "AccountListings",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Category_Status_Price",
                table: "AccountListings",
                columns: new[] { "Category", "Status", "Price" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_CreatedAt",
                table: "AccountListings",
                column: "CreatedAt");



            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_IsFeatured",
                table: "AccountListings",
                column: "IsFeatured");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Price",
                table: "AccountListings",
                column: "Price");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_PromoCodeId",
                table: "AccountListings",
                column: "PromoCodeId");



            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_SellerId",
                table: "AccountListings",
                column: "SellerId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_Status",
                table: "AccountListings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_AccountListingTags_TagsId",
                table: "AccountListingTags",
                column: "TagsId");

            migrationBuilder.CreateIndex(
                name: "IX_EpicAccountData_AccountListingId",
                table: "EpicAccountData",
                column: "AccountListingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FortniteAccountData_AccountListingId",
                table: "FortniteAccountData",
                column: "AccountListingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FortniteItems_FortniteAccountDataId",
                table: "FortniteItems",
                column: "FortniteAccountDataId");

            migrationBuilder.CreateIndex(
                name: "IX_FortniteItems_ItemId",
                table: "FortniteItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_FortniteItems_Rarity",
                table: "FortniteItems",
                column: "Rarity");

            migrationBuilder.CreateIndex(
                name: "IX_FortniteItems_Type",
                table: "FortniteItems",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_FortniteItems_Type_Rarity",
                table: "FortniteItems",
                columns: new[] { "Type", "Rarity" });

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
                name: "IX_Purchases_AccountListingId",
                table: "Purchases",
                column: "AccountListingId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_BuyerId",
                table: "Purchases",
                column: "BuyerId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_CommissionPaid",
                table: "Purchases",
                column: "CommissionPaid");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_CreatedAt",
                table: "Purchases",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_ReferralSourceId",
                table: "Purchases",
                column: "ReferralSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_Status",
                table: "Purchases",
                column: "Status");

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

            migrationBuilder.CreateIndex(
                name: "IX_Screenshots_AccountListingId_Order",
                table: "Screenshots",
                columns: new[] { "AccountListingId", "Order" });

            migrationBuilder.CreateIndex(
                name: "IX_Tags_Name",
                table: "Tags",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrackedDomains_Domain",
                table: "TrackedDomains",
                column: "Domain");

            migrationBuilder.CreateIndex(
                name: "IX_TrackedDomains_Domain_InfluencerId",
                table: "TrackedDomains",
                columns: new[] { "Domain", "InfluencerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrackedDomains_InfluencerId",
                table: "TrackedDomains",
                column: "InfluencerId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_IsInfluencer",
                table: "Users",
                column: "IsInfluencer");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Role",
                table: "Users",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Role_IsInfluencer",
                table: "Users",
                columns: new[] { "Role", "IsInfluencer" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountListingTags");

            migrationBuilder.DropTable(
                name: "EpicAccountData");

            migrationBuilder.DropTable(
                name: "FortniteItems");

            migrationBuilder.DropTable(
                name: "Purchases");

            migrationBuilder.DropTable(
                name: "Screenshots");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "FortniteAccountData");

            migrationBuilder.DropTable(
                name: "ReferralSources");

            migrationBuilder.DropTable(
                name: "AccountListings");

            migrationBuilder.DropTable(
                name: "TrackedDomains");

            migrationBuilder.DropTable(
                name: "PromoCodes");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
