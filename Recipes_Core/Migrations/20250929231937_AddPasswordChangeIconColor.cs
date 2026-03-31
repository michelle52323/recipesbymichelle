using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Recipes_Core.Migrations
{
    /// <inheritdoc />
    public partial class AddPasswordChangeIconColor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ThemeVariables",
                columns: new[] { "Id", "Description", "GroupId", "SortOrder" },
                values: new object[] { 43, "passwordIconColor", 2, 7 });

            migrationBuilder.InsertData(
                table: "ThemeVariablesColors",
                columns: new[] { "ThemeId", "ThemeVariableId", "Color" },
                values: new object[,]
                {
                    { 1, 43, "#000000" },
                    { 2, 43, "#ffffff" },
                    { 3, 43, "#00B0A0" },
                    { 4, 43, "#00321A" },
                    { 5, 43, "#00BF73" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 43 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 43 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 43 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 43 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 43 });

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 43);
        }
    }
}
