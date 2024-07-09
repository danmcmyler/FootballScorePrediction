using FootballScorePrediction.Data.Local.Domain.ModelTesting;
using FootballScorePrediction.Data.Local.IRepos;
using FootballScorePrediction.Services.Ml.Dtos;
using FootballScorePrediction.Services.Ml.Dtos.Prediction;
using FootballScorePrediction.Services.Ml.Helpers;
using FootballScorePrediction.Services.Ml.Interfaces;
using Hangfire;
using Hangfire.Server;
using Microsoft.CodeAnalysis;
using Microsoft.Data.Analysis;
using Microsoft.ML;
using Microsoft.ML.AutoML;
using Microsoft.ML.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Providers
{
    public class ModelTestingService : IModelTestingService
    {
        private readonly IModelTestingRepository _modelTestingRepository;
        private readonly IPFIJobSavedResultModelRepository _savedResultModelRepository;
        private readonly IPredictionService _predictionService;
        private IFeatureRepository _featureRepository;
        private readonly IMlHelpers _mlHelpers;

        public ModelTestingService(IModelTestingRepository modelTestingRepository, IPredictionService predictionService, IPFIJobSavedResultModelRepository savedResultModelRepository, IFeatureRepository featureRepository, IMlHelpers mlHelpers)
        {
            _modelTestingRepository = modelTestingRepository;
            _savedResultModelRepository = savedResultModelRepository;
            _predictionService = predictionService;
            _featureRepository = featureRepository;
            _mlHelpers = mlHelpers;
        }


 



        [Queue("alienware-dev")]
        [DisableConcurrentExecution(timeoutInSeconds: 5)]
        [AutomaticRetry(Attempts = 0, LogEvents = false, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
        public async Task<bool> FullyTestUntestedSavedGoalScoreModels(PerformContext context)
        {
            var untestedModels = _savedResultModelRepository.GetUntestedModels().Where(x => x.LabelName == "GoalScore").OrderByDescending(x => x.OverallMedianAccuracy);

            foreach (var model in untestedModels)
            {
                var notBeingCurrentlyTested = _savedResultModelRepository.GetAll().Any(x => x.PFIJobSavedModelId == model.PFIJobSavedModelId && x.TestingInProgress == false && x.TestingFailed == false);

                var outcome = model.Outcome;

                if (notBeingCurrentlyTested)
                {
                    model.TestingInProgress = true;
                    await _savedResultModelRepository.Update(model);

                    MLContext mlContext = new MLContext();
                    List<AllStatsForGoalScoreTesting> stats = await _modelTestingRepository.GetAllStatsForGoalScoreTestingByLeagueId(model.PFIProccessingJob.LeagueId);

                    stats = stats.Where(x => x.FullTimeResult == outcome).ToList();


                    var allSeasons = new HashSet<string> { "1415", "1516", "1617", "1718", "1819", "1920", "2021", "2122", "2223" };
                    allSeasons.Remove(model.PFIProccessingJob.BlindTestSeasonId);
                    allSeasons.Remove(model.PFIProccessingJob.TestSeasonId);
                    allSeasons.Remove(model.PFIProccessingJob.IgnoreSeasonId);

                    List<PFIJobSavedModelDto> jobs = new List<PFIJobSavedModelDto>();

                    List<LeagueSeasonGoalScorePredictionStatsDto> blindTestStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();
                    List<LeagueSeasonGoalScorePredictionStatsDto> testStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();
                    List<LeagueSeasonGoalScorePredictionStatsDto> validationStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();
                    List<LeagueSeasonGoalScorePredictionStatsDto> overallStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();

                    //result
                    try
                    {

                        Parallel.Invoke(
                       () => blindTestStats.Add(TestLeagueSeasonGoalScoreDbModel(model.Model, mlContext, stats.Where(x => x.SeasonId == model.PFIProccessingJob.BlindTestSeasonId))),
                       () => testStats.Add(TestLeagueSeasonGoalScoreDbModel(model.Model, mlContext, stats.Where(x => x.SeasonId == model.PFIProccessingJob.TestSeasonId)))
                       );


                        var actions = new Dictionary<string, Task>();

                        foreach (var season in allSeasons)
                        {
                            actions.Add(season, new Task(delegate { validationStats.Add(TestLeagueSeasonGoalScoreDbModel(model.Model, mlContext, stats.Where(x => x.SeasonId == season))); }));
                        }

                        actions.Where(x => allSeasons.Contains(x.Key)).AsParallel().ForAll(x => x.Value.RunSynchronously());

                        overallStats.AddRange(blindTestStats);
                        overallStats.AddRange(testStats);
                        overallStats.AddRange(validationStats);

                        model.FullyTestedOverallAccuracy = Math.Round((double)(overallStats.Sum(x => x.NoCorrectScores) * 100) / (overallStats.Sum(x => x.NoMatchesTested)), 3);
                        model.FullyTestedBlindTestAccuracy = Math.Round((double)(blindTestStats.Sum(x => x.NoCorrectScores) * 100) / blindTestStats.Sum(x => x.NoMatchesTested), 3);
                        model.FullyTestedTestAccuracy = Math.Round((double)(testStats.Sum(x => x.NoCorrectScores) * 100) / testStats.Sum(x => x.NoMatchesTested), 3);
                        model.FullyTestedValidationAccuracy = Math.Round((double)(validationStats.Sum(x => x.NoCorrectScores) * 100) / validationStats.Sum(x => x.NoMatchesTested), 3);

                        model.TotalNoMatchesTested = overallStats.Sum(x => x.NoMatchesTested);
                        model.NoBlindTestMatchesTested = blindTestStats.Sum(x => x.NoMatchesTested);
                        model.NoTestMatchesTested = testStats.Sum(x => x.NoMatchesTested);
                        model.NoValidationMatchesTested = validationStats.Sum(x => x.NoMatchesTested);

                        model.NoCorrectPredictions = overallStats.Sum(x => x.NoCorrectScores);
                        model.FullyTested = true;
                        model.TestingInProgress = false;
                        model.DateTested = DateTime.Now;

                        await _savedResultModelRepository.Update(model);

                    }
                    catch (Exception ex)
                    {
                        var derp2 = ex;
                        model.TestingInProgress = false;
                        model.TestingFailed = true;
                        model.Notes = ex.ToString();
                        await _savedResultModelRepository.Update(model);
                    }

                }
            }

            return true;
        }




 


        [Queue("alienware-dev")]
        [DisableConcurrentExecution(timeoutInSeconds: 5)]
        [AutomaticRetry(Attempts = 0, LogEvents = false, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
        public async Task<bool> FullyTestUntestedSavedGoalScoreModelsFromStoredProcedure(PerformContext context)
        {

            var untestedModels = _savedResultModelRepository.GetUntestedModels().Where(x => x.LabelName == "GoalScore" && x.FullyTested == false).OrderByDescending(x => x.OverallMedianAccuracy);

            foreach (var model in untestedModels)
            {
                var notBeingCurrentlyTested = _savedResultModelRepository.GetAll().Any(x => x.PFIJobSavedModelId == model.PFIJobSavedModelId && x.TestingInProgress == false && x.TestingFailed == false);

               // var outcome = model.Outcome;

                if (notBeingCurrentlyTested)
                {
                    model.TestingInProgress = true;
                    await _savedResultModelRepository.Update(model);

                    MLContext mlContext = new MLContext();

                    //List<AllStatsForGoalScoreTesting> stats = await _modelTestingRepository.GetAllStatsForGoalScoreTestingByLeagueId(model.PFIProccessingJob.LeagueId);

                    List<dynamic> stats = await _modelTestingRepository.GetDynamicStatsForTestingByStoredProcedureName($"{model.PFIProccessingJob.StoredProcedureName}_table");
                    stats = stats.Where(x => x.LeagueId == "E0").ToList();


                    var allSeasons = new HashSet<string> { "1415", "1516", "1617", "1718", "1819", "1920", "2021", "2122", "2223" };
                    allSeasons.Remove(model.PFIProccessingJob.BlindTestSeasonId);
                    allSeasons.Remove(model.PFIProccessingJob.TestSeasonId);
                    allSeasons.Remove(model.PFIProccessingJob.IgnoreSeasonId);

                    List<PFIJobSavedModelDto> jobs = new List<PFIJobSavedModelDto>();

                    List<LeagueSeasonGoalScorePredictionStatsDto> blindTestStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();
                    List<LeagueSeasonGoalScorePredictionStatsDto> testStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();
                    List<LeagueSeasonGoalScorePredictionStatsDto> validationStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();
                    List<LeagueSeasonGoalScorePredictionStatsDto> overallStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();

                    //result
                    try
                    {

                        Parallel.Invoke(
                       () => blindTestStats.Add(TestLeagueSeasonGoalScoreDbModelDynamicFeatures(model.Model, mlContext, stats.Where(x => x.SeasonId == model.PFIProccessingJob.BlindTestSeasonId).ToList(), "GoalScore")),
                       () => testStats.Add(TestLeagueSeasonGoalScoreDbModelDynamicFeatures(model.Model, mlContext, stats.Where(x => x.SeasonId == model.PFIProccessingJob.TestSeasonId).ToList(), "GoalScore"))
                       );


                        var actions = new Dictionary<string, Task>();

                        foreach (var season in allSeasons)
                        {
                            actions.Add(season, new Task(delegate { validationStats.Add(TestLeagueSeasonGoalScoreDbModelDynamicFeatures(model.Model, mlContext, stats.Where(x => x.SeasonId == season).ToList(), "GoalScore")); }));
                        }

                        actions.Where(x => allSeasons.Contains(x.Key)).AsParallel().ForAll(x => x.Value.RunSynchronously());

                        overallStats.AddRange(blindTestStats);
                        overallStats.AddRange(testStats);
                        overallStats.AddRange(validationStats);

                        //model.FullyTestedOverallAccuracy = Math.Round((double)(overallStats.Sum(x => x.NoCorrectScores) * 100) / (overallStats.Sum(x => x.NoMatchesTested)), 3);
                       model.FullyTestedOverallAccuracy = overallStats.Sum(x => x.NoMatchesTested) == 0 || double.IsNaN(overallStats.Sum(x => x.NoMatchesTested)) ? 0.0 : Math.Round((double)(overallStats.Sum(x => x.NoCorrectScores) * 100) / (overallStats.Sum(x => x.NoMatchesTested)), 3);

                       // model.FullyTestedBlindTestAccuracy = Math.Round((double)(blindTestStats.Sum(x => x.NoCorrectScores) * 100) / blindTestStats.Sum(x => x.NoMatchesTested), 3);
                        model.FullyTestedBlindTestAccuracy = blindTestStats.Sum(x => x.NoMatchesTested) == 0 || double.IsNaN(blindTestStats.Sum(x => x.NoMatchesTested)) ? 0.0 : Math.Round((double)(blindTestStats.Sum(x => x.NoCorrectScores) * 100) / blindTestStats.Sum(x => x.NoMatchesTested), 3);

                       // model.FullyTestedTestAccuracy = Math.Round((double)(testStats.Sum(x => x.NoCorrectScores) * 100) / testStats.Sum(x => x.NoMatchesTested), 3);
                       model.FullyTestedTestAccuracy = testStats.Sum(x => x.NoMatchesTested) == 0 || double.IsNaN(testStats.Sum(x => x.NoMatchesTested)) ? 0.0 : Math.Round((double)(testStats.Sum(x => x.NoCorrectScores) * 100) / testStats.Sum(x => x.NoMatchesTested), 3);

                        //model.FullyTestedValidationAccuracy = Math.Round((double)(validationStats.Sum(x => x.NoCorrectScores) * 100) / validationStats.Sum(x => x.NoMatchesTested), 3);
                       model.FullyTestedValidationAccuracy = validationStats.Sum(x => x.NoMatchesTested) == 0 || double.IsNaN(validationStats.Sum(x => x.NoMatchesTested)) ? 0.0 : Math.Round((double)(validationStats.Sum(x => x.NoCorrectScores) * 100) / validationStats.Sum(x => x.NoMatchesTested), 3);



                        model.TotalNoMatchesTested = overallStats.Sum(x => x.NoMatchesTested);
                        model.NoBlindTestMatchesTested = blindTestStats.Sum(x => x.NoMatchesTested);
                        model.NoTestMatchesTested = testStats.Sum(x => x.NoMatchesTested);
                        model.NoValidationMatchesTested = validationStats.Sum(x => x.NoMatchesTested);

                        model.NoCorrectPredictions = overallStats.Sum(x => x.NoCorrectScores);
                        model.FullyTested = true;
                        model.TestingInProgress = false;
                        model.DateTested = DateTime.Now;

                        await _savedResultModelRepository.Update(model);

                    }
                    catch (Exception ex)
                    {
                        var derp2 = ex;
                        model.TestingInProgress = false;
                        model.TestingFailed = true;
                        model.Notes = ex.ToString();
                        await _savedResultModelRepository.Update(model);
                    }

                }
            }

            return true;
        }






        public LeagueSeasonResultPredictionStatsDto TestLeagueSeasonResultModel(string modelPath, MLContext mlContext, IEnumerable<AllStatsForResultTesting> seasonMatchStats)
        {
            //MLContext mlContext = new MLContext();
            int guessedHome = 0;
            int guessedDraw = 0;
            int guessedAway = 0;

            LeagueSeasonResultPredictionStatsDto predictionStats = new LeagueSeasonResultPredictionStatsDto();





            Parallel.ForEach(seasonMatchStats, match =>
            {
                var prediction = _predictionService.PredictSpecifyModelPath(match, modelPath, mlContext).Prediction;

                if (prediction != 0)
                {
                    predictionStats.NoMatchesTested++;

                    switch (prediction)
                    {
                        case 1:
                            guessedHome++;
                            break;
                        case 2:
                            guessedDraw++;
                            break;
                        case 3:
                            guessedAway++;
                            break;
                    }

                    if (prediction == match.FullTimeResult) //exact score guessed correctly
                    {
                        predictionStats.NoCorrectResult++;
                    }

                }







            });

            predictionStats.ResultCorrectPercent = (predictionStats.NoCorrectResult * 100.00) / predictionStats.NoMatchesTested;

            predictionStats.GuessedHomePercent = (guessedHome * 100.00) / predictionStats.NoMatchesTested;
            predictionStats.GuessedDrawPercent = (guessedDraw * 100.00) / predictionStats.NoMatchesTested;
            predictionStats.GuessedAwayPercent = (guessedAway * 100.00) / predictionStats.NoMatchesTested;


            return predictionStats;



        }

        public LeagueSeasonResultPredictionStatsDto TestLeagueSeasonResultDbModel(byte[] model, MLContext mlContext, IEnumerable<AllStatsForResultTesting> seasonMatchStats)
        {
            //MLContext mlContext = new MLContext();
            int guessedHome = 0;
            int guessedDraw = 0;
            int guessedAway = 0;

            LeagueSeasonResultPredictionStatsDto predictionStats = new LeagueSeasonResultPredictionStatsDto();


            Parallel.ForEach(seasonMatchStats, match =>
            {


                var prediction = _predictionService.PredictSpecifyFromDbModel(match, model, mlContext).Prediction;



                if (prediction != null)
                {
                    predictionStats.NoMatchesTested++;

                    switch (prediction)
                    {
                        case 1:
                            guessedHome++;
                            break;
                        case 2:
                            guessedDraw++;
                            break;
                        case 3:
                            guessedAway++;
                            break;
                    }

                    if (prediction == match.FullTimeResult) //exact score guessed correctly
                    {
                        predictionStats.NoCorrectResult++;
                    }

                }







            });

            predictionStats.ResultCorrectPercent = (predictionStats.NoCorrectResult * 100.00) / predictionStats.NoMatchesTested;

            predictionStats.GuessedHomePercent = (guessedHome * 100.00) / predictionStats.NoMatchesTested;
            predictionStats.GuessedDrawPercent = (guessedDraw * 100.00) / predictionStats.NoMatchesTested;
            predictionStats.GuessedAwayPercent = (guessedAway * 100.00) / predictionStats.NoMatchesTested;


            return predictionStats;



        }

        public LeagueSeasonGoalScorePredictionStatsDto TestLeagueSeasonGoalScoreDbModel(byte[] model, MLContext mlContext, IEnumerable<AllStatsForGoalScoreTesting> seasonMatchStats)
        {
            //MLContext mlContext = new MLContext();
            int guessedHome = 0;
            int guessedDraw = 0;
            int guessedAway = 0;

            LeagueSeasonGoalScorePredictionStatsDto predictionStats = new LeagueSeasonGoalScorePredictionStatsDto();


            Parallel.ForEach(seasonMatchStats, match =>
            {


                var prediction = _predictionService.PredictGoalScoreFromDbModel(match, model, mlContext).Prediction;



                if (prediction != null)
                {
                    predictionStats.NoMatchesTested++;

                    //switch (prediction)
                    //{
                    //    case "H":
                    //        guessedHome++;
                    //        break;
                    //    case "D":
                    //        guessedDraw++;
                    //        break;
                    //    case "A":
                    //        guessedAway++;
                    //        break;
                    //}

                    if (prediction == match.GoalScore) //exact score guessed correctly
                    {
                        predictionStats.NoCorrectScores++;
                    }

                }







            });

            predictionStats.ScoreCorrectPercent = (predictionStats.NoCorrectScores * 100.00) / predictionStats.NoMatchesTested;

            predictionStats.GuessedHomePercent = (guessedHome * 100.00) / predictionStats.NoMatchesTested;
            predictionStats.GuessedDrawPercent = (guessedDraw * 100.00) / predictionStats.NoMatchesTested;
            predictionStats.GuessedAwayPercent = (guessedAway * 100.00) / predictionStats.NoMatchesTested;


            return predictionStats;



        }





        public LeagueSeasonGoalScorePredictionStatsDto TestLeagueSeasonGoalScoreDbModelDynamicFeatures(byte[] model, MLContext mlContext, List<dynamic> seasonMatchStats, string labelName)
        {
            //MLContext mlContext = new MLContext();
            int guessedHome = 0;
            int guessedDraw = 0;
            int guessedAway = 0;

            LeagueSeasonGoalScorePredictionStatsDto predictionStats = new LeagueSeasonGoalScorePredictionStatsDto();



            int totalMatchesTested = 0;
            int totalCorrectScores = 0;
            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = -1 }; // -1 means it will utilize all available cores

            Parallel.ForEach(seasonMatchStats, parallelOptions, match =>
            {
                var prediction = _predictionService.PredictDbDbModelWithDynamicFeatures(mlContext, model, match, labelName);

                if (prediction != null)
                {
                    Interlocked.Increment(ref totalMatchesTested); // Atomically increment the local variable

                    if (prediction == match.GoalScore) // exact score guessed correctly
                    {
                        Interlocked.Increment(ref totalCorrectScores); // Atomically increment the local variable
                    }
                }
                else
                {
                    var test = match;
                }
            });

            predictionStats.NoMatchesTested += totalMatchesTested;
            predictionStats.NoCorrectScores += totalCorrectScores;


            predictionStats.ScoreCorrectPercent = (predictionStats.NoCorrectScores * 100.00) / predictionStats.NoMatchesTested;



            return predictionStats;



        }


        public LeagueSeasonGoalScorePredictionStatsDto TestLeagueSeasonGoalScoreZipModelDynamicFeatures(string modelPath, MLContext mlContext, List<dynamic> seasonMatchStats)
        {
            //MLContext mlContext = new MLContext();
            int guessedHome = 0;
            int guessedDraw = 0;
            int guessedAway = 0;

            LeagueSeasonGoalScorePredictionStatsDto predictionStats = new LeagueSeasonGoalScorePredictionStatsDto();



            int totalMatchesTested = 0;
            int totalCorrectScores = 0;
            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = -1 }; // -1 means it will utilize all available cores

            Parallel.ForEach(seasonMatchStats, parallelOptions, match =>
            {
                //var prediction = _predictionService.PredictDbDbModelWithDynamicFeatures(mlContext, model, match, labelName);
                var prediction = _predictionService.PredictGoalScoreModelWithDynamicFeatures(mlContext, match, "GoalScore", modelPath);

                if (prediction != null)
                {
                    Interlocked.Increment(ref totalMatchesTested); // Automically increment the local variable

                    if (prediction == match.GoalScore) // exact score guessed correctly
                    {
                        Interlocked.Increment(ref totalCorrectScores); // Atomically increment the local variable
                    }
                }
                else
                {
                    var test = match;
                }
            });

            predictionStats.NoMatchesTested += totalMatchesTested;
            predictionStats.NoCorrectScores += totalCorrectScores;


            predictionStats.ScoreCorrectPercent = (predictionStats.NoCorrectScores * 100.00) / predictionStats.NoMatchesTested;



            return predictionStats;



        }


        public LeagueSeasonResultPredictionStatsDto TestLeagueSeasonResultZipModelDynamicFeatures(string modelPath, MLContext mlContext, List<dynamic> seasonMatchStats)
        {
            //MLContext mlContext = new MLContext();
            int guessedHome = 0;
            int guessedDraw = 0;
            int guessedAway = 0;

            LeagueSeasonResultPredictionStatsDto predictionStats = new LeagueSeasonResultPredictionStatsDto();
 

            int totalMatchesTested = 0;
            int totalCorrectResults = 0;
            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = -1 }; // -1 means it will utilize all available cores

            Parallel.ForEach(seasonMatchStats, parallelOptions, match =>
            {
 

                //var prediction = _predictionService.PredictDbDbModelWithDynamicFeatures(mlContext, model, match, labelName);
                var prediction = _predictionService.PredictResultModelWithDynamicFeatures(mlContext, match, "FullTimeResult", modelPath);

                if (prediction != null && prediction != "")
                {
                    Interlocked.Increment(ref totalMatchesTested); // Automically increment the local variable

                    string fullTimeResult = match.FullTimeResult.ToString().TrimEnd('0').TrimEnd('.').Trim();

                    if (prediction == fullTimeResult) // exact score guessed correctly
                    {
                        Interlocked.Increment(ref totalCorrectResults); // Atomically increment the local variable
                    }

                    switch (prediction)
                    {
                        case "1":
                            Interlocked.Increment(ref guessedHome);
                            break;
                        case "2":
                            Interlocked.Increment(ref guessedDraw);
                            break;
                        case "3":
                            Interlocked.Increment(ref guessedAway);
                            break;
                    }
                }
                else
                {
                    var test = match;
                }
            });

            predictionStats.ResultCorrectPercent = (totalCorrectResults * 100.00) / totalMatchesTested;

            predictionStats.GuessedHomePercent = (guessedHome * 100.00) / totalMatchesTested;
            predictionStats.GuessedDrawPercent = (guessedDraw * 100.00) / totalMatchesTested;
            predictionStats.GuessedAwayPercent = (guessedAway * 100.00) / totalMatchesTested;
            predictionStats.NoMatchesTested = totalMatchesTested;
            predictionStats.NoCorrectResult = totalCorrectResults;


            return predictionStats;



        }

    }
}
