using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos.OddsPortal
{
    public class OddsPortalCorrectScoreOdds
    {
        public int OddsPortalCorrectScoreId { get; set; }
        public int OddsPortalMatchId { get; set; }
        public OddsPortalMatch OddsPortalMatch { get; set; }

        public int OddsPortalBookMakerId { get; set; }
        public OddsPortalBookMaker BookMaker { get; set; }
        public string BookMakerName { get; set; }

        public string Score { get; set; }


        public double? Odds { get; set; }

        public double? OpeningOdds { get; set; }


        public bool OddsActive { get; set; }
    }
}
