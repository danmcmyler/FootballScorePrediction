using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.Domain
{
    public class PFIProccessingJob
    {
        [Key]
        public int PFIProccessingJobId { get; set; }
        public string StoredProcedureName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string TestDirectoryPath { get; set; }
        public string LabelName { get; set; }
        public string LeagueId { get; set; }
        public string TestSeasonId { get; set; }
        public string BlindTestSeasonId { get; set; }
        public string IgnoreSeasonId { get; set; }

        public int NoMainSeedsToTest { get; set; }
        public int NoSeedsToTest { get; set; }

        public PFITest PFITest { get; set; }

        public List<PFIJobSavedModel> PFIJobSavedModels { get; set; }

        public int PfiTrainerId { get; set; }

        public Trainer Trainer { get; set; }
        public int TrainerId { get; set; }

        public int PFIIterations { get; set; }
        public int DefaultTrainTime { get; set; }

        public double MinSaveScorePercentIncrease  { get; set; }
        public double? MinSaveScore { get; set; }

        public DateTime JobStartedAt { get; set; }

        public DateTime JobCompletedAt { get; set; }

        public DateTime PFITestStartedAt { get; set; }
        public bool PFITestCompleted { get; set; }

        public DateTime PFITopFeatureStartedAt { get; set; }
        public bool PFITopFeatureCompleted {get; set;}
        public int NoTimesTestTopFeature { get; set; }
        public int TopFeatureSecondsToTest { get; set; }

        public DateTime MainSeedTestStartedAt { get; set; }
        public bool MainSeedTestCompleted { get; set; }
        public int MainSeedUpTo { get; set; }
        public string HangfireJobId { get; set; }

        public int FineTuneMaxParalellThreads { get; set; }
        public int MainSeedTestMaxParalellThreads { get; set; }

        public DateTime FineTuneTestStartedAt { get; set; }
        public bool FineTuneTestCompleted { get; set; }

        public int FineTuneTestPercentEitherSide { get; set; }
        public bool JobCompletedSuccessfully { get; set; }

        public string Notes { get; set; }

        public string? OutCome { get; set; }
    }
}
