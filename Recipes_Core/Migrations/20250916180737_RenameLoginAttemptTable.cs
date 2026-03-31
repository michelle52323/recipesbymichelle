using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recipes_Core.Migrations
{
    /// <inheritdoc />
    public partial class RenameLoginAttemptTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_loginAttempts_Users_UserId",
                table: "loginAttempts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_loginAttempts",
                table: "loginAttempts");

            migrationBuilder.RenameTable(
                name: "loginAttempts",
                newName: "LoginAttempts");

            migrationBuilder.RenameIndex(
                name: "IX_loginAttempts_UserId",
                table: "LoginAttempts",
                newName: "IX_LoginAttempts_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LoginAttempts",
                table: "LoginAttempts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LoginAttempts_Users_UserId",
                table: "LoginAttempts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoginAttempts_Users_UserId",
                table: "LoginAttempts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LoginAttempts",
                table: "LoginAttempts");

            migrationBuilder.RenameTable(
                name: "LoginAttempts",
                newName: "loginAttempts");

            migrationBuilder.RenameIndex(
                name: "IX_LoginAttempts_UserId",
                table: "loginAttempts",
                newName: "IX_loginAttempts_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_loginAttempts",
                table: "loginAttempts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_loginAttempts_Users_UserId",
                table: "loginAttempts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
