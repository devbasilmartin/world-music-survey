using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorldMusicSurvey.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTrackTitleIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Tracks_Title",
                table: "Tracks",
                column: "Title");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tracks_Title",
                table: "Tracks");
        }
    }
}
