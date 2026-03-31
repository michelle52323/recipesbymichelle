using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Recipes_Core.Migrations
{
    /// <inheritdoc />
    public partial class AddAndSeedFractionDecimalsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FractionDecimals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fraction = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Decimal = table.Column<float>(type: "real", nullable: true),
                    Primary = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FractionDecimals", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "FractionDecimals",
                columns: new[] { "Id", "Decimal", "Fraction", "Primary" },
                values: new object[,]
                {
                    { 1, 0.0625f, "1/16", true },
                    { 2, 0.125f, "1/8", true },
                    { 3, 0.1875f, "3/16", true },
                    { 4, 0.25f, "1/4", true },
                    { 5, 0.3125f, "5/16", true },
                    { 6, 0.375f, "3/8", true },
                    { 7, 0.4375f, "7/16", true },
                    { 8, 0.5f, "1/2", true },
                    { 9, 0.5625f, "9/16", true },
                    { 10, 0.625f, "5/8", true },
                    { 11, 0.6875f, "11/16", true },
                    { 12, 0.75f, "3/4", true },
                    { 13, 0.8125f, "13/16", true },
                    { 14, 0.875f, "7/8", true },
                    { 15, 0.9375f, "15/16", true },
                    { 16, 0.25f, "4/16", false },
                    { 17, 0.125f, "2/16", false },
                    { 18, 0.375f, "6/16", false },
                    { 19, 0.5f, "8/16", false },
                    { 20, 0.625f, "10/16", false },
                    { 21, 0.75f, "12/16", false },
                    { 22, 0.875f, "14/16", false },
                    { 23, 0.25f, "2/8", false },
                    { 24, 0.5f, "4/8", false },
                    { 25, 0.75f, "6/8", false },
                    { 26, 0.5f, "2/4", false },
                    { 27, 0.333f, "1/3", true },
                    { 28, 0.667f, "2/3", true },
                    { 29, 0.2f, "1/5", true },
                    { 30, 0.4f, "2/5", true },
                    { 31, 0.6f, "3/5", true },
                    { 32, 0.8f, "4/5", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FractionDecimals");
        }
    }
}
