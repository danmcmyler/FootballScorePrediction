using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FootballScorePrediction.Data.Local.Domain
{
    public class PFIJobSavedModel
    {
        [Key]
        public int PFIJobSavedModelId { get; set; }

        public int PFIProccessingJobId { get; set; }
        public PFIProccessingJob PFIProccessingJob { get; set; }

        public string LabelName { get; set; }
        public string StoredProcedureName { get; set; }

        public int MainSeed { get; set; }
        public int Seed { get; set; }
        public int ProccessingTime { get; set; }

        public double OverallAccuracy { get; set; }
        public double OverallMedianAccuracy { get; set; }
        
        public double TrainAccuracy { get; set; }
        public double ValidationAccuracy { get; set; }
        public double TestAccuracy { get; set; }

        public string ModelName { get; set; }
        public string ModelPath { get; set; }

        public double FullyTestedTestAccuracy { get; set; }
        public double FullyTestedBlindTestAccuracy { get; set; }
        public double FullyTestedValidationAccuracy { get; set; }
        public double FullyTestedOverallAccuracy { get; set; }
        public double? FullyTestedIgnoredAccuracy { get; set; }

        public int NoCorrectPredictions { get; set; }

        public bool TestingInProgress { get; set; }
        public bool FullyTested { get; set; }

        public byte[]? Model { get; set; }

        public string Type { get; set; }

        public bool FineTuneTested { get; set; }
        public string? FineTuneFeature { get; set; }

        public string Outcome { get; set; }

        public string? Notes { get; set; }
        public bool TestingFailed { get; set; }

        public int TotalNoMatchesTested { get; set; }
        public int NoTestMatchesTested { get; set; }
        public int NoBlindTestMatchesTested { get; set; }
        public int NoValidationMatchesTested { get; set; }

        public DateTime DateTested { get; set; }
    }
}
