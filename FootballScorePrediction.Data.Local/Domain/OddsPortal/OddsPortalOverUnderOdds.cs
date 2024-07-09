using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos.OddsPortal
{
    public class OddsPortalOverUnderOdds
    {
        public int OddsPortaloverUnderOddsId { get; set; }
        public int OddsPortalMatchId { get; set; }
        public OddsPortalMatch OddsPortalMatch { get; set; }

        public int OddsPortalBookMakerId { get; set; }
        public OddsPortalBookMaker BookMaker { get; set; }
        public string BookMakerName { get; set; }

        public decimal GoalsOver { get; set; }


        public double? OverOdds { get; set; }
        public double? UnderOdds { get; set; }

        public double? OverOpeningOdds { get; set; }
        public double? UnderOpeningOdds { get; set; }

        public bool OddsActive { get; set; }
    }
}
