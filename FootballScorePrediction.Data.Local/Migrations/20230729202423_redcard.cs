using Microsoft.EntityFrameworkCore.Migrations;

namespace FootballScorePrediction.Data.Local.Migrations
{
    public partial class redcard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RedCard",
                table: "OddsPortalMatches",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RedCard",
                table: "OddsPortalMatches");
        }
    }
}
