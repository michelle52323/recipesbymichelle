using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Recipes_Core.Migrations
{
    /// <inheritdoc />
    public partial class AddAndSeedUnitsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Abbreviation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    System = table.Column<int>(type: "int", nullable: true),
                    Plural = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Units",
                columns: new[] { "Id", "Abbreviation", "Description", "Plural", "System" },
                values: new object[,]
                {
                    { 1, "lb", "pound", "pounds", 0 },
                    { 2, "oz", "ounce", "ounces", 0 },
                    { 3, "gal", "gallon", "gallons", 0 },
                    { 4, "qt", "quart", "quarts", 0 },
                    { 5, "pt", "pint", "pints", 0 },
                    { 6, "cup", "cup", "cup", 0 },
                    { 7, "fl oz", "fluid ounce", "fluid ounces", 0 },
                    { 8, "Tbsp", "tablespoon", "tablespoons", 0 },
                    { 9, "tsp", "teaspoon", "teaspoons", 0 },
                    { 10, "can", "can", "can", 0 },
                    { 11, "cans", "cans", "cans", 0 },
                    { 12, "cups", "cups", "cups", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Units");
        }
    }
}
