using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventCatalogApi.Migrations
{
    /// <inheritdoc />
    public partial class SmallUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "price",
                table: "EventCatalog",
                newName: "Price");

            migrationBuilder.AddColumn<string>(
                name: "Venue",
                table: "EventCatalog",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Venue",
                table: "EventCatalog");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "EventCatalog",
                newName: "price");
        }
    }
}
