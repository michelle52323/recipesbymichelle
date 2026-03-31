using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Recipes_Core.Migrations
{
    /// <inheritdoc />
    public partial class AddStepsTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.CreateTable(
                name: "Steps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", maxLength: 50, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Steps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecipeSteps",
                columns: table => new
                {
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    StepId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeSteps", x => new { x.RecipeId, x.StepId });
                    table.ForeignKey(
                        name: "FK_RecipeSteps_Steps_StepId",
                        column: x => x.StepId,
                        principalTable: "Steps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 3 },
                column: "Color",
                value: "#073411");

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 10 },
                column: "Color",
                value: "#073411");

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 18 },
                column: "Color",
                value: "#0F3510");

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 21 },
                column: "Color",
                value: "#0F3510");

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 27 },
                column: "Color",
                value: "#002225");

            migrationBuilder.UpdateData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Abbreviation", "Plural" },
                values: new object[] { null, "cans" });

            migrationBuilder.UpdateData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Abbreviation", "Description", "Plural", "System" },
                values: new object[] { null, "cup", "cups", null });

            migrationBuilder.CreateIndex(
                name: "IX_RecipeSteps_StepId",
                table: "RecipeSteps",
                column: "StepId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecipeSteps");

            migrationBuilder.DropTable(
                name: "Steps");

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 3 },
                column: "Color",
                value: "#0e5723");

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 10 },
                column: "Color",
                value: "#0e5723");

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 18 },
                column: "Color",
                value: "#083605");

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 21 },
                column: "Color",
                value: "#083605");

            migrationBuilder.UpdateData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 27 },
                column: "Color",
                value: "#003225");

            migrationBuilder.UpdateData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Abbreviation", "Plural" },
                values: new object[] { "can", "can" });

            migrationBuilder.UpdateData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Abbreviation", "Description", "Plural", "System" },
                values: new object[] { "cans", "cans", "cans", 0 });

            migrationBuilder.InsertData(
                table: "Units",
                columns: new[] { "Id", "Abbreviation", "Description", "Plural", "System" },
                values: new object[,]
                {
                    { 6, "cup", "cup", "cup", 0 },
                    { 12, "cups", "cups", "cups", null }
                });
        }
    }
}
