using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorldMusicSurvey.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInstallmentYears : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EndYear",
                table: "Installments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartYear",
                table: "Installments",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndYear",
                table: "Installments");

            migrationBuilder.DropColumn(
                name: "StartYear",
                table: "Installments");
        }
    }
}
