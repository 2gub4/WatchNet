using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsProfilePublicPropertyToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsProfilePublic",
                schema: "identity",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsProfilePublic",
                schema: "identity",
                table: "AspNetUsers"
            );
        }
    }
}
