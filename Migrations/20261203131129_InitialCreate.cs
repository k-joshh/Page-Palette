using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Page___Palette.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MoodTags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ColorHex = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MoodTags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Soundtracks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ArtistOrCreator = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Platform = table.Column<string>(type: "text", nullable: false),
                    Genre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ExternalUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Soundtracks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VisualAssets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    FilePath = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisualAssets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CreativeProjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    AuthorOrPenName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ProjectType = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    TotalTarget = table.Column<int>(type: "integer", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: true),
                    CoverImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    AccentColor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    StampId = table.Column<int>(type: "integer", nullable: true),
                    FrameId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreativeProjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreativeProjects_VisualAssets_FrameId",
                        column: x => x.FrameId,
                        principalTable: "VisualAssets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CreativeProjects_VisualAssets_StampId",
                        column: x => x.StampId,
                        principalTable: "VisualAssets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CreativeSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreativeProjectId = table.Column<int>(type: "integer", nullable: false),
                    SoundtrackId = table.Column<int>(type: "integer", nullable: true),
                    SessionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    AmountCompleted = table.Column<int>(type: "integer", nullable: false),
                    PacingRating = table.Column<int>(type: "integer", nullable: false),
                    CozyDarkRating = table.Column<int>(type: "integer", nullable: false),
                    EmotionalWeightRating = table.Column<int>(type: "integer", nullable: false),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreativeSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreativeSessions_CreativeProjects_CreativeProjectId",
                        column: x => x.CreativeProjectId,
                        principalTable: "CreativeProjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CreativeSessions_Soundtracks_SoundtrackId",
                        column: x => x.SoundtrackId,
                        principalTable: "Soundtracks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CreativeSessionMoodTag",
                columns: table => new
                {
                    MoodTagsId = table.Column<int>(type: "integer", nullable: false),
                    SessionsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreativeSessionMoodTag", x => new { x.MoodTagsId, x.SessionsId });
                    table.ForeignKey(
                        name: "FK_CreativeSessionMoodTag_CreativeSessions_SessionsId",
                        column: x => x.SessionsId,
                        principalTable: "CreativeSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CreativeSessionMoodTag_MoodTags_MoodTagsId",
                        column: x => x.MoodTagsId,
                        principalTable: "MoodTags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CreativeProjects_FrameId",
                table: "CreativeProjects",
                column: "FrameId");

            migrationBuilder.CreateIndex(
                name: "IX_CreativeProjects_StampId",
                table: "CreativeProjects",
                column: "StampId");

            migrationBuilder.CreateIndex(
                name: "IX_CreativeSessionMoodTag_SessionsId",
                table: "CreativeSessionMoodTag",
                column: "SessionsId");

            migrationBuilder.CreateIndex(
                name: "IX_CreativeSessions_CreativeProjectId",
                table: "CreativeSessions",
                column: "CreativeProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_CreativeSessions_SoundtrackId",
                table: "CreativeSessions",
                column: "SoundtrackId");

            migrationBuilder.CreateIndex(
                name: "IX_MoodTags_Name",
                table: "MoodTags",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CreativeSessionMoodTag");

            migrationBuilder.DropTable(
                name: "CreativeSessions");

            migrationBuilder.DropTable(
                name: "MoodTags");

            migrationBuilder.DropTable(
                name: "CreativeProjects");

            migrationBuilder.DropTable(
                name: "Soundtracks");

            migrationBuilder.DropTable(
                name: "VisualAssets");
        }
    }
}
