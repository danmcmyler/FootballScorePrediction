using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos.OddsPortal
{
    public class OddsPortalEuropeanHandicapOddsDto
    {
        public int OddsPortalOneTwoOddsId { get; set; }
        public int OddsPortalMatchId { get; set; }

        public int OddsPortalBookMakerId { get; set; }
        public string BookMakerName { get; set; }

        public decimal Handicap { get; set; }


        public double? Team1WinOdds { get; set; }
        public double? DrawOdds { get; set; }
        public double? Team2WinOdds { get; set; }

        public double? Team1WinOpeningOdds { get; set; }
        public double? DrawOpeningOdds { get; set; }
        public double? Team2WinOpeningOdds { get; set; }

        public bool OddsActive { get; set; }
    }
}
