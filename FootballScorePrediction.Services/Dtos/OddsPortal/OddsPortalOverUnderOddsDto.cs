using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos.OddsPortal
{
    public class OddsPortalOverUnderOddsDto
    {
        public int OddsPortalOneTwoOddsId { get; set; }
        public int OddsPortalMatchId { get; set; }

        public int OddsPortalBookMakerId { get; set; }
        public string BookMakerName { get; set; }

        public decimal GoalsOver { get; set; }

        public double? OverOdds { get; set; }
        public double? UnderOdds { get; set; }

        public double? OverOpeningOdds { get; set; }
        public double? UnderOpeningOdds { get; set; }

        public bool OddsActive { get; set; }
    }
}
