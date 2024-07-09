using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Ml.Dtos
{
    public class PFITopFeatureTestingResultDto
    {
        public int Position { get; set; }
        public string FeatureName { get; set; }

        public double OverallAverageAverage { get; set; }
        public double OverallMedian { get; set; }
        public double OverallMode { get; set; }

        public double ValidationAverageAverage { get; set; }
        public double ValidationMedian { get; set; }
        public double ValidationMode { get; set; }

        public double TrainAverageAverage { get; set; }
        public double TrainMedian { get; set; }
        public double TrainMode { get; set; }

        public double TestAverageAverage { get; set; }
        public double TestMedian { get; set; }
        public double TestMode { get; set; }
    }
}
