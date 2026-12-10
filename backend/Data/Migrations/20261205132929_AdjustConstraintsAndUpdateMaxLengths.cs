using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdjustConstraintsAndUpdateMaxLengths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_UserLists_CustomName_NotReserved",
                schema: "public",
                table: "UserLists"
            );

            migrationBuilder.DropCheckConstraint(
                name: "CK_UserLists_Name_NotBlank",
                schema: "public",
                table: "UserLists"
            );

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "public",
                table: "MediaItems",
                type: "character varying(512)",
                maxLength: 512,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "PosterPath",
                schema: "public",
                table: "MediaItems",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "OriginalTitle",
                schema: "public",
                table: "MediaItems",
                type: "character varying(512)",
                maxLength: 512,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "ImdbId",
                schema: "public",
                table: "MediaItems",
                type: "character varying(16)",
                maxLength: 16,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "BackdropPath",
                schema: "public",
                table: "MediaItems",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                schema: "identity",
                table: "AspNetUsers",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                schema: "identity",
                table: "AspNetUsers",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedUserName",
                schema: "identity",
                table: "AspNetUsers",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                schema: "identity",
                table: "AspNetUsers",
                type: "character varying(128)",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "BirthYear",
                schema: "identity",
                table: "AspNetUsers",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer"
            );

            migrationBuilder.AddCheckConstraint(
                name: "CK_UserLists_CustomName_NotReserved",
                schema: "public",
                table: "UserLists",
                sql: "\"Type\" <> 0 OR lower(btrim(\"Name\")) NOT IN ('do obejrzenia', 'favorites', 'favourites', 'obejrzane', 'ocenione produkcje', 'ocenione', 'ocenioneprodukcje', 'rated media', 'rated movies', 'rated', 'ratedmedia', 'ratedmovies', 'seen', 'to watch', 'towatch', 'ulubione', 'watched', 'watchlist')"
            );

            migrationBuilder.AddCheckConstraint(
                name: "CK_UserLists_Name_NotBlank",
                schema: "public",
                table: "UserLists",
                sql: "length(btrim(\"Name\")) >= 2"
            );

            migrationBuilder.AddCheckConstraint(
                name: "CK_RatingSubscores_Criterion_Valid",
                schema: "public",
                table: "RatingSubscores",
                sql: "\"Criterion\" BETWEEN 1 AND 5"
            );

            migrationBuilder.AddCheckConstraint(
                name: "CK_AspNetUsers_BirthYear_Range",
                schema: "identity",
                table: "AspNetUsers",
                sql: "\"BirthYear\" IS NULL OR (\"BirthYear\" BETWEEN 1900 AND EXTRACT(YEAR FROM TIMEZONE('UTC', CURRENT_TIMESTAMP))::int)"
            );

            migrationBuilder.AddCheckConstraint(
                name: "CK_AspNetUsers_Gender_Valid",
                schema: "identity",
                table: "AspNetUsers",
                sql: "\"Gender\" BETWEEN 0 AND 3"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_UserLists_CustomName_NotReserved",
                schema: "public",
                table: "UserLists"
            );

            migrationBuilder.DropCheckConstraint(
                name: "CK_UserLists_Name_NotBlank",
                schema: "public",
                table: "UserLists"
            );

            migrationBuilder.DropCheckConstraint(
                name: "CK_RatingSubscores_Criterion_Valid",
                schema: "public",
                table: "RatingSubscores"
            );

            migrationBuilder.DropCheckConstraint(
                name: "CK_AspNetUsers_BirthYear_Range",
                schema: "identity",
                table: "AspNetUsers"
            );

            migrationBuilder.DropCheckConstraint(
                name: "CK_AspNetUsers_Gender_Valid",
                schema: "identity",
                table: "AspNetUsers"
            );

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(512)",
                oldMaxLength: 512
            );

            migrationBuilder.AlterColumn<string>(
                name: "PosterPath",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256
            );

            migrationBuilder.AlterColumn<string>(
                name: "OriginalTitle",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(512)",
                oldMaxLength: 512
            );

            migrationBuilder.AlterColumn<string>(
                name: "ImdbId",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "BackdropPath",
                schema: "public",
                table: "MediaItems",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256
            );

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                schema: "identity",
                table: "AspNetUsers",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                schema: "identity",
                table: "AspNetUsers",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedUserName",
                schema: "identity",
                table: "AspNetUsers",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                schema: "identity",
                table: "AspNetUsers",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(128)",
                oldMaxLength: 128,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "BirthYear",
                schema: "identity",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true
            );

            migrationBuilder.AddCheckConstraint(
                name: "CK_UserLists_CustomName_NotReserved",
                schema: "public",
                table: "UserLists",
                sql: "\"Type\" <> 0 OR lower(btrim(\"Name\")) NOT IN ('favorites', 'favourites', 'watched', 'seen', 'watchlist', 'to watch', 'rated', 'ratedmovies', 'rated movies', 'ulubione', 'obejrzane', 'do obejrzenia', 'ocenione')"
            );

            migrationBuilder.AddCheckConstraint(
                name: "CK_UserLists_Name_NotBlank",
                schema: "public",
                table: "UserLists",
                sql: "length(btrim(\"Name\")) > 0"
            );
        }
    }
}
