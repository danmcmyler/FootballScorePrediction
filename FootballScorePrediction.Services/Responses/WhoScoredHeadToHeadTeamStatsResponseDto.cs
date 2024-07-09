using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace FootballScorePrediction.Services.Responses
{
  

// Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public class AwayF9StageStat
    {
        [JsonPropertyName("RegionId")]
        public int RegionId { get; set; }

        [JsonPropertyName("RegionCode")]
        public string RegionCode { get; set; }

        [JsonPropertyName("TournamentId")]
        public int TournamentId { get; set; }

        [JsonPropertyName("TournamentName")]
        public string TournamentName { get; set; }

        [JsonPropertyName("StageId")]
        public int StageId { get; set; }

        [JsonPropertyName("Field")]
        public Field Field { get; set; }

        [JsonPropertyName("TeamId")]
        public int TeamId { get; set; }

        [JsonPropertyName("TeamName")]
        public string TeamName { get; set; }

        [JsonPropertyName("GamesPlayed")]
        public int GamesPlayed { get; set; }

        [JsonPropertyName("Goals")]
        public int Goals { get; set; }

        [JsonPropertyName("Yellow")]
        public int Yellow { get; set; }

        [JsonPropertyName("Red")]
        public int Red { get; set; }

        [JsonPropertyName("TotalPasses")]
        public int TotalPasses { get; set; }

        [JsonPropertyName("Possession")]
        public double Possession { get; set; }

        [JsonPropertyName("AccuratePasses")]
        public int AccuratePasses { get; set; }

        [JsonPropertyName("AerialWon")]
        public int AerialWon { get; set; }

        [JsonPropertyName("AerialLost")]
        public int AerialLost { get; set; }

        [JsonPropertyName("Rating")]
        public double Rating { get; set; }

        [JsonPropertyName("DefensiveRating")]
        public int DefensiveRating { get; set; }

        [JsonPropertyName("OffensiveRating")]
        public int OffensiveRating { get; set; }

        [JsonPropertyName("ShotsConcededIBox")]
        public int ShotsConcededIBox { get; set; }

        [JsonPropertyName("ShotsConcededOBox")]
        public int ShotsConcededOBox { get; set; }

        [JsonPropertyName("TotalTackle")]
        public int TotalTackle { get; set; }

        [JsonPropertyName("Interceptions")]
        public int Interceptions { get; set; }

        [JsonPropertyName("Fouls")]
        public int Fouls { get; set; }

        [JsonPropertyName("WasFouled")]
        public int WasFouled { get; set; }

        [JsonPropertyName("TotalShots")]
        public int TotalShots { get; set; }

        [JsonPropertyName("ShotsBlocked")]
        public int ShotsBlocked { get; set; }

        [JsonPropertyName("ShotsOnTarget")]
        public int ShotsOnTarget { get; set; }

        [JsonPropertyName("Dribbles")]
        public int Dribbles { get; set; }

        [JsonPropertyName("Offsides")]
        public int Offsides { get; set; }

        [JsonPropertyName("Corners")]
        public int Corners { get; set; }

        [JsonPropertyName("Throws")]
        public int Throws { get; set; }

        [JsonPropertyName("Dispossesed")]
        public int Dispossesed { get; set; }

        [JsonPropertyName("TotalClearance")]
        public int TotalClearance { get; set; }

        [JsonPropertyName("Turnover")]
        public int Turnover { get; set; }

        [JsonPropertyName("Ranking")]
        public int Ranking { get; set; }
    }

    public class Field
    {
        [JsonPropertyName("Value")]
        public int Value { get; set; }

        [JsonPropertyName("DisplayName")]
        public string DisplayName { get; set; }
    }



    public class HomeF9StageStat
    {
        [JsonPropertyName("RegionId")]
        public int RegionId { get; set; }

        [JsonPropertyName("RegionCode")]
        public string RegionCode { get; set; }

        [JsonPropertyName("TournamentId")]
        public int TournamentId { get; set; }

        [JsonPropertyName("TournamentName")]
        public string TournamentName { get; set; }

        [JsonPropertyName("StageId")]
        public int StageId { get; set; }

        [JsonPropertyName("Field")]
        public Field Field { get; set; }

        [JsonPropertyName("TeamId")]
        public int TeamId { get; set; }

        [JsonPropertyName("TeamName")]
        public string TeamName { get; set; }

        [JsonPropertyName("GamesPlayed")]
        public int GamesPlayed { get; set; }

        [JsonPropertyName("Goals")]
        public int Goals { get; set; }

        [JsonPropertyName("Yellow")]
        public int Yellow { get; set; }

        [JsonPropertyName("Red")]
        public int Red { get; set; }

        [JsonPropertyName("TotalPasses")]
        public int TotalPasses { get; set; }

        [JsonPropertyName("Possession")]
        public double Possession { get; set; }

        [JsonPropertyName("AccuratePasses")]
        public int AccuratePasses { get; set; }

        [JsonPropertyName("AerialWon")]
        public int AerialWon { get; set; }

        [JsonPropertyName("AerialLost")]
        public int AerialLost { get; set; }

        [JsonPropertyName("Rating")]
        public double Rating { get; set; }

        [JsonPropertyName("DefensiveRating")]
        public int DefensiveRating { get; set; }

        [JsonPropertyName("OffensiveRating")]
        public int OffensiveRating { get; set; }

        [JsonPropertyName("ShotsConcededIBox")]
        public int ShotsConcededIBox { get; set; }

        [JsonPropertyName("ShotsConcededOBox")]
        public int ShotsConcededOBox { get; set; }

        [JsonPropertyName("TotalTackle")]
        public int TotalTackle { get; set; }

        [JsonPropertyName("Interceptions")]
        public int Interceptions { get; set; }

        [JsonPropertyName("Fouls")]
        public int Fouls { get; set; }

        [JsonPropertyName("WasFouled")]
        public int WasFouled { get; set; }

        [JsonPropertyName("TotalShots")]
        public int TotalShots { get; set; }

        [JsonPropertyName("ShotsBlocked")]
        public int ShotsBlocked { get; set; }

        [JsonPropertyName("ShotsOnTarget")]
        public int ShotsOnTarget { get; set; }

        [JsonPropertyName("Dribbles")]
        public int Dribbles { get; set; }

        [JsonPropertyName("Offsides")]
        public int Offsides { get; set; }

        [JsonPropertyName("Corners")]
        public int Corners { get; set; }

        [JsonPropertyName("Throws")]
        public int Throws { get; set; }

        [JsonPropertyName("Dispossesed")]
        public int Dispossesed { get; set; }

        [JsonPropertyName("TotalClearance")]
        public int TotalClearance { get; set; }

        [JsonPropertyName("Turnover")]
        public int Turnover { get; set; }

        [JsonPropertyName("Ranking")]
        public int Ranking { get; set; }
    }

    public class WhoScoredHeadToHeadTeamStatsResponseDto
    {
        [JsonPropertyName("homeTeamId")]
        public int HomeTeamId { get; set; }

        [JsonPropertyName("awayTeamId")]
        public int AwayTeamId { get; set; }

        [JsonPropertyName("homeTeamName")]
        public string HomeTeamName { get; set; }

        [JsonPropertyName("awayTeamName")]
        public string AwayTeamName { get; set; }

        [JsonPropertyName("stageId")]
        public int StageId { get; set; }

        [JsonPropertyName("homeF9StageStats")]
        public List<HomeF9StageStat> HomeF9StageStats { get; set; }

        [JsonPropertyName("awayF9StageStats")]
        public List<AwayF9StageStat> AwayF9StageStats { get; set; }

        [JsonPropertyName("homeGoalTypeStat")]
        public List<List<List<object>>> HomeGoalTypeStat { get; set; }

        [JsonPropertyName("awayGoalTypeStat")]
        public List<List<List<object>>> AwayGoalTypeStat { get; set; }

        [JsonPropertyName("homeTouchChannelsStat")]
        public List<int> HomeTouchChannelsStat { get; set; }

        [JsonPropertyName("awayTouchChannelsStat")]
        public List<int> AwayTouchChannelsStat { get; set; }

        [JsonPropertyName("homePlayed")]
        public List<int> HomePlayed { get; set; }

        [JsonPropertyName("awayPlayed")]
        public List<int> AwayPlayed { get; set; }
    }


    public class GoalMissEvent
    {
        public int EventType { get; set; }
        public int ActionType { get; set; }
        public int BodyPart { get; set; }
        public List<int> AwayPlayed { get; set; }
    }




}
