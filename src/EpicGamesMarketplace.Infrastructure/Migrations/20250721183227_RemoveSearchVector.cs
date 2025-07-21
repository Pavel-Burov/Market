using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EpicGamesMarketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSearchVector : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Use DROP INDEX IF EXISTS to avoid error if index doesn't exist
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS ""IX_AccountListings_SearchVector"";");

            // Use DROP COLUMN IF EXISTS to avoid error if column doesn't exist
            migrationBuilder.Sql(@"ALTER TABLE ""AccountListings"" DROP COLUMN IF EXISTS ""SearchVector"";");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SearchVector",
                table: "AccountListings",
                type: "text",
                nullable: true,
                computedColumnSql: "to_tsvector('english', coalesce(\"Title\", '') || ' ' || coalesce(\"Description\", ''))",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountListings_SearchVector",
                table: "AccountListings",
                column: "SearchVector")
                .Annotation("Npgsql:IndexMethod", "GIN");
        }
    }
}
