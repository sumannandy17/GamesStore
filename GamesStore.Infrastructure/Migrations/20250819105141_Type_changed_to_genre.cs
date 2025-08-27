using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamesStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Type_changed_to_genre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type",
                table: "products",
                newName: "Genre");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Genre",
                table: "products",
                newName: "Type");
        }
    }
}
