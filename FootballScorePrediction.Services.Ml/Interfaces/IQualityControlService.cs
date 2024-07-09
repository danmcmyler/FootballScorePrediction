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
    public interface IQualityControlService
    {
        Task<bool> QualityControl();
        Task<bool> ProcessSavedModels(double min, double max);
        Task<bool> ProcessSavedModelsIgnoreSeasonGoalScore(string ignoredSeason);
        Task<bool> ProcessSavedModelsIgnoreSeasonResult(string ignoredSeason);
        Task<bool> QualityControlTester();
    }
}
