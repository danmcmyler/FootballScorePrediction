using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos.OddsPortal
{
    public class OddsPortalMatch
    {
        public int OddsPortalMatchId { get; set; }

        public string OddsPortalSiteMatchId { get; set; }
        public int OddsPortalSiteLeagueId { get; set; }

        public int RedCards { get; set; }

        public string Team1Name { get; set; }
        public string Team2Name { get; set; }
        public DateTime MatchDate { get; set; }
        public DateTime MatchDateTime { get; set; }
        public string LeagueId { get; set; }
        public string SeasonId { get; set; }
        public string OddsPortalMatchUrl { get; set; }
        public int? Team1Score { get; set; }
        public int? Team2Score { get; set; }
        public string? GoalScore { get; set; }
        public string FullTimeResult { get; set; }
        public bool MatchFinished { get; set; }
        public bool MatchStarted { get; set; }
        public bool MatchPostponed { get; set; }
        public bool? Team1CleanSheet { get; set; }
        public bool? Team2CleanSheet { get; set; }

        public List<OddsPortalAsianHandicapOdds> OddsPortalAsianHandicapOdds { get; set; }
        public List<OddsPortalBothTeamsScoreOdds> OddsPortalBothTeamsScoreOdds { get; set; }
        public List<OddsPortalCorrectScoreOdds> OddsPortalCorrectScoreOdds { get; set; }
        public List<OddsPortalDrawNoBetOdds> OddsPortalDrawNoBetOdds { get; set; }
        public List<OddsPortalEuropeanHandicapOdds> OddsPortalEuropeanHandicapOdds { get; set; }
        public List<OddsPortalOneTwoOdds> OddsPortalOneTwoOdds { get; set; }
        public List<OddsPortalOverUnderOdds> OddsPortalOverUnderOdds { get; set; }
    }
}
