using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Ml.Dtos
{
    public class PFIProccessingJobDto
    {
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

        public PFITestDto PFITest { get; set; }
        public List<PFIJobSavedModelDto> PFIJobSavedModels { get; set; }

        public TrainerDto Trainer { get; set; }
        public string TrainerName { get; set; }

        public int PFIIterations { get; set; }
        public int DefaultTrainTime { get; set; }

        public DateTime JobStartedAt { get; set; }
        public DateTime JobLastUpdatedAt { get; set; }
        public DateTime JobCompletedAt { get; set; }

        public bool PFITestProccessing { get; set; }
        public bool PFITestCompleted { get; set; }

        public bool PFITopFeatureProccessing { get; set; }
        public bool PFITopFeatureCompleted { get; set; }

        public bool MainSeedTestProccessing { get; set; }
        public bool MainSeedTestCompleted { get; set; }
        public int TrainedUpToMainSeedNo { get; set; }

        public bool FineTuneTestProccessing { get; set; }
        public bool FineTuneTestCompleted { get; set; }

        public bool JobCompletedSuccessfully { get; set; }

        public int Attempts { get; set; }

        public string Notes { get; set; }

        public string OutCome { get; set; }
    }
}
