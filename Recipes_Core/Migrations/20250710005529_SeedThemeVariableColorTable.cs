using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Recipes_Core.Migrations
{
    /// <inheritdoc />
    public partial class SeedThemeVariableColorTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ThemeVariablesColors",
                columns: new[] { "ThemeId", "ThemeVariableId", "Color" },
                values: new object[,]
                {
                    { 1, 1, "#0058f2" },
                    { 1, 2, "#ffffff" },
                    { 1, 3, "#0030a0" },
                    { 1, 4, "#FFFFFF" },
                    { 1, 5, "#0058f2" },
                    { 1, 6, "#FFFFFF" },
                    { 1, 7, "#0048d1" },
                    { 1, 8, "#0058f2" },
                    { 1, 9, "#ffffff" },
                    { 1, 10, "#0030a0" },
                    { 1, 11, "#ffffff" },
                    { 1, 12, "#ffffff" },
                    { 1, 13, "#000000" },
                    { 1, 14, "#A0C2FF" },
                    { 1, 15, "#f3f5f7" },
                    { 1, 16, "#0000ee" },
                    { 1, 17, "#3178dd" },
                    { 1, 18, "#0042b8" },
                    { 1, 19, "#3178dd" },
                    { 1, 20, "#3178dd" },
                    { 1, 21, "#0042b8" },
                    { 1, 22, "#efefef" },
                    { 1, 23, "#78AFFF" },
                    { 1, 24, "#e3e5e7" },
                    { 1, 25, "#0054ff" },
                    { 1, 26, "#1074ef" },
                    { 1, 27, "#ffffff" },
                    { 1, 28, "#0038a1" },
                    { 1, 29, "#0038a1" },
                    { 1, 30, "#0048d1" },
                    { 1, 31, "#003cb5" },
                    { 1, 32, "#0048d1" },
                    { 1, 33, "#0054ff" },
                    { 1, 34, "#1074ef" },
                    { 1, 35, "#ffffff" },
                    { 1, 36, "#c3c5c7" },
                    { 1, 37, "#b3b5b7" },
                    { 1, 38, "#00143f" },
                    { 1, 39, "#0048d1" },
                    { 1, 40, "#0048d1" },
                    { 1, 41, "#0058f2" },
                    { 1, 42, "#101010" },
                    { 2, 1, "#131210" },
                    { 2, 2, "#ffffff" },
                    { 2, 3, "#050302" },
                    { 2, 4, "#ffffff" },
                    { 2, 5, "#1f1e1c" },
                    { 2, 6, "#ffffff" },
                    { 2, 7, "#ffffff" },
                    { 2, 8, "#131210" },
                    { 2, 9, "#ffffff" },
                    { 2, 10, "#050302" },
                    { 2, 11, "#ffffff" },
                    { 2, 12, "#343434" },
                    { 2, 13, "#ffffff" },
                    { 2, 14, "#141414" },
                    { 2, 15, "#0c0a08" },
                    { 2, 16, "#18b5ea" },
                    { 2, 17, "#232220" },
                    { 2, 18, "#151312" },
                    { 2, 19, "#2f2e2c" },
                    { 2, 20, "#232220" },
                    { 2, 21, "#151312" },
                    { 2, 22, "#444444" },
                    { 2, 23, "#242424" },
                    { 2, 24, "#1c1a18" },
                    { 2, 25, "#131210" },
                    { 2, 26, "#232220" },
                    { 2, 27, "#ffffff" },
                    { 2, 28, "#ffffff" },
                    { 2, 29, "#ffffff" },
                    { 2, 30, "#ffffff" },
                    { 2, 31, "#bbbbbb" },
                    { 2, 32, "#ffffff" },
                    { 2, 33, "#131210" },
                    { 2, 34, "#232220" },
                    { 2, 35, "#ffffff" },
                    { 2, 36, "#acaaa8" },
                    { 2, 37, "#bcbab8" },
                    { 2, 38, "#000000" },
                    { 2, 39, "#ffffff" },
                    { 2, 40, "#ffffff" },
                    { 2, 41, "#dfdfdf" },
                    { 2, 42, "#FFFFFF" },
                    { 3, 1, "#0B5257" },
                    { 3, 2, "#ffffff" },
                    { 3, 3, "#0E3733" },
                    { 3, 4, "#ffffff" },
                    { 3, 5, "#0B5257" },
                    { 3, 6, "#ffffff" },
                    { 3, 7, "#00B0A0" },
                    { 3, 8, "#0B5257" },
                    { 3, 9, "#ffffff" },
                    { 3, 10, "#0E2723" },
                    { 3, 11, "#ffffff" },
                    { 3, 12, "#000000" },
                    { 3, 13, "#00B0A0" },
                    { 3, 14, "#0B4A4F" },
                    { 3, 15, "#0C0A08" },
                    { 3, 16, "#18b5ea" },
                    { 3, 17, "#123D3A" },
                    { 3, 18, "#0E3733" },
                    { 3, 19, "#1A3F3A" },
                    { 3, 20, "#1A3F3A" },
                    { 3, 21, "#0E3733" },
                    { 3, 22, "#101010" },
                    { 3, 23, "#242424" },
                    { 3, 24, "#1C1A18" },
                    { 3, 25, "#0B5257" },
                    { 3, 26, "#1A3F3A" },
                    { 3, 27, "#00B8A8" },
                    { 3, 28, "#00B0A0" },
                    { 3, 29, "#00B0A0" },
                    { 3, 30, "#00B0A0" },
                    { 3, 31, "#006D5B" },
                    { 3, 32, "#00B0A0" },
                    { 3, 33, "#0B5257" },
                    { 3, 34, "#1A3F3A" },
                    { 3, 35, "#00B8A8" },
                    { 3, 36, "#acaaa8" },
                    { 3, 37, "#bcbab8" },
                    { 3, 38, "#001205" },
                    { 3, 39, "#008080" },
                    { 3, 40, "#008080" },
                    { 3, 41, "#20a295" },
                    { 3, 42, "#FFFFFF" },
                    { 4, 1, "#009837" },
                    { 4, 2, "#ffffff" },
                    { 4, 3, "#115543" },
                    { 4, 4, "#ffffff" },
                    { 4, 5, "#00751F" },
                    { 4, 6, "#ffffff" },
                    { 4, 7, "#009837" },
                    { 4, 8, "#009837" },
                    { 4, 9, "#ffffff" },
                    { 4, 10, "#115543" },
                    { 4, 11, "#ffffff" },
                    { 4, 12, "#f7fffe" },
                    { 4, 13, "#00321A" },
                    { 4, 14, "#31C74D" },
                    { 4, 15, "#fafefd" },
                    { 4, 16, "#008000" },
                    { 4, 17, "#10a847" },
                    { 4, 18, "#107847" },
                    { 4, 19, "#10a847" },
                    { 4, 20, "#10a847" },
                    { 4, 21, "#107847" },
                    { 4, 22, "#e7efee" },
                    { 4, 23, "#37B74D" },
                    { 4, 24, "#eaeeed" },
                    { 4, 25, "#009837" },
                    { 4, 26, "#10a847" },
                    { 4, 27, "#ffffff" },
                    { 4, 28, "#006327" },
                    { 4, 29, "#006327" },
                    { 4, 30, "#009837" },
                    { 4, 31, "#006235" },
                    { 4, 32, "#009837" },
                    { 4, 33, "#009837" },
                    { 4, 34, "#10a847" },
                    { 4, 35, "#ffffff" },
                    { 4, 36, "#cacecd" },
                    { 4, 37, "#babebd" },
                    { 4, 38, "#003225" },
                    { 4, 39, "#009837" },
                    { 4, 40, "#009837" },
                    { 4, 41, "#208255" },
                    { 4, 42, "#101010" },
                    { 5, 1, "#0e7733" },
                    { 5, 2, "#ffffff" },
                    { 5, 3, "#0e5723" },
                    { 5, 4, "#ffffff" },
                    { 5, 5, "#0e7733" },
                    { 5, 6, "#ffffff" },
                    { 5, 7, "#00BF73" },
                    { 5, 8, "#0e7733" },
                    { 5, 9, "#ffffff" },
                    { 5, 10, "#0e5723" },
                    { 5, 11, "#ffffff" },
                    { 5, 12, "#000000" },
                    { 5, 13, "#00BF73" },
                    { 5, 14, "#0C4D40" },
                    { 5, 15, "#0c0a08" },
                    { 5, 16, "#18aa45" },
                    { 5, 17, "#184615" },
                    { 5, 18, "#083605" },
                    { 5, 19, "#184615" },
                    { 5, 20, "#184615" },
                    { 5, 21, "#083605" },
                    { 5, 22, "#101010" },
                    { 5, 23, "#242424" },
                    { 5, 24, "#1c1a18" },
                    { 5, 25, "#0e7733" },
                    { 5, 26, "#184615" },
                    { 5, 27, "#003225" },
                    { 5, 28, "#00BF73" },
                    { 5, 29, "#00BF73" },
                    { 5, 30, "#00BF73" },
                    { 5, 31, "#007235" },
                    { 5, 32, "#00BF73" },
                    { 5, 33, "#0e7733" },
                    { 5, 34, "#184615" },
                    { 5, 35, "#001A25" },
                    { 5, 36, "#acaaa8" },
                    { 5, 37, "#bcbab8" },
                    { 5, 38, "#001A25" },
                    { 5, 39, "#00BF73" },
                    { 5, 40, "#00BF73" },
                    { 5, 41, "#149F53" },
                    { 5, 42, "#FFFFFF" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 6 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 7 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 8 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 9 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 10 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 11 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 12 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 13 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 14 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 15 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 16 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 17 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 18 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 19 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 20 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 21 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 22 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 23 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 24 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 25 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 26 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 27 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 28 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 29 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 30 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 31 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 32 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 33 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 34 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 35 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 36 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 37 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 38 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 39 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 40 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 41 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 1, 42 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 4 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 7 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 8 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 9 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 10 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 11 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 12 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 13 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 14 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 15 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 16 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 17 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 18 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 19 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 20 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 21 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 22 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 23 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 24 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 25 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 26 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 27 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 28 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 29 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 30 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 31 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 32 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 33 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 34 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 35 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 36 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 37 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 38 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 39 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 40 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 41 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 2, 42 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 4 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 5 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 6 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 7 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 8 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 9 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 10 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 11 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 12 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 13 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 14 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 15 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 16 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 17 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 18 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 19 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 20 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 21 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 22 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 23 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 24 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 25 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 26 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 27 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 28 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 29 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 30 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 31 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 32 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 33 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 34 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 35 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 36 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 37 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 38 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 39 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 40 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 41 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 3, 42 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 5 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 6 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 7 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 8 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 9 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 10 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 11 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 12 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 13 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 14 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 15 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 16 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 17 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 18 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 19 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 20 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 21 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 22 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 23 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 24 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 25 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 26 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 27 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 28 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 29 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 30 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 31 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 32 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 33 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 34 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 35 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 36 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 37 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 38 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 39 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 40 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 41 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 4, 42 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 2 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 3 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 6 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 7 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 8 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 9 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 10 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 11 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 12 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 13 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 14 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 15 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 16 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 17 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 18 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 19 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 20 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 21 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 22 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 23 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 24 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 25 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 26 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 27 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 28 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 29 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 30 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 31 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 32 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 33 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 34 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 35 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 36 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 37 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 38 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 39 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 40 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 41 });

            migrationBuilder.DeleteData(
                table: "ThemeVariablesColors",
                keyColumns: new[] { "ThemeId", "ThemeVariableId" },
                keyValues: new object[] { 5, 42 });
        }
    }
}
