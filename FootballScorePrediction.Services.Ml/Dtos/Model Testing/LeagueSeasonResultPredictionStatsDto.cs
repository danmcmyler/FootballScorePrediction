using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Dtos
{
    public class LeagueSeasonResultPredictionStatsDto
    {
        public int NoMatchesTested { get; set; }
        public int NoCorrectResult { get; set; }

        public double GuessedHomePercent { get; set; }
        public double GuessedDrawPercent { get; set; }
        public double GuessedAwayPercent { get; set; }

        public double ResultCorrectPercent { get; set; }
    }
}
