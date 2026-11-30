using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPreferredLanguageToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsPublic",
                schema: "public",
                table: "UserLists",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean"
            );

            migrationBuilder.AlterColumn<bool>(
                name: "IsProfilePublic",
                schema: "identity",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean"
            );

            migrationBuilder.AddColumn<int>(
                name: "PreferredLanguage",
                schema: "identity",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0
            );

            migrationBuilder.AddCheckConstraint(
                name: "CK_AspNetUsers_PreferredLanguage_Valid",
                schema: "identity",
                table: "AspNetUsers",
                sql: "\"PreferredLanguage\" IN (0, 1)"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_AspNetUsers_PreferredLanguage_Valid",
                schema: "identity",
                table: "AspNetUsers"
            );

            migrationBuilder.DropColumn(
                name: "PreferredLanguage",
                schema: "identity",
                table: "AspNetUsers"
            );

            migrationBuilder.AlterColumn<bool>(
                name: "IsPublic",
                schema: "public",
                table: "UserLists",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false
            );

            migrationBuilder.AlterColumn<bool>(
                name: "IsProfilePublic",
                schema: "identity",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false
            );
        }
    }
}
