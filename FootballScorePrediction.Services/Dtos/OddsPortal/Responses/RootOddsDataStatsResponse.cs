using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos.OddsPortal.Responses
{
    public class RootOddsDataStatsResponse
    {
        public int s { get; set; }
        public StatType d { get; set; }
    }

    public class StatType
    {
        public int bt { get; set; }
        public int sc { get; set; }
    }
}
