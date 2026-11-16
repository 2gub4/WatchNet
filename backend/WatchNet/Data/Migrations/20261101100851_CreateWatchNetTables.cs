using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WatchNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreateWatchNetTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(name: "public");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RegistrationDate",
                schema: "identity",
                table: "AspNetUsers",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone"
            );

            migrationBuilder.AlterColumn<string>(
                name: "ProfilePicturePath",
                schema: "identity",
                table: "AspNetUsers",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text"
            );

            migrationBuilder.Sql(
                @"
                UPDATE identity.""AspNetUsers""
                SET ""Gender"" = CASE
                    WHEN ""Gender"" = 'NotSpecified' THEN '0'
                    WHEN ""Gender"" = 'Female'       THEN '1'
                    WHEN ""Gender"" = 'Male'         THEN '2'
                    ELSE '0'
                END
                "
            );

            migrationBuilder.Sql(
                @"
                ALTER TABLE identity.""AspNetUsers""
                    ALTER COLUMN ""Gender"" TYPE integer USING ""Gender""::integer
                "
            );

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                schema: "identity",
                table: "AspNetUsers",
                type: "text",
                nullable: true
            );

            migrationBuilder.CreateTable(
                name: "MediaItems",
                schema: "public",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    TmdbId = table.Column<int>(type: "integer", nullable: false),
                    ImdbId = table.Column<string>(type: "text", nullable: true),
                    Title = table.Column<string>(type: "text", nullable: true),
                    OriginalTitle = table.Column<string>(type: "text", nullable: true),
                    PosterPath = table.Column<string>(type: "text", nullable: true),
                    ReleaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MediaType = table.Column<int>(type: "integer", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediaItems", x => x.Id);
                    table.CheckConstraint(
                        "CK_MediaItems_MediaType_Valid",
                        "\"MediaType\" IN (0, 1)"
                    );
                    table.CheckConstraint("CK_MediaItems_TmdbId_Positive", "\"TmdbId\" > 0");
                }
            );

            migrationBuilder.CreateTable(
                name: "UserLists",
                schema: "public",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLists", x => x.Id);
                    table.CheckConstraint(
                        "CK_UserLists_CustomName_NotReserved",
                        "\"Type\" <> 0 OR lower(btrim(\"Name\")) NOT IN ('favorites', 'watched', 'watchlist', 'ratedmovies', 'ulubione', 'obejrzane', 'do obejrzenia', 'ocenione')"
                    );
                    table.CheckConstraint(
                        "CK_UserLists_Name_NotBlank",
                        "length(btrim(\"Name\")) > 0"
                    );
                    table.CheckConstraint("CK_UserLists_Type_Valid", "\"Type\" BETWEEN 0 AND 4");
                    table.ForeignKey(
                        name: "FK_UserLists_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "UserLoginsHistory",
                schema: "public",
                columns: table => new
                {
                    Id = table
                        .Column<long>(type: "bigint", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginTime = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLoginsHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLoginsHistory_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Ratings",
                schema: "public",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    MediaItemId = table.Column<int>(type: "integer", nullable: false),
                    OverallScore = table.Column<decimal>(
                        type: "numeric(3,1)",
                        precision: 3,
                        scale: 1,
                        nullable: false
                    ),
                    Comment = table.Column<string>(
                        type: "character varying(2000)",
                        maxLength: 2000,
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP"
                    ),
                    UpdatedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                    table.CheckConstraint(
                        "CK_Ratings_OverallScore_Range",
                        "\"OverallScore\" >= 1.0 AND \"OverallScore\" <= 10.0"
                    );
                    table.ForeignKey(
                        name: "FK_Ratings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Ratings_MediaItems_MediaItemId",
                        column: x => x.MediaItemId,
                        principalSchema: "public",
                        principalTable: "MediaItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ListItems",
                schema: "public",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    UserListId = table.Column<int>(type: "integer", nullable: false),
                    MediaItemId = table.Column<int>(type: "integer", nullable: false),
                    AddedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListItems_MediaItems_MediaItemId",
                        column: x => x.MediaItemId,
                        principalSchema: "public",
                        principalTable: "MediaItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_ListItems_UserLists_UserListId",
                        column: x => x.UserListId,
                        principalSchema: "public",
                        principalTable: "UserLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "RatingSubscores",
                schema: "public",
                columns: table => new
                {
                    RatingId = table.Column<int>(type: "integer", nullable: false),
                    Criterion = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<int>(type: "integer", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RatingSubscores", x => new { x.RatingId, x.Criterion });
                    table.CheckConstraint(
                        "CK_RatingSubscores_Value_Range",
                        "\"Value\" BETWEEN 1 AND 10"
                    );
                    table.ForeignKey(
                        name: "FK_RatingSubscores_Ratings_RatingId",
                        column: x => x.RatingId,
                        principalSchema: "public",
                        principalTable: "Ratings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_ListItems_MediaItemId",
                schema: "public",
                table: "ListItems",
                column: "MediaItemId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ListItems_UserListId_MediaItemId",
                schema: "public",
                table: "ListItems",
                columns: new[] { "UserListId", "MediaItemId" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_MediaItems_TmdbId_MediaType",
                schema: "public",
                table: "MediaItems",
                columns: new[] { "TmdbId", "MediaType" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_MediaItemId_CreatedAt",
                schema: "public",
                table: "Ratings",
                columns: new[] { "MediaItemId", "CreatedAt" }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_UserId_MediaItemId",
                schema: "public",
                table: "Ratings",
                columns: new[] { "UserId", "MediaItemId" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_UserLists_UserId_CreatedAt",
                schema: "public",
                table: "UserLists",
                columns: new[] { "UserId", "CreatedAt" }
            );

            migrationBuilder.CreateIndex(
                name: "IX_UserLists_UserId_Name",
                schema: "public",
                table: "UserLists",
                columns: new[] { "UserId", "Name" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_UserLists_UserId_Type",
                schema: "public",
                table: "UserLists",
                columns: new[] { "UserId", "Type" },
                unique: true,
                filter: "\"Type\" <> 0"
            );

            migrationBuilder.CreateIndex(
                name: "IX_UserLoginsHistory_UserId_LoginTime",
                schema: "public",
                table: "UserLoginsHistory",
                columns: new[] { "UserId", "LoginTime" }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ListItems", schema: "public");

            migrationBuilder.DropTable(name: "RatingSubscores", schema: "public");

            migrationBuilder.DropTable(name: "UserLoginsHistory", schema: "public");

            migrationBuilder.DropTable(name: "UserLists", schema: "public");

            migrationBuilder.DropTable(name: "Ratings", schema: "public");

            migrationBuilder.DropTable(name: "MediaItems", schema: "public");

            migrationBuilder.DropColumn(name: "FullName", schema: "identity", table: "AspNetUsers");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RegistrationDate",
                schema: "identity",
                table: "AspNetUsers",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP"
            );

            migrationBuilder.AlterColumn<string>(
                name: "ProfilePicturePath",
                schema: "identity",
                table: "AspNetUsers",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldNullable: true
            );

            migrationBuilder.Sql(
                @"
                ALTER TABLE identity.""AspNetUsers""
                    ALTER COLUMN ""Gender"" TYPE text USING ""Gender""::text
                "
            );

            migrationBuilder.Sql(
                @"
                UPDATE identity.""AspNetUsers""
                SET ""Gender"" = CASE
                    WHEN ""Gender"" = '0' THEN 'NotSpecified'
                    WHEN ""Gender"" = '1' THEN 'Female'
                    WHEN ""Gender"" = '2' THEN 'Male'
                    ELSE 'NotSpecified'
                END
                "
            );
        }
    }
}
