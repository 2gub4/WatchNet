using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateReservedListNamesCheckConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_UserLists_CustomName_NotReserved",
                schema: "public",
                table: "UserLists"
            );

            migrationBuilder.AddCheckConstraint(
                name: "CK_UserLists_CustomName_NotReserved",
                schema: "public",
                table: "UserLists",
                sql: "\"Type\" <> 0 OR lower(btrim(\"Name\")) NOT IN ('favorites', 'favourites', 'watched', 'seen', 'watchlist', 'to watch', 'rated', 'ratedmovies', 'rated movies', 'ulubione', 'obejrzane', 'do obejrzenia', 'ocenione')"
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

            migrationBuilder.AddCheckConstraint(
                name: "CK_UserLists_CustomName_NotReserved",
                schema: "public",
                table: "UserLists",
                sql: "\"Type\" <> 0 OR lower(btrim(\"Name\")) NOT IN ('favorites', 'watched', 'watchlist', 'ratedmovies', 'ulubione', 'obejrzane', 'do obejrzenia', 'ocenione')"
            );
        }
    }
}
