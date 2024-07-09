using Microsoft.EntityFrameworkCore.Migrations;

namespace FootballScorePrediction.Data.Local.Migrations
{
    public partial class redcard2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RedCard",
                table: "OddsPortalMatches");

            migrationBuilder.AddColumn<int>(
                name: "RedCards",
                table: "OddsPortalMatches",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RedCards",
                table: "OddsPortalMatches");

            migrationBuilder.AddColumn<bool>(
                name: "RedCard",
                table: "OddsPortalMatches",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
