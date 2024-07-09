// Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

public class WhoScoredMatchResponseDto {

    [JsonPropertyName("matchDate")]
    public DateTime MatchDate { get; set; }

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

    [JsonPropertyName("previousMeetings")]
    public List<List<object>> PreviousMeetings { get; set; }

    [JsonPropertyName("showLeagueTableStandings")]
    public bool ShowLeagueTableStandings { get; set; }

    [JsonPropertyName("standings")]
    public List<List<object>> Standings { get; set; }

    [JsonPropertyName("rankColorings")]
    public List<List<object>> RankColorings { get; set; }

    [JsonPropertyName("forms6")]
    public List<List<object>> Forms6 { get; set; }

    [JsonPropertyName("forms3")]
    public List<List<object>> Forms3 { get; set; }

    [JsonPropertyName("streaksCurrent")]
    public List<List<object>> StreaksCurrent { get; set; }

    [JsonPropertyName("streaksSeasonal")]
    public List<List<object>> StreaksSeasonal { get; set; }

    [JsonPropertyName("homeMatches")]
    public List<List<List<object>>> HomeMatches { get; set; }

    [JsonPropertyName("awayMatches")]
    public List<List<List<object>>> AwayMatches { get; set; }

}