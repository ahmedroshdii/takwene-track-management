using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TrackManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Artists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    Country = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dsps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dsps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tracks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ArtistId = table.Column<int>(type: "INTEGER", nullable: false),
                    Isrc = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                    ReleaseDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Genre = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tracks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tracks_Artists_ArtistId",
                        column: x => x.ArtistId,
                        principalTable: "Artists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrackDistributions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TrackId = table.Column<int>(type: "INTEGER", nullable: false),
                    DspId = table.Column<int>(type: "INTEGER", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackDistributions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrackDistributions_Dsps_DspId",
                        column: x => x.DspId,
                        principalTable: "Dsps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrackDistributions_Tracks_TrackId",
                        column: x => x.TrackId,
                        principalTable: "Tracks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Artists",
                columns: new[] { "Id", "Country", "Email", "Name" },
                values: new object[,]
                {
                    { 1, "LB", "layla.haddad@example.com", "Layla Haddad" },
                    { 2, "EG", "omar.elmasry@example.com", "Omar El-Masry" },
                    { 3, "SA", "noura.alqahtani@example.com", "Noura Al-Qahtani" },
                    { 4, "MA", "yassine.benali@example.com", "Yassine Benali" }
                });

            migrationBuilder.InsertData(
                table: "Dsps",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Spotify" },
                    { 2, "Apple Music" },
                    { 3, "YouTube" }
                });

            migrationBuilder.InsertData(
                table: "Tracks",
                columns: new[] { "Id", "ArtistId", "Genre", "Isrc", "ReleaseDate", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Arabic Pop", "LBA1A2400001", new DateOnly(2024, 3, 15), "Distributed", "Beirut Nights" },
                    { 2, 1, "Indie", "LBA1A2500002", new DateOnly(2025, 9, 1), "Submitted", "Ghorba" },
                    { 3, 1, "Arabic Pop", "LBA1A2600003", new DateOnly(2026, 2, 14), "Draft", "Cedar Echoes" },
                    { 4, 2, "Mahraganat", "EGB2B2400001", new DateOnly(2024, 7, 20), "Distributed", "Wust El Balad" },
                    { 5, 2, "Shaabi", "EGB2B2500002", new DateOnly(2025, 11, 10), "Submitted", "Nile Groove" },
                    { 6, 2, "Hip-Hop", "EGB2B2600003", new DateOnly(2026, 3, 1), "Draft", "Cairo Traffic" },
                    { 7, 3, "Khaleeji", "SAC3C2400001", new DateOnly(2024, 12, 5), "Distributed", "Sahra" },
                    { 8, 3, "Khaleeji", "SAC3C2500002", new DateOnly(2025, 10, 18), "Submitted", "Riyadh Lights" },
                    { 9, 4, "Rai", "MAD4D2500001", new DateOnly(2025, 5, 22), "Distributed", "Atlas Road" },
                    { 10, 4, "Rai", "MAD4D2600002", new DateOnly(2026, 4, 30), "Draft", "Medina Blues" }
                });

            migrationBuilder.InsertData(
                table: "TrackDistributions",
                columns: new[] { "Id", "DspId", "Status", "SubmittedAt", "TrackId" },
                values: new object[,]
                {
                    { 1, 1, "Live", new DateTime(2024, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 2, 2, "Live", new DateTime(2024, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 3, 3, "Live", new DateTime(2024, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 4, 1, "Pending", new DateTime(2025, 8, 20, 10, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 5, 2, "Pending", new DateTime(2025, 8, 20, 10, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 6, 1, "Live", new DateTime(2024, 7, 5, 10, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 7, 2, "Rejected", new DateTime(2024, 7, 5, 10, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 8, 3, "Live", new DateTime(2024, 7, 5, 10, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 9, 3, "Pending", new DateTime(2025, 10, 28, 10, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 10, 1, "Live", new DateTime(2024, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), 7 },
                    { 11, 2, "Live", new DateTime(2024, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), 7 },
                    { 12, 1, "Pending", new DateTime(2025, 10, 5, 10, 0, 0, 0, DateTimeKind.Utc), 8 },
                    { 13, 2, "Pending", new DateTime(2025, 10, 5, 10, 0, 0, 0, DateTimeKind.Utc), 8 },
                    { 14, 3, "Rejected", new DateTime(2025, 10, 5, 10, 0, 0, 0, DateTimeKind.Utc), 8 },
                    { 15, 1, "Live", new DateTime(2025, 5, 10, 10, 0, 0, 0, DateTimeKind.Utc), 9 },
                    { 16, 2, "Live", new DateTime(2025, 5, 10, 10, 0, 0, 0, DateTimeKind.Utc), 9 },
                    { 17, 3, "Pending", new DateTime(2025, 6, 1, 10, 0, 0, 0, DateTimeKind.Utc), 9 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Artists_Email",
                table: "Artists",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dsps_Name",
                table: "Dsps",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrackDistributions_DspId",
                table: "TrackDistributions",
                column: "DspId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackDistributions_TrackId_DspId",
                table: "TrackDistributions",
                columns: new[] { "TrackId", "DspId" });

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_ArtistId",
                table: "Tracks",
                column: "ArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_Genre",
                table: "Tracks",
                column: "Genre");

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_Isrc",
                table: "Tracks",
                column: "Isrc",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_Status",
                table: "Tracks",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrackDistributions");

            migrationBuilder.DropTable(
                name: "Dsps");

            migrationBuilder.DropTable(
                name: "Tracks");

            migrationBuilder.DropTable(
                name: "Artists");
        }
    }
}
