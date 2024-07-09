using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.Domain
{
    public class PFITest
    {
        [Key]
        public int PFITestId { get; set; }

        public int PFIProccessingJobId { get; set; }
        public PFIProccessingJob PFIProccessingJob { get; set; }

        public string BestFeatures { get; set; }
        public string NeutralFeatures { get; set; }
        public string NegativeFeatures { get; set; }
        public string NullIgnoredFeatures { get; set; }

        public int PeakFeaturePosition { get; set; }
        public string PeakFeature { get; set; }
        public double PeakFeatureAverage { get; set; }
        public double MinSaveScore { get; set; }
    }
}
