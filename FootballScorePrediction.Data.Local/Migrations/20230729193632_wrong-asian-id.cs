using Microsoft.EntityFrameworkCore.Migrations;

namespace FootballScorePrediction.Data.Local.Migrations
{
    public partial class wrongasianid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OddsPortalOneTwoOddsId",
                table: "OddsPortalOverUnderOdds",
                newName: "OddsPortaloverUnderOddsId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalOneTwoOddsId",
                table: "OddsPortalEuropeanHandicapOdds",
                newName: "OddsPortalEuropeanHandicapId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalOneTwoOddsId",
                table: "OddsPortalDrawNoBetOdds",
                newName: "OddsPortalDrawNoBetsId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalOneTwoOddsId",
                table: "OddsPortalCorrectScoreOdds",
                newName: "OddsPortalCorrectScoreId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalOneTwoOddsId",
                table: "OddsPortalBothTeamsScoreOdds",
                newName: "OddsPortalBothTeamsToScoreId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalOneTwoOddsId",
                table: "OddsPortalAsianHandicapOdds",
                newName: "OddsPortalAsianHandicapId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OddsPortaloverUnderOddsId",
                table: "OddsPortalOverUnderOdds",
                newName: "OddsPortalOneTwoOddsId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalEuropeanHandicapId",
                table: "OddsPortalEuropeanHandicapOdds",
                newName: "OddsPortalOneTwoOddsId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalDrawNoBetsId",
                table: "OddsPortalDrawNoBetOdds",
                newName: "OddsPortalOneTwoOddsId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalCorrectScoreId",
                table: "OddsPortalCorrectScoreOdds",
                newName: "OddsPortalOneTwoOddsId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalBothTeamsToScoreId",
                table: "OddsPortalBothTeamsScoreOdds",
                newName: "OddsPortalOneTwoOddsId");

            migrationBuilder.RenameColumn(
                name: "OddsPortalAsianHandicapId",
                table: "OddsPortalAsianHandicapOdds",
                newName: "OddsPortalOneTwoOddsId");
        }
    }
}
