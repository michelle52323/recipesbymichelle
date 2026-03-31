using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recipes_Core.Migrations
{
    /// <inheritdoc />
    public partial class LoginAttemptAddEmailColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "LoginAttempts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserName",
                table: "LoginAttempts");
        }
    }
}
