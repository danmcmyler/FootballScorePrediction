using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos.OddsPortal
{
    public class OddsPortalCorrectScoreOddsDto
    {
        public int OddsPortalOneTwoOddsId { get; set; }
        public int OddsPortalMatchId { get; set; }

        public int OddsPortalBookMakerId { get; set; }
        public string BookMakerName { get; set; }

        public string Score { get; set; }


        public double? Odds { get; set; }

        public double? OpeningOdds { get; set; }


        public bool OddsActive { get; set; }
    }
}
