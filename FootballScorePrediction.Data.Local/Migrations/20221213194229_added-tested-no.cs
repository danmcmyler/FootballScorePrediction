using Microsoft.EntityFrameworkCore.Migrations;

namespace FootballScorePrediction.Data.Local.Migrations
{
    public partial class addedtestedno : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NoMatchesTested",
                table: "PFIJobSavedModels",
                newName: "TotalNoMatchesTested");

            migrationBuilder.AlterColumn<double>(
                name: "MinSaveScore",
                table: "PFIProccessingJobs",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AddColumn<int>(
                name: "NoBlindTestMatchesTested",
                table: "PFIJobSavedModels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NoTestMatchesTested",
                table: "PFIJobSavedModels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NoValidationMatchesTested",
                table: "PFIJobSavedModels",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoBlindTestMatchesTested",
                table: "PFIJobSavedModels");

            migrationBuilder.DropColumn(
                name: "NoTestMatchesTested",
                table: "PFIJobSavedModels");

            migrationBuilder.DropColumn(
                name: "NoValidationMatchesTested",
                table: "PFIJobSavedModels");

            migrationBuilder.RenameColumn(
                name: "TotalNoMatchesTested",
                table: "PFIJobSavedModels",
                newName: "NoMatchesTested");

            migrationBuilder.AlterColumn<double>(
                name: "MinSaveScore",
                table: "PFIProccessingJobs",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);
        }
    }
}
