using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FootballScorePrediction.Data.Local.Migrations
{
    public partial class addedoddsportal : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BookMakers",
                columns: table => new
                {
                    OddsPortalBookMakerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookMakerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BookMakerSafeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookMakers", x => x.OddsPortalBookMakerId);
                });

            migrationBuilder.CreateTable(
                name: "OddsPortalMatches",
                columns: table => new
                {
                    OddsPortalMatchId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OddsPortalSiteMatchId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OddsPortalSiteLeagueId = table.Column<int>(type: "int", nullable: false),
                    Team1Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Team2Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MatchDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MatchDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LeagueId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SeasonId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OddsPortalMatchUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Team1Score = table.Column<int>(type: "int", nullable: true),
                    Team2Score = table.Column<int>(type: "int", nullable: true),
                    FullTimeResult = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MatchFinished = table.Column<bool>(type: "bit", nullable: false),
                    MatchStarted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OddsPortalMatches", x => x.OddsPortalMatchId);
                });

            migrationBuilder.CreateTable(
                name: "OddsPortalAsianHandicapOdds",
                columns: table => new
                {
                    OddsPortalOneTwoOddsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OddsPortalMatchId = table.Column<int>(type: "int", nullable: false),
                    OddsPortalBookMakerId = table.Column<int>(type: "int", nullable: false),
                    BookMakerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Handicap = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    Team1WinOdds = table.Column<double>(type: "float", nullable: true),
                    Team2WinOdds = table.Column<double>(type: "float", nullable: true),
                    Team1WinOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    Team2WinOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    OddsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OddsPortalAsianHandicapOdds", x => x.OddsPortalOneTwoOddsId);
                    table.ForeignKey(
                        name: "FK_OddsPortalAsianHandicapOdds_BookMakers_OddsPortalBookMakerId",
                        column: x => x.OddsPortalBookMakerId,
                        principalTable: "BookMakers",
                        principalColumn: "OddsPortalBookMakerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OddsPortalAsianHandicapOdds_OddsPortalMatches_OddsPortalMatchId",
                        column: x => x.OddsPortalMatchId,
                        principalTable: "OddsPortalMatches",
                        principalColumn: "OddsPortalMatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OddsPortalBothTeamsScoreOdds",
                columns: table => new
                {
                    OddsPortalOneTwoOddsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OddsPortalMatchId = table.Column<int>(type: "int", nullable: false),
                    OddsPortalBookMakerId = table.Column<int>(type: "int", nullable: false),
                    BookMakerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BothTeamsScoreYesOdds = table.Column<double>(type: "float", nullable: true),
                    BothTeamsScoreNoOdds = table.Column<double>(type: "float", nullable: true),
                    BothTeamsScoreYesOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    BothTeamsScoreNoOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    OddsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OddsPortalBothTeamsScoreOdds", x => x.OddsPortalOneTwoOddsId);
                    table.ForeignKey(
                        name: "FK_OddsPortalBothTeamsScoreOdds_BookMakers_OddsPortalBookMakerId",
                        column: x => x.OddsPortalBookMakerId,
                        principalTable: "BookMakers",
                        principalColumn: "OddsPortalBookMakerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OddsPortalBothTeamsScoreOdds_OddsPortalMatches_OddsPortalMatchId",
                        column: x => x.OddsPortalMatchId,
                        principalTable: "OddsPortalMatches",
                        principalColumn: "OddsPortalMatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OddsPortalCorrectScoreOdds",
                columns: table => new
                {
                    OddsPortalOneTwoOddsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OddsPortalMatchId = table.Column<int>(type: "int", nullable: false),
                    OddsPortalBookMakerId = table.Column<int>(type: "int", nullable: false),
                    BookMakerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Score = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Odds = table.Column<double>(type: "float", nullable: true),
                    OpeningOdds = table.Column<double>(type: "float", nullable: true),
                    OddsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OddsPortalCorrectScoreOdds", x => x.OddsPortalOneTwoOddsId);
                    table.ForeignKey(
                        name: "FK_OddsPortalCorrectScoreOdds_BookMakers_OddsPortalBookMakerId",
                        column: x => x.OddsPortalBookMakerId,
                        principalTable: "BookMakers",
                        principalColumn: "OddsPortalBookMakerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OddsPortalCorrectScoreOdds_OddsPortalMatches_OddsPortalMatchId",
                        column: x => x.OddsPortalMatchId,
                        principalTable: "OddsPortalMatches",
                        principalColumn: "OddsPortalMatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OddsPortalDrawNoBetOdds",
                columns: table => new
                {
                    OddsPortalOneTwoOddsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OddsPortalMatchId = table.Column<int>(type: "int", nullable: false),
                    OddsPortalBookMakerId = table.Column<int>(type: "int", nullable: false),
                    BookMakerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Team1WinOdds = table.Column<double>(type: "float", nullable: true),
                    Team2WinOdds = table.Column<double>(type: "float", nullable: true),
                    Team1WinOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    Team2WinOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    OddsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OddsPortalDrawNoBetOdds", x => x.OddsPortalOneTwoOddsId);
                    table.ForeignKey(
                        name: "FK_OddsPortalDrawNoBetOdds_BookMakers_OddsPortalBookMakerId",
                        column: x => x.OddsPortalBookMakerId,
                        principalTable: "BookMakers",
                        principalColumn: "OddsPortalBookMakerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OddsPortalDrawNoBetOdds_OddsPortalMatches_OddsPortalMatchId",
                        column: x => x.OddsPortalMatchId,
                        principalTable: "OddsPortalMatches",
                        principalColumn: "OddsPortalMatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OddsPortalEuropeanHandicapOdds",
                columns: table => new
                {
                    OddsPortalOneTwoOddsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OddsPortalMatchId = table.Column<int>(type: "int", nullable: false),
                    OddsPortalBookMakerId = table.Column<int>(type: "int", nullable: false),
                    BookMakerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Handicap = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    Team1WinOdds = table.Column<double>(type: "float", nullable: true),
                    DrawOdds = table.Column<double>(type: "float", nullable: true),
                    Team2WinOdds = table.Column<double>(type: "float", nullable: true),
                    Team1WinOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    DrawOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    Team2WinOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    OddsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OddsPortalEuropeanHandicapOdds", x => x.OddsPortalOneTwoOddsId);
                    table.ForeignKey(
                        name: "FK_OddsPortalEuropeanHandicapOdds_BookMakers_OddsPortalBookMakerId",
                        column: x => x.OddsPortalBookMakerId,
                        principalTable: "BookMakers",
                        principalColumn: "OddsPortalBookMakerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OddsPortalEuropeanHandicapOdds_OddsPortalMatches_OddsPortalMatchId",
                        column: x => x.OddsPortalMatchId,
                        principalTable: "OddsPortalMatches",
                        principalColumn: "OddsPortalMatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OddsPortalOneTwoOdds",
                columns: table => new
                {
                    OddsPortalOneTwoOddsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OddsPortalMatchId = table.Column<int>(type: "int", nullable: false),
                    OddsPortalBookMakerId = table.Column<int>(type: "int", nullable: false),
                    BookMakerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Team1WinOdds = table.Column<double>(type: "float", nullable: true),
                    DrawOdds = table.Column<double>(type: "float", nullable: true),
                    Team2WinOdds = table.Column<double>(type: "float", nullable: true),
                    Team1WinOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    DrawOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    Team2WinOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    OddsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OddsPortalOneTwoOdds", x => x.OddsPortalOneTwoOddsId);
                    table.ForeignKey(
                        name: "FK_OddsPortalOneTwoOdds_BookMakers_OddsPortalBookMakerId",
                        column: x => x.OddsPortalBookMakerId,
                        principalTable: "BookMakers",
                        principalColumn: "OddsPortalBookMakerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OddsPortalOneTwoOdds_OddsPortalMatches_OddsPortalMatchId",
                        column: x => x.OddsPortalMatchId,
                        principalTable: "OddsPortalMatches",
                        principalColumn: "OddsPortalMatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OddsPortalOverUnderOdds",
                columns: table => new
                {
                    OddsPortalOneTwoOddsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OddsPortalMatchId = table.Column<int>(type: "int", nullable: false),
                    OddsPortalBookMakerId = table.Column<int>(type: "int", nullable: false),
                    BookMakerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GoalsOver = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    UnderOdds = table.Column<double>(type: "float", nullable: true),
                    OverOdds = table.Column<double>(type: "float", nullable: true),
                    OverOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    UnderOpeningOdds = table.Column<double>(type: "float", nullable: true),
                    OddsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OddsPortalOverUnderOdds", x => x.OddsPortalOneTwoOddsId);
                    table.ForeignKey(
                        name: "FK_OddsPortalOverUnderOdds_BookMakers_OddsPortalBookMakerId",
                        column: x => x.OddsPortalBookMakerId,
                        principalTable: "BookMakers",
                        principalColumn: "OddsPortalBookMakerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OddsPortalOverUnderOdds_OddsPortalMatches_OddsPortalMatchId",
                        column: x => x.OddsPortalMatchId,
                        principalTable: "OddsPortalMatches",
                        principalColumn: "OddsPortalMatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "BookMakers",
                columns: new[] { "OddsPortalBookMakerId", "BookMakerName", "BookMakerSafeName" },
                values: new object[,]
                {
                    { 1, "Interwetten", "Interwetten" },
                    { 164, "iFortuna.sk", "IFortunaSK" },
                    { 165, "STS.pl", "STSPL" },
                    { 322, "Eurobet.it", "EurobetIT" },
                    { 372, "WilliamHill.it", "WilliamHillIT" },
                    { 381, "Marathonbet", "Marathonbet" },
                    { 383, "ComeOn", "ComeOn" },
                    { 390, "Matchbook", "Matchbook" },
                    { 392, "bwin.es", "BwinES" },
                    { 406, "Sportium.es", "SportiumES" },
                    { 411, "Tipsport.sk", "TipsportSK" },
                    { 163, "eFortuna.pl", "EFortunaPL" },
                    { 417, "1xBet", "OnexBet" },
                    { 429, "Betfair", "Betfair" },
                    { 451, "Vulkan Bet", "VulkanBet" },
                    { 467, "Planetwin365", "Planetwin365" },
                    { 470, "Marsbet", "Marsbet" },
                    { 550, "GGBET", "GGBET" },
                    { 575, "BetInAsia", "BetInAsia" },
                    { 581, "10x10bet", "TenxTenbet" },
                    { 583, "Curebet", "Curebet" },
                    { 584, "Lasbet", "Lasbet" },
                    { 617, "VOBET", "VOBET" },
                    { 419, "bet365.it", "Bet365IT" },
                    { 157, "Unibet.it", "UnibetIT" },
                    { 147, "Dafabet", "Dafabet" },
                    { 141, "Betclic.fr", "BetclicFR" },
                    { 2, "bwin", "Bwin" },
                    { 3, "bet-at-home", "BetAtHome" },
                    { 5, "Unibet", "Unibet" },
                    { 14, "10Bet", "TenBet" },
                    { 15, "William Hill", "WilliamHill" },
                    { 16, "bet365", "Bet365" },
                    { 18, "Pinnacle", "Pinnacle" },
                    { 21, "Betfred", "Betfred" },
                    { 24, "Betsafe", "Betsafe" },
                    { 26, "Betway", "Betway" },
                    { 27, "888sport", "EightEightEightsport" },
                    { 28, "Ladbrokes", "Ladbrokes" },
                    { 33, "NordicBet", "NordicBet" },
                    { 43, "Betsson", "Betsson" },
                    { 44, "Betfair Exchange", "BetfairExchange" }
                });

            migrationBuilder.InsertData(
                table: "BookMakers",
                columns: new[] { "OddsPortalBookMakerId", "BookMakerName", "BookMakerSafeName" },
                values: new object[,]
                {
                    { 45, "Chance.cz", "ChanceCZ" },
                    { 46, "iFortuna.cz", "IFortunaCZ" },
                    { 49, "Tipsport.cz", "TipsportCZ" },
                    { 53, "bwin.it", "BwinIT" },
                    { 71, "Coral", "Coral" },
                    { 76, "BetVictor", "BetVictor" },
                    { 129, "bwin.fr", "BwinFR" },
                    { 139, "France Pari", "FrancePari" },
                    { 638, "Alphabet", "Alphabet" },
                    { 641, "Suprabets", "Suprabets" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalAsianHandicapOdds_OddsPortalBookMakerId",
                table: "OddsPortalAsianHandicapOdds",
                column: "OddsPortalBookMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalAsianHandicapOdds_OddsPortalMatchId",
                table: "OddsPortalAsianHandicapOdds",
                column: "OddsPortalMatchId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalBothTeamsScoreOdds_OddsPortalBookMakerId",
                table: "OddsPortalBothTeamsScoreOdds",
                column: "OddsPortalBookMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalBothTeamsScoreOdds_OddsPortalMatchId",
                table: "OddsPortalBothTeamsScoreOdds",
                column: "OddsPortalMatchId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalCorrectScoreOdds_OddsPortalBookMakerId",
                table: "OddsPortalCorrectScoreOdds",
                column: "OddsPortalBookMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalCorrectScoreOdds_OddsPortalMatchId",
                table: "OddsPortalCorrectScoreOdds",
                column: "OddsPortalMatchId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalDrawNoBetOdds_OddsPortalBookMakerId",
                table: "OddsPortalDrawNoBetOdds",
                column: "OddsPortalBookMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalDrawNoBetOdds_OddsPortalMatchId",
                table: "OddsPortalDrawNoBetOdds",
                column: "OddsPortalMatchId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalEuropeanHandicapOdds_OddsPortalBookMakerId",
                table: "OddsPortalEuropeanHandicapOdds",
                column: "OddsPortalBookMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalEuropeanHandicapOdds_OddsPortalMatchId",
                table: "OddsPortalEuropeanHandicapOdds",
                column: "OddsPortalMatchId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalOneTwoOdds_OddsPortalBookMakerId",
                table: "OddsPortalOneTwoOdds",
                column: "OddsPortalBookMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalOneTwoOdds_OddsPortalMatchId",
                table: "OddsPortalOneTwoOdds",
                column: "OddsPortalMatchId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalOverUnderOdds_OddsPortalBookMakerId",
                table: "OddsPortalOverUnderOdds",
                column: "OddsPortalBookMakerId");

            migrationBuilder.CreateIndex(
                name: "IX_OddsPortalOverUnderOdds_OddsPortalMatchId",
                table: "OddsPortalOverUnderOdds",
                column: "OddsPortalMatchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OddsPortalAsianHandicapOdds");

            migrationBuilder.DropTable(
                name: "OddsPortalBothTeamsScoreOdds");

            migrationBuilder.DropTable(
                name: "OddsPortalCorrectScoreOdds");

            migrationBuilder.DropTable(
                name: "OddsPortalDrawNoBetOdds");

            migrationBuilder.DropTable(
                name: "OddsPortalEuropeanHandicapOdds");

            migrationBuilder.DropTable(
                name: "OddsPortalOneTwoOdds");

            migrationBuilder.DropTable(
                name: "OddsPortalOverUnderOdds");

            migrationBuilder.DropTable(
                name: "BookMakers");

            migrationBuilder.DropTable(
                name: "OddsPortalMatches");
        }
    }
}
