using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class UserListAndMediaItemUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "public",
                table: "UserLists",
                newName: "CreationTime"
            );

            migrationBuilder.RenameIndex(
                name: "IX_UserLists_UserId_CreatedAt",
                schema: "public",
                table: "UserLists",
                newName: "IX_UserLists_UserId_CreationTime"
            );

            migrationBuilder.AddColumn<string>(
                name: "Color",
                schema: "public",
                table: "UserLists",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "public",
                table: "UserLists",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "PosterPath",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "OriginalTitle",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "BackdropPath",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: false,
                defaultValue: ""
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "Color", schema: "public", table: "UserLists");

            migrationBuilder.DropColumn(name: "Description", schema: "public", table: "UserLists");

            migrationBuilder.DropColumn(
                name: "BackdropPath",
                schema: "public",
                table: "MediaItems"
            );

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                schema: "public",
                table: "UserLists",
                newName: "CreatedAt"
            );

            migrationBuilder.RenameIndex(
                name: "IX_UserLists_UserId_CreationTime",
                schema: "public",
                table: "UserLists",
                newName: "IX_UserLists_UserId_CreatedAt"
            );

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "PosterPath",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "OriginalTitle",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text"
            );
        }
    }
}
