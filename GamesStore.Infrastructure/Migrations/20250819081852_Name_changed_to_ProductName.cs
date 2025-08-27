using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamesStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Name_changed_to_ProductName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "products",
                newName: "ProductName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProductName",
                table: "products",
                newName: "Name");
        }
    }
}
