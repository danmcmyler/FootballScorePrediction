using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Dtos
{
    public class PFITestDto
    {
        public int PFITestId { get; set; }

        public string BestFeatures { get; set; }
        public string NeutralFeatures { get; set; }
        public string NegativeFeatures { get; set; }
        public string NullIgnoredFeatures { get; set; }

        public string LeagueId { get; set; }

        public int PeakFeaturePosition { get; set; }
        public string PeakFeature { get; set; }
        public double PeakFeatureAverage { get; set; }
        public double MinSaveScore { get; set; }
    }
}
