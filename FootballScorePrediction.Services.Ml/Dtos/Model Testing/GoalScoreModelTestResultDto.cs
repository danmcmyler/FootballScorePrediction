using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Dtos
{
    public class GoalScoreModelTestResultDto
    {
       public int GoalScoreModelTestResultId { get; set; }

        public string Outcome { get; set; }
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

    }
}
