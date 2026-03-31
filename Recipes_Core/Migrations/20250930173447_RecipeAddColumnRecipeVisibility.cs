using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recipes_Core.Migrations
{
    /// <inheritdoc />
    public partial class RecipeAddColumnRecipeVisibility : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RecipeVisibility",
                table: "Recipes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RecipeVisibility",
                table: "Recipes");
        }
    }
}
