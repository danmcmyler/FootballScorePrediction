using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos.OddsPortal
{
    public class OddsPortalBothTeamsScoreOddsDto
    {
        public int OddsPortalOneTwoOddsId { get; set; }
        public int OddsPortalMatchId { get; set; }

        public int OddsPortalBookMakerId { get; set; }
        public string BookMakerName { get; set; }

        public double? BothTeamsScoreYesOdds { get; set; }
        public double? BothTeamsScoreNoOdds { get; set; }

        public double? BothTeamsScoreYesOpeningOdds { get; set; }
        public double? BothTeamsScoreNoOpeningOdds { get; set; }

        public bool OddsActive { get; set; }
    }
}
