using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EpicGamesMarketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixFullTextSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Use DROP INDEX IF EXISTS to avoid error if index doesn't exist
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS ""IX_AccountListings_FullTextSearch"";");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_FullTextSearch",
                table: "AccountListings",
                columns: new[] { "Title", "Description" })
                .Annotation("Npgsql:IndexMethod", "GIN");
        }
    }
}