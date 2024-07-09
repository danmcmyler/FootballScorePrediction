using FootballScorePrediction.Services.Ml.Dtos;
using Hangfire.Server;
using Microsoft.ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Interfaces
{
    public interface IModelTestingService
    {
    


       /// Task<bool> FullyTestUntestedSavedModels(PerformContext context);

        // Task<bool> FullyTestUntestedSavedResultModels(PerformContext context);
        Task<bool> FullyTestUntestedSavedGoalScoreModels(PerformContext context);
        //Task<LeagueSeasonResultPredictionStatsDto> TestLeagueSeasonResultModel(string leagueId, string seasonId, string modelPath);

        Task<bool> FullyTestUntestedSavedGoalScoreModelsFromStoredProcedure(PerformContext context);

        LeagueSeasonGoalScorePredictionStatsDto TestLeagueSeasonGoalScoreZipModelDynamicFeatures(string modelPath, MLContext mlContext, List<dynamic> seasonMatchStats);
        LeagueSeasonResultPredictionStatsDto TestLeagueSeasonResultZipModelDynamicFeatures(string modelPath, MLContext mlContext, List<dynamic> seasonMatchStats);

    }
}
