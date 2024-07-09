using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Dtos
{
    public class ResultModelTestResultDto
    {
        public int ResultModelTestResultId { get; set; }
        public string BlindTestSeasonId { get; set; }
        public string TestSeasonId { get; set; }
        public string ModelName { get; set; }
        public string ModelPath { get; set; }
        public string Features { get; set; }
        public string TargetLeagueId { get; set; }

        public double OveralAccuracy { get; set; }
        public double BlindTestAccuracy { get; set; }
        public double TestAccuracy { get; set; }
        public double ValidationAccuracy { get; set; }

        public int NoMatchesTested { get; set; }
        public int NoCorrectPredictions { get; set; }

        public int NoTimesGuessedHome { get; set; }
        public int NoTimesGuessedDraw { get; set; }
        public int NoTimesGuessedAway { get; set; }

        public double PercentGuessedHome { get; set; }
        public double PercentGuessedDraw { get; set; }
        public double PercentGuessedAway { get; set; }
    }
}
