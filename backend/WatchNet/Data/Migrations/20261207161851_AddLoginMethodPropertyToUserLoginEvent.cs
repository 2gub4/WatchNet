using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLoginMethodPropertyToUserLoginEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Method",
                schema: "public",
                table: "UserLoginsHistory",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_UserLoginsHistory_Method_Valid",
                schema: "public",
                table: "UserLoginsHistory",
                sql: "\"Method\" IN (0, 1, 2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_UserLoginsHistory_Method_Valid",
                schema: "public",
                table: "UserLoginsHistory");

            migrationBuilder.DropColumn(
                name: "Method",
                schema: "public",
                table: "UserLoginsHistory");
        }
    }
}
