using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Recipes_Core.Migrations
{
    /// <inheritdoc />
    public partial class SeedThemeVariableTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ThemeVariables",
                columns: new[] { "Id", "Description", "GroupId", "SortOrder" },
                values: new object[,]
                {
                    { 1, "dropdownBackColor", 1, 1 },
                    { 2, "dropdownTextColor", 1, 3 },
                    { 3, "dropdownHoverBackColor", 1, 4 },
                    { 4, "dropdownHoverTextColor", 1, 6 },
                    { 5, "dropdownContentBackgroundColor", 1, 7 },
                    { 6, "dropdownContentTextColor", 1, 9 },
                    { 7, "textBoxLabelColor", 2, 1 },
                    { 8, "buttonBackgroundColor", 3, 1 },
                    { 9, "buttonTextColor", 3, 3 },
                    { 10, "buttonHoverBackgroundColor", 3, 4 },
                    { 11, "buttonHoverTextColor", 3, 6 },
                    { 12, "contentBackColor", 4, 1 },
                    { 13, "textBoxTextColor", 2, 2 },
                    { 14, "textBoxBackColor", 2, 3 },
                    { 15, "outsideBackColor", 5, 1 },
                    { 16, "textBoxBorderColor", 2, 5 },
                    { 17, "dropdownBackColorGradient", 1, 2 },
                    { 18, "dropdownHoverBackColorGradient", 1, 5 },
                    { 19, "dropdownContentBackgroundColorGradient", 1, 8 },
                    { 20, "buttonBackgroundColorGradient", 3, 2 },
                    { 21, "buttonHoverBackgroundColorGradient", 3, 5 },
                    { 22, "contentBackColorGradient", 4, 2 },
                    { 23, "textBoxBackColorGradient", 2, 4 },
                    { 24, "outsideBackColorGradient", 5, 2 },
                    { 25, "contentHeaderBackColor", 7, 1 },
                    { 26, "contentHeaderBackColorGradient", 7, 2 },
                    { 27, "contentHeaderTextColor", 7, 3 },
                    { 28, "contentTextColor", 7, 4 },
                    { 29, "linkTextColor", 7, 5 },
                    { 30, "radioLabelColor", 8, 1 },
                    { 31, "radioHoverColor", 8, 2 },
                    { 32, "radioCheckColor", 8, 3 },
                    { 33, "dialogHeaderBackColor", 9, 1 },
                    { 34, "dialogHeaderBackColorGradient", 9, 2 },
                    { 35, "dialogHeaderTextColor", 9, 3 },
                    { 36, "dialogContentBackColor", 9, 4 },
                    { 37, "dialogContentBackColorGradient", 9, 5 },
                    { 38, "dialogContentTextColor", 9, 6 },
                    { 39, "sortableBorder", 10, 1 },
                    { 40, "sortableHighlightBackColor", 10, 2 },
                    { 41, "sortableHighlightBackColorGradient", 10, 3 },
                    { 42, "textBoxBorderColorSelected", 2, 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "ThemeVariables",
                keyColumn: "Id",
                keyValue: 42);
        }
    }
}
