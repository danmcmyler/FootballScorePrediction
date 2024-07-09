using Microsoft.EntityFrameworkCore.Migrations;

namespace FootballScorePrediction.Data.Local.Migrations
{
    public partial class goalscore : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GoalScore",
                table: "OddsPortalMatches",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoalScore",
                table: "OddsPortalMatches");
        }
    }
}
