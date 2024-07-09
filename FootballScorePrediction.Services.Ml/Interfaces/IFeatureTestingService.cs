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
    public interface IFeatureTestingService
    {
        PFITest PFITest(int fFIProccessingJobId, PerformContext context);
        Task<string> GetBestTestSeason(int fFIProccessingJobId);
        Task<PFIProccessingJob> GetPFITopFeature(int fFIProccessingJobId, PerformContext context);
        double CalcMinSaveScore(double score, double MinSaveScorePercentIncrease);
        Task<int> GetOptimumTrainingTime(int fFIProccessingJobId);
    }
}
