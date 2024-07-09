using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Services.Ml.Dtos;
using Hangfire.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Interfaces
{
    public interface IModelTrainingService
    {
        PFIProccessingJob RunPFISeedTest(int pfiProccessingjobId, PerformContext context);
        PFIProccessingJob RunPFIFineTuneTest(int pFIProccessingJobId, PerformContext context);
    }
}
