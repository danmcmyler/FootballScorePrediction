using AutoMapper;
using Dapper;
using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Data.Local.IRepos;
using FootballScorePrediction.Services.Ml.Dtos;
using FootballScorePrediction.Services.Ml.Helpers;
using FootballScorePrediction.Services.Ml.Interfaces;
using Hangfire;
using Microsoft.ML;
using Microsoft.ML.AutoML;
using Microsoft.ML.Data;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Dynamic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Providers
{
    public class QualityControlService : IQualityControlService
    {
        private IFeatureRepository _featureRepository;
        private readonly IPFITestRepository _pfiTestRepository;
        private readonly IModelTestingRepository _modelTestingRepository;
        private readonly IModelTestingService _modelTestingService;
        private readonly IPFIProccessingJobRepository _pfiJobRepository;
        private readonly IPFIJobSavedResultModelRepository _savedResultModelRepository;
        private readonly IPredictionService _predictionService;
        private IMapper _mapper;
        private readonly IMlHelpers _mlHelpers;

       public QualityControlService(IFeatureRepository featureRepository, IMapper mapper, IMlHelpers mlHelpers, IModelTestingRepository modelTestingRepository, IPFIProccessingJobRepository pfiJobRepository, IPFITestRepository pfiTestRepository, IPFIJobSavedResultModelRepository savedResultModelRepository, IPredictionService predictionService, IModelTestingService modelTestingService)
        {
            _mapper = mapper;
            _mlHelpers = mlHelpers;
            _pfiTestRepository = pfiTestRepository;
            _featureRepository = featureRepository;
            _modelTestingRepository = modelTestingRepository;
            _pfiJobRepository = pfiJobRepository;
            _savedResultModelRepository = savedResultModelRepository;
            _predictionService = predictionService;
            _modelTestingService = modelTestingService;
        }

        public async Task<bool> ProcessSavedModelsIgnoreSeasonResult(string ignoredSeason)
        {
            MLContext mlContext = new MLContext();

            var dynamicStats = await _modelTestingRepository.GetDynamicStatsForTestingByStoredProcedureName("OP_Result_Stats_Test");

            List<PFIJobSavedModel> storedModels = _savedResultModelRepository.GetAll().Where(x => x.FullyTestedIgnoredAccuracy == null && x.FullyTestedIgnoredAccuracy != 0 && x.FullyTestedIgnoredAccuracy == null && x.LabelName == "FullTimeResult" && x.PFIProccessingJobId == 1039 && x.FullyTestedBlindTestAccuracy > 56 && x.FullyTestedTestAccuracy > 56 && x.FullyTestedValidationAccuracy > 56).OrderByDescending(x => x.FullyTestedTestAccuracy).ToList();

            var ignoredDynamicStats = dynamicStats.Where(x => x.SeasonId == ignoredSeason).ToList();


            //Parallel.ForEach(zipFiles.OrderByDescending(x => x), parallelOptions, zipFilePath =>
            //{
            foreach (var savedmodel in storedModels)
            {
                List<LeagueSeasonResultPredictionStatsDto> ignoredStats = new List<LeagueSeasonResultPredictionStatsDto>();

                if (System.IO.File.Exists(savedmodel.ModelPath))
                {

                    //if (!storedModels.Any(savedObj => savedObj.ModelPath == savedmodel.ModelPath))
                    //{
                    try
                    {
                        ignoredStats.Add(_modelTestingService.TestLeagueSeasonResultZipModelDynamicFeatures(savedmodel.ModelPath, mlContext, ignoredDynamicStats));
                        savedmodel.FullyTestedIgnoredAccuracy = Math.Round(ignoredStats.FirstOrDefault().ResultCorrectPercent, 3);

                        savedmodel.Outcome = savedmodel.NoTestMatchesTested.ToString();

                        _savedResultModelRepository.UpdateSavedModel(savedmodel);

                    }
                    catch (Exception ex)
                    {
                        var derp = ex;
                    }



                    // _savedResultModelRepository.Create(model);
                    //}
                }
                else
                {
                    savedmodel.FullyTestedIgnoredAccuracy = 0;
                    _savedResultModelRepository.UpdateSavedModel(savedmodel);
                }
            }


            return true;
        }
        public async Task<bool> ProcessSavedModelsIgnoreSeasonGoalScore(string ignoredSeason)
        {
            MLContext mlContext = new MLContext();

            var dynamicStats = await _modelTestingRepository.GetDynamicStatsForTestingByStoredProcedureName("OP_GoalScore_Stats_test");

            List<PFIJobSavedModel> storedModels = _savedResultModelRepository.GetAll().Where(x => x.FullyTestedIgnoredAccuracy == null && x.FullyTestedIgnoredAccuracy != 0 && x.LabelName == "GoalScore" && x.PFIProccessingJobId == 1039 && x.FullyTestedBlindTestAccuracy > 27).OrderByDescending(x => x.FullyTestedOverallAccuracy).ToList();

            var ignoredDynamicStats = dynamicStats.Where(x => x.SeasonId == ignoredSeason).ToList();


                //Parallel.ForEach(zipFiles.OrderByDescending(x => x), parallelOptions, zipFilePath =>
                //{
            foreach (var savedmodel in storedModels)
                {
                    List<LeagueSeasonGoalScorePredictionStatsDto> ignoredStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();

                if (System.IO.File.Exists(savedmodel.ModelPath))
                {

                    //if (!storedModels.Any(savedObj => savedObj.ModelPath == savedmodel.ModelPath))
                    //{
                    try
                        {
                            ignoredStats.Add(_modelTestingService.TestLeagueSeasonGoalScoreZipModelDynamicFeatures(savedmodel.ModelPath, mlContext, ignoredDynamicStats));
                            savedmodel.FullyTestedIgnoredAccuracy = Math.Round((double)(ignoredStats.Sum(x => x.NoCorrectScores) * 100) / ignoredStats.Sum(x => x.NoMatchesTested), 3);

                            _savedResultModelRepository.UpdateSavedModel(savedmodel);

                        }
                        catch (Exception ex)
                        {
                            var derp = ex;
                        }



                // _savedResultModelRepository.Create(model);
                //}
            }
                else
            {
                savedmodel.FullyTestedIgnoredAccuracy = 0;
                _savedResultModelRepository.UpdateSavedModel(savedmodel);
            }
        }


            return true;
        }

        public async Task<bool> ProcessSavedModels(double minScore, double maxScore)
        {
            string directoryPath = @"D:\FootballScorePrediction\QualityControl\best-to-test";
            MLContext mlContext = new MLContext();

            var dynamicStats =  await _modelTestingRepository.GetDynamicStatsForTestingByStoredProcedureName("OP_GoalScore_Stats_test");

            var storedModels = _savedResultModelRepository.GetAll();

         

            if (Directory.Exists(directoryPath))
            {
                string[] zipFiles = Directory.GetFiles(directoryPath, "*.zip");

                int noToProccess = zipFiles.Where(obj => !storedModels.Any(savedObj => savedObj.ModelPath == obj)).ToList().Count();




                //Parallel.ForEach(zipFiles.OrderByDescending(x => x), parallelOptions, zipFilePath =>
                //{
                foreach (string zipFilePath in zipFiles.OrderBy(x => x))
                {
                    PFIJobSavedModel model = new PFIJobSavedModel();
                    List<LeagueSeasonGoalScorePredictionStatsDto> blindTestStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();
                    List<LeagueSeasonGoalScorePredictionStatsDto> testStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();
                    List<LeagueSeasonGoalScorePredictionStatsDto> validationStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();
                    List<LeagueSeasonGoalScorePredictionStatsDto> overallStats = new List<LeagueSeasonGoalScorePredictionStatsDto>();

                    string zipFileName = Path.GetFileName(zipFilePath);
                    string zipFileNameOnly = Path.GetFileNameWithoutExtension(zipFilePath).Replace(" ", "").Replace("Main-seed", "Mainseed").Replace("Train-", "Train");

                    if (!storedModels.Any(savedObj => savedObj.ModelPath == zipFilePath))
                    {
                        string[] parts = zipFileNameOnly.Split('-');

                        double average = double.Parse(GetValue(parts, "Average"));
                        double train = double.Parse(GetValue(parts, "Train"));
                        double validation = double.Parse(GetValue(parts, "Validation"));
                        double test = double.Parse(GetValue(parts, "Test"));
                        string testSeason = GetValue(parts, "Excluded");
                        string trainingTime = GetValue(parts, "TrainingTime");
                        int mainSeed = Int32.Parse(GetValue(parts, "Mainseed"));
                        int seed = Int32.Parse(GetValue(parts, "seed"));
                        string dateCreated = zipFileNameOnly.Substring(zipFileNameOnly.LastIndexOf('-') + 1);

                        if (average > minScore && average < maxScore)
                        {
                            model.MainSeed = mainSeed;
                            model.OverallAccuracy = average;
                            model.Seed = seed;
                            model.TestAccuracy = test;
                            model.TrainAccuracy = train;
                            model.ValidationAccuracy = validation;
                            model.LabelName = "GoalScore";
                            model.ModelPath = zipFilePath;
                            model.ModelName = zipFileName;
                            model.StoredProcedureName = "OP_GoalScore_Stats_test";

                            var allSeasons = new HashSet<string> { "1415", "1516", "1617", "1718", "1819", "1920", "2021", "2122", "2223" };
                            allSeasons.Remove("2223");
                            allSeasons.Remove(testSeason);
                            allSeasons.Remove("2021");

                            try
                            {

                                // var dynamicResultStat = dynamicStats.FirstOrDefault();

                                //var goalScorePrediction = _predictionService.PredictModelWithDynamicFeatures(mlContext, dynamicResultStat, "GoalScore", zipFilePath);

                                Parallel.Invoke(
                             () => blindTestStats.Add(_modelTestingService.TestLeagueSeasonGoalScoreZipModelDynamicFeatures(zipFilePath, mlContext, dynamicStats.Where(x => x.SeasonId == "2223").ToList())),
                             () => testStats.Add(_modelTestingService.TestLeagueSeasonGoalScoreZipModelDynamicFeatures(zipFilePath, mlContext, dynamicStats.Where(x => x.SeasonId == testSeason).ToList())));


                                //var actions = new Dictionary<string, Task>();

                                //foreach (var season in allSeasons)
                                //{
                                //    actions.Add(season, new Task(delegate { validationStats.Add(_modelTestingService.TestLeagueSeasonGoalScoreZipModelDynamicFeatures(zipFilePath, mlContext, dynamicStats.Where(x => x.SeasonId == season).ToList())); }));
                                //}

                                //actions.Where(x => allSeasons.Contains(x.Key)).AsParallel().ForAll(x => x.Value.RunSynchronously());


                                Parallel.ForEach(allSeasons, season =>
                                {
                                    if (allSeasons.Contains(season))
                                    {
                                        validationStats.Add(_modelTestingService.TestLeagueSeasonGoalScoreZipModelDynamicFeatures(zipFilePath, mlContext, dynamicStats.Where(x => x.SeasonId == season).ToList()));
                                    }
                                });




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

                                model.PFIProccessingJobId = 1039;


                                model.Notes = "test";

                                await _savedResultModelRepository.Create(model);

                            }
                            catch (Exception ex)
                            {
                                var derp = ex;
                            }


                        }
                        // _savedResultModelRepository.Create(model);
                    }
                }
            }
            else
            {
                Console.WriteLine("Directory does not exist.");
            }

            return true;
        }

 

        static string GetValue(string[] parts, string keyword)
        {
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].StartsWith(keyword))
                {
                    return parts[i].Substring(keyword.Length);
                }
            }
            return string.Empty;
        }

        static List<string> ExtractFeaturesFromModel(string modelZipFilePath, List<string> possibleFeatures)
        {
            var foundFeatures = new List<string>();
            var schemaFileName = "Schema";

            using (ZipArchive archive = ZipFile.OpenRead(modelZipFilePath))
            {
                var schemaEntry = archive.GetEntry(schemaFileName);

                if (schemaEntry != null)
                {
                    using (var streamReader = new StreamReader(schemaEntry.Open()))
                    {
                        string schemaContent = streamReader.ReadToEnd();

                        // Split the schema content using null characters ('\0') as separators
                        string[] schemaSections = schemaContent.Split('\0');

                        foreach (var section in schemaSections)
                        {
                            foreach (var feature in possibleFeatures)
                            {
                                // Remove any leading digits and "Single", and then check if the feature is contained
                                string cleanedFeature = Regex.Replace(feature, @"^\d+|Single$", "");
                                if (section.Contains(cleanedFeature))
                                {
                                    foundFeatures.Add(cleanedFeature);
                                }
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"The '{schemaFileName}' file was not found in the ZIP archive.");
                }
            }

            return foundFeatures.ToList();
        }

        public List<string> GetFieldnamesFromDynamic(dynamic dynamicStoredprocedure)
        {
            List<string> fieldNames = new List<string>();

            // Extract field names from the first row
            dynamic firstRow = dynamicStoredprocedure; // Get the first row

            if (firstRow != null)
            {


                foreach (var property in ((IDictionary<string, object>)firstRow).Keys)
                {
                    fieldNames.Add(property);
                }

                // Print the field names
                foreach (string fieldName in fieldNames)
                {
                    Console.WriteLine(fieldName);
                }
            }

            return fieldNames;
        }

        public async Task<bool> QualityControlTester()
        {
            //string storedProcedure = "OP_Result_Stats_Train";
            //string storedProcedure = "OP_GoalScore_Stats_Train_CleanSheet";
            string storedProcedure = "OP_Team2CleanSheet_Stats_Train";

            string workingDirectory = @"Team2CleansSheet-Test";

            string seasonToIgnore = "";
            string testSeason = "1617";
            string labelName = "Team2CleanSheet";
            double minSaveScore = 0.61;
            int trainTime = 19;
            int noSeedsToTest = 1;
            int pfiIterations = 1;
            int trainerId = 2;
            int mainSeed = 17;
            int seed = 2;
            //List<int> pfiTrainerIds = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 19, 20, 21, 22, 23, 24, 26, 27, 28, 29, 30 }; //2,6,9,14
            //List<int> pfiTrainerIds = new List<int> { 
            //    3
            //    //, //fast forest pairwise
            //   // 14, //fast forest ova
            //    //9, //light pairsisde
            //    //21, //light gbm ova
            //    //26 //light gbm
            //}; //2,6,9,14
            //List<int> trainerIds = new List<int> {
            //    //1, 
            //    2, //fast forest
            //    8 //light gbm
            //    ,3 //LbfgsLogisticRegressionOva
            //    //, 3, 8, 
            //    //9, 1008
            //    //,1012 
            //};
           

            List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(storedProcedure);
            allFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList();
            allFeaturesToTestRows = allFeaturesToTestRows.Where(x => !(x.SeasonId == seasonToIgnore)).ToList();
            List<string> allStoredProcedureFieldNames = GetFieldnamesFromDynamic(allFeaturesToTestRows.FirstOrDefault());

            allStoredProcedureFieldNames = allStoredProcedureFieldNames.Where(x => x != "SeasonId" && x != "LeagueId").ToList();

            List<string> filteredFeaturesAfterRemovalTest = new List<string>();
            List<string> filteredFeaturesAfterAdditionTest = new List<string>();

            string modelFeaturesStr = string.Join(",", allStoredProcedureFieldNames);
            Debug.WriteLine($"");
            Debug.WriteLine($"BaseLine");
            var baseline = await TestBestFeatures(allFeaturesToTestRows, labelName, modelFeaturesStr, testSeason, seasonToIgnore, workingDirectory, minSaveScore, trainTime, (allFeaturesToTestRows.Count()), trainerId, mainSeed, seed, 1);
            Debug.WriteLine($"");

            List<string> filteredFeatures = allStoredProcedureFieldNames.ToList().Where(x => x != labelName && x != "SeasonId" && x != "LeagueId").ToList();

            var featureIterationBaseline = new BestFeatureTestBestResults();
            bool featureRemoved = true;

            var highestValidation = baseline.Validation;
            var highestTest = baseline.Test;
            var highestTrain = baseline.Train;
            var highestAverage = baseline.Average;

 
            while (featureRemoved)
            {

                featureRemoved = false;
                string filteredFeaturesStr = string.Join(",", filteredFeatures);

                foreach (var featureToRemove in filteredFeatures.Where(p => p != labelName).ToList())
                {
      

                    BestFeatureTestBestResults testResult = new BestFeatureTestBestResults();
                    List<string> featuresToTestList = new List<string>();
                    featuresToTestList = filteredFeatures.Where(x => x != featureToRemove).ToList();

                    Debug.WriteLine($"Removed: {featureToRemove}");

                    string featuresToTestStr = string.Join(",", featuresToTestList);

                    testResult = await TestBestFeatures(allFeaturesToTestRows, labelName, featuresToTestStr, testSeason, seasonToIgnore, workingDirectory, minSaveScore, trainTime, (featuresToTestList.Count()), trainerId, mainSeed, seed, noSeedsToTest);


                    double baselineAverage = featureIterationBaseline.Average;
                    double baselineTrain = featureIterationBaseline.Train;
                    double baselineValidation = featureIterationBaseline.Validation;
                    double baselineTest = featureIterationBaseline.Test;

                    double testResultAverage = testResult.Average;
                    double testResultTrain = testResult.Train;
                    double testResultValidation = testResult.Validation;
                    double testResultTest = testResult.Test;
 


                    bool improvementSignificant = IsImprovementSignificant(
                         featureIterationBaseline.Average, featureIterationBaseline.Train, featureIterationBaseline.Validation, featureIterationBaseline.Test,
                         testResult.Average, testResult.Train, testResult.Validation, testResult.Test,
                         highestAverage, highestTrain, highestValidation, highestTest
                     );


                    if (testResult.Train == featureIterationBaseline.Train && testResult.Validation == featureIterationBaseline.Validation && testResult.Test == featureIterationBaseline.Test && testResult.Average == featureIterationBaseline.Average)
                    {
                        Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} NO CHANGE");
                        Debug.WriteLine($"");
                    }
                    // else if (testResult.Validation >= featureIterationBaseline.Validation && testResult.Test >= featureIterationBaseline.Test && testResult.Average >= featureIterationBaseline.Average)
                    // else if (  (testResult.Validation >= highestValidation && testResult.Validation >= baseline.Validation) &&  (testResult.Test >= highestTest && testResult.Test >= baseline.Test)  )
                   // else if ((testResult.Average >= highestAverage && testResult.Average >= baseline.Average))
                   else if (improvementSignificant)
                    {
                        Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE IMPROVED");
                        filteredFeatures.Remove(featureToRemove);
                        featureRemoved = true;

                        featureIterationBaseline = testResult;
                        if (testResult.Train > highestTrain)
                        {
                            highestTrain = testResult.Train;
                        }
                        if (testResult.Validation > highestValidation)
                        {
                            highestValidation = testResult.Validation;
                        }
                        if (testResult.Test > highestTest)
                        {
                            highestTest = testResult.Test;
                        }
                        if (testResult.Average > highestAverage)
                        {
                            highestAverage = testResult.Average;
                        }



                        Debug.WriteLine($"");
                        break;  // Exit the loop and restart as a feature has been removed
                    }
                    else
                    {
                        Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE NOT IMPROVED");
                        Debug.WriteLine($"");
                    }


                }
            }




            //string filteredFeaturesToTestStr = "EuropeanHandicapDrawProbability,EuropeanHandicapAwayWinProbability,AsianHandicapHomeWinProbability,AsianHandicapAwayWinProbability,Team1GoalsConcededForm4,Team2GoalsConcededForm4,Team2SeasonAvgAwayGoalsConceded,Team2FormWeightedAwayGoals4,Team2FormWeightedAwayGoalsConceded4,Team1HomeCleanSheetForm4,Team11Xg,DnBSampleStdDevTeam2Odds,DnBTeam2OddsSpread,DnBMaxTeam2Odds,DnBAvgTeam1Odds,DnBAvgTeam2Odds,OneTwoMinTeam1Odds,OneTwoMaxDrawOdds,OneTwoAvgTeam1Odds,HGDCum,HGDCum,HGDCumTot,GDCumTotDiff,AGForm4,GWFormDiff,GWFormTotDiff,GWFormDiff,GWFormDiff4,PWFormDiff,PWFormDiff4,HPWForm,HPWFormTot,HPWFormTot4,APWFormTot,APWFormTot4,PWFormTotDiff,PWFormTotDiff4,AGWForm,AGWForm7,HGWForm,HGWFormTot,HGWFormTot7,HPWForm,HPWFormTot,HPWFormTot7,Team1GoalXg,Team2GoalXg,Team1AttackStrength,Team2DefenseStrength,Team1SeasonGoalXg,Team2SeasonGoalXg,Team2AttackStrength,Team1DefenseStrength"; ;
            // string filteredFeaturesToTestStr = string.Join(",", filteredFeatures);
            //var filteredFeaturesTest = new List<string>(filteredFeatures.Split(','));

            List<string> addedFeaturesList = filteredFeatures.ToList();

            foreach (var featureToAdd in allStoredProcedureFieldNames.Where(p => !filteredFeatures.Any(p2 => p2 == p)).ToList())
            {

                BestFeatureTestBestResults testResult = new BestFeatureTestBestResults();
                List<string> featuresToTestList = new List<string>();

                featuresToTestList.Add(featureToAdd);
                //featuresToTestList.AddRange(modelFeatures);

                Debug.WriteLine($"Added: {featureToAdd}");

                string featuresToTestStr = string.Join(",", featuresToTestList);

                testResult = await TestBestFeatures(allFeaturesToTestRows, labelName, featuresToTestStr, testSeason, seasonToIgnore, workingDirectory, minSaveScore, trainTime, (featuresToTestList.Count()), trainerId, mainSeed, seed, noSeedsToTest); //1718



                if (testResult.Train == featureIterationBaseline.Train && testResult.Validation == featureIterationBaseline.Validation && testResult.Test == featureIterationBaseline.Test && testResult.Average == featureIterationBaseline.Average)
                {
                    Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} NO CHANGE");
                    Debug.WriteLine($"");
                }
                // else if (testResult.Validation >= featureIterationBaseline.Validation && testResult.Test >= featureIterationBaseline.Test && testResult.Average >= featureIterationBaseline.Average)
                else if (((testResult.Validation >= highestValidation && testResult.Validation >= baseline.Validation) || (testResult.Test >= highestTest && testResult.Test >= baseline.Test)) && testResult.Average >= featureIterationBaseline.Average)
                {
                    Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE IMPROVED");
                    addedFeaturesList.Add(featureToAdd);
                    featureRemoved = true;
                    featureIterationBaseline = testResult;


                    if (testResult.Validation > highestValidation)
                    {
                        highestValidation = testResult.Validation;
                    }
                    if (testResult.Test > highestTest)
                    {
                        highestTest = testResult.Test;
                    }
                    if (testResult.Average > highestAverage)
                    {
                        highestAverage = testResult.Average;
                    }
                    Debug.WriteLine($"");
                    /// break;  // Exit the loop and restart as a feature has been removed
                }
                else
                {
                    Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE NOT IMPROVED");
                    Debug.WriteLine($"");
                }
            }

            var derp = addedFeaturesList;


            //Random random = new Random();

            ////for (int i = 0; i < 1; i++)
            ////{


            ////testSeason = GetBestTestSeason(allFeaturesToTestRows, featuresToTestBaselineStr, workingDirectory, labelName, 10, seasonToIgnore, 8, i);


            //List<string> allStoredprocedureFeatures = new List<string>();
            //foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
            //{
            //    //if (prop.Name != "FullTimeResult" && prop.Name != "SeasonId" && prop.Name != "LeagueId" && !bestFeatures.Contains(prop.Name))
            //    //{
            //    //    allStoredprocedureFeatures.Add(prop.Name);
            //    //}

            //    if (prop.Name != "GoalScore" && prop.Name != "SeasonId" && prop.Name != "LeagueId" && !modelFeatures.Contains(prop.Name))
            //    {
            //        allStoredprocedureFeatures.Add(prop.Name);
            //    }
            //}

            //var currentBestScoreAsync = await TestBestFeatures(allFeaturesToTestRows, labelName, string.Join(",", modelFeatures), "1819", seasonToIgnore, workingDirectory, minSaveScore, 10, (modelFeatures.Count() + 1), trainerId, 0, seed, noSeedsToTest); //1718
            //var currentBestScore = currentBestScoreAsync.WeightedScore;



            ////List<Tuple<int, int>> bestSeeds = null;
            ////var bestSeedsAsync = await GetBestSeeds(allFeaturesToTestRows, labelName, $"{string.Join(",", bestFeatures)}", testSeason, seasonToIgnore, workingDirectory, trainTime,
            ////                                    (bestFeatures.Count()), trainerId, 5, 50, 0.11);
            ////bestSeeds = bestSeedsAsync;


            //allStoredprocedureFeatures = allStoredprocedureFeatures.Distinct().OrderBy(_ => random.Next()).ToList();
            ////double currentBestScore = 0.0;
            //double currentBestAverage = 0.0;




            //    foreach (var feature in allStoredprocedureFeatures.Distinct().ToList())
            //    {
            //        BestFeatureTestBestResults bestResult = new BestFeatureTestBestResults();

            //        var featuresToTest = $"{string.Join(",", modelFeatures)},{feature}";

            //        Debug.WriteLine($"Testing Feature: {feature}");

            //        //testSeason = GetBestTestSeason(allFeaturesToTestRows, featuresToTest, workingDirectory, labelName, 10, seasonToIgnore, 8, i);
            //        var bestResultAsync = await TestBestFeatures(allFeaturesToTestRows, labelName, featuresToTest, "1819", seasonToIgnore, workingDirectory, minSaveScore, trainTime, (modelFeatures.Count() + 1), trainerId, i, noSeedsToTest); //1718
            //        bestResult = bestResultAsync;

            //        //var bestResultAsync = await GetBestFeaturesWithBestSeeds(allFeaturesToTestRows, labelName, featuresToTest, testSeason,  seasonToIgnore, workingDirectory, minSaveScore, trainTime,  (bestFeatures.Count() + 1), trainerId, bestSeeds);
            //        //bestResult = bestResultAsync;

            //        double result = bestResult.WeightedScore - currentBestScore;
            //        double resultAvg = bestResult.Average - currentBestAverage;

            //        //if (bestResult.WeightedScore >= currentBestScore && bestResult.Train < 0.17
            //            //&& bestResult.Average >= currentBestAverage
            //          //  )
            //        if (bestResult.ModelSaved)
            //        {
            //            currentBestScore = bestResult.WeightedScore;
            //            currentBestAverage = bestResult.Average;
            //           // modelFeatures.Add(feature);

            //            Debug.WriteLine($"Average: {bestResult.Average} - {result} Increase {feature} Added");
            //        }
            //        else
            //        {
            //            Debug.WriteLine($"Average: {bestResult.Average} - {result} Decrease {feature} Ignored");
            //        }

            //        Debug.WriteLine($"");
            //    }

            //    var finalFeatures = string.Join(",", modelFeatures);
            //    Debug.WriteLine($"Final Features: {finalFeatures}");
            //}

            // string featuresToTestStr = string.Join(",", featuresToTestList);

            //Debug.WriteLine($"Adding: { string.Join(",", selectedFeatures)} ({selectedFeatures.Count()})");
            // int numberOfFeaturesToSelect = random.Next(1, 1);
            //List<string> selectedFeatures = bestFeatures.Except(coreFeatures).OrderBy(_ => random.Next()).Take(numberOfFeaturesToSelect).ToList();


        //    List<BestFeatureTestBestResults> bestfeaturesTestResults = new List<BestFeatureTestBestResults>();


            //foreach (int pfiTrainerId in pfiTrainerIds)
            //{
            //    PFITest pfiTest = new PFITest();


            //    try
            //    {

            //        int randomSeed = new Random().Next(0, 10000);

            //        pfiTest = PFITest(allFeaturesToTestRows, pfiTrainerId, workingDirectory, labelName, pfiIterations, randomSeed);

            //        //List<dynamic> firstpassFeatures = FilterDynamicList(allFeaturesToTestRows, pfiTestOne.BestFeatures, "FullTimeResult");
            //        //PFITest secondPass = PFITest(firstpassFeatures, pfiTrainerId, workingDirectory, labelName, pfiIterations);


            //        //List<dynamic> secondpassFeatures = FilterDynamicList(allFeaturesToTestRows, secondPass.BestFeatures, "FullTimeResult");
            //        //PFITest thirdPass = PFITest(secondpassFeatures, pfiTrainerId, workingDirectory, labelName, pfiIterations);

            //        //List<dynamic> thirdpassFeatures = FilterDynamicList(allFeaturesToTestRows, thirdPass.BestFeatures, "FullTimeResult");
            //        //pfiTest = PFITest(thirdpassFeatures, pfiTrainerId, workingDirectory, labelName, pfiIterations);


            //        if (pfiTest.BestFeatures.Contains("AverageAsianHandicap"))
            //        {
            //            pfiTest.BestFeatures = string.Join(",", new[] { "AverageAsianHandicap" }
            //                .Concat(pfiTest.BestFeatures.Split(',').Where(e => e != "AverageAsianHandicap")));
            //        }
            //        else
            //        {
            //            pfiTest.BestFeatures = "AverageAsianHandicap," + pfiTest.BestFeatures;
            //        }





            //        testSeason = GetBestTestSeason(allFeaturesToTestRows, pfiTest.BestFeatures, workingDirectory, labelName, 10, seasonToIgnore, 8, randomSeed);



            //            //int bestfeature = GetPFITopFeature(allFeaturesToTestRows, labelName, pfiTest.BestFeatures, testSeason, seasonToIgnore, workingDirectory, 10, 8, randomSeed);

            //            foreach (var trainer in trainerIds)
            //            {
            //                try
            //                {
            //                BestFeatureTestBestResults bestResult = new BestFeatureTestBestResults();

            //                     bestResult = await TestBestFeatures(allFeaturesToTestRows, labelName, pfiTest.BestFeatures, testSeason, seasonToIgnore,
            //                                workingDirectory, minSaveScore, 30, 20, trainer, randomSeed, seed, noSeedsToTest);

            //                    bestResult.PfiTrainer = pfiTrainerId;

            //                    bestfeaturesTestResults.Add(bestResult);
            //                }
            //                catch (Exception ex)
            //                {
            //                    var err = ex;
            //                }
            //            }

            //            QualityControlTest test = new QualityControlTest();
            //            test.PFITest = pfiTest;
            //            test.Top5Results = bestfeaturesTestResults.OrderByDescending(x => x.Average).Take(5).ToList();

            //            //qualityControlTestResults.Add(test);


            //    }
            //    catch (Exception ex)
            //    {
            //        var errro = ex;
            //    }
            //}

            //var derp = qualityControlTestResults;

            // List<QualityControlTest> bestQualityControlTests = qualityControlTestResults.OrderByDescending(qcTest => qcTest.Top5Results.Max(result => result.Average)).ToList();

            //GenerateInsertSQLAndSaveToFile(bestQualityControlTests.Select(x => x.PFITest).ToList(), @$"D:\FootballScorePrediction\QualityControl\{workingDirectory}\insertquery.txt");

            return true;
        }

        private bool IsImprovementSignificant(
       double baselineAverage, double baselineTrain, double baselineValidation, double baselineTest,
       double testResultAverage, double testResultTrain, double testResultValidation, double testResultTest,
       double highestAverage, double highestTrain, double highestValidation, double highestTest)
        {
            // Check if improvement is observed in 'train', 'test', or 'average' metrics
            bool isAverageImproved = testResultAverage > highestAverage;
            bool isTrainImproved = testResultTrain > highestTrain || testResultTrain == highestTrain;
            bool isValidationImproved = testResultValidation > highestValidation || testResultValidation == highestValidation;
            bool isTestImproved = testResultTest > highestTest || testResultTest == highestTest;

            // Return true if improvement is observed in 'train', 'test', and 'average' metrics
            return isAverageImproved && (isValidationImproved || isTestImproved);
        }

        public async Task<bool> QualityControl()
        {  
            //string storedProcedure = "OP_Result_Stats_Train";
            //string storedProcedure = "OP_GoalScore_Stats_Train_CleanSheet";
            string storedProcedure = "OP_Team2CleanSheet_Stats_Train_WithShots";
        
            string workingDirectory = @"Team2CleansSheet-Test-WithShots";
 
            string seasonToIgnore = "2021";
            string testSeason = "1819";
            string labelName = "Team2CleanSheet";
            double minSaveScore = 0.61;
            int trainTime = 10;
            int noSeedsToTest = 1;
            int pfiIterations = 1;
            int trainerId = 2;
            int mainSeed = 1;
            int seed = 14;

            var minScore = 0.60;
            //List<int> pfiTrainerIds = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 19, 20, 21, 22, 23, 24, 26, 27, 28, 29, 30 }; //2,6,9,14
            //List<int> pfiTrainerIds = new List<int> { 
            //    3
            //    //, //fast forest pairwise
            //   // 14, //fast forest ova
            //    //9, //light pairsisde
            //    //21, //light gbm ova
            //    //26 //light gbm
            //}; //2,6,9,14
            //List<int> trainerIds = new List<int> {
            //    //1, 
            //    2, //fast forest
            //    8 //light gbm
            //    ,3 //LbfgsLogisticRegressionOva
            //    //, 3, 8, 
            //    //9, 1008
            //    //,1012 
            //};
            string[] featuresToExclude = new string[2];
 
            List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(storedProcedure);
            allFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList();
            allFeaturesToTestRows = allFeaturesToTestRows.Where(x => !(x.SeasonId == seasonToIgnore)).ToList();
            List<string> allStoredProcedureFieldNames = GetFieldnamesFromDynamic(allFeaturesToTestRows.FirstOrDefault());
 
            // ModelPath
            var modelZipFilePath = @"D:\FootballScorePrediction\Working-Directory\Team2CleanSheetWithShots\NA-SeedTest-Average0.6645 -Train-0.7455-Validation0.6281-Test0.6199-Excluded1819-TrainingTime10-Main-seed1-seed14-1701124293.zip";

            // Model Features
            List<string> modelFeatures = ExtractFeaturesFromModel(modelZipFilePath, allStoredProcedureFieldNames);
            modelFeatures = modelFeatures.Where(x => x!= "LeagueId" && x != "SeasonId").ToList();
            modelFeatures.OrderByDescending(x => x);
            //modelFeatures.Add("Team2CleanSheetForm4");
            //modelFeatures.Add("Team2CleanSheet");
            

            List<string> filteredFeaturesAfterRemovalTest = new List<string>();
            List<string> filteredFeaturesAfterAdditionTest = new List<string>();

            string modelFeaturesStr = string.Join(",", modelFeatures);

           // string modelFeaturesStr = "Team2CleanSheet,AverageAsianHandicap,EuropeanHandicapHomeWinProbability,EuropeanHandicapDrawProbability,EuropeanHandicapAwayWinProbability,AsianHandicapHomeWinProbability,Team1SeasonAvgHomeGoalsScored,Team2SeasonAvgAwayGoalsConceded,HeadToHeadTeam1AvgHomeGoalsScored,HeadToHeadTeam2AvgAwayGoalsScored,OneTwoPopulationStdDevTeam1Odds,OneTwoTeam1OddsSpread,OneTwoDrawOddsSpread,OneTwoMinTeam1Odds,OneTwoMaxDrawOdds,OneTwoAvgTeam1Odds,OneTwoAvgDrawOdds,HGDCum,HRANK,RankDiff,GCumDiff,STCumDiff,PCumTotDiff,HGCum,HSTCum,ASTCumTot,PFormDiff4,GFormTotDiff4,HPForm7,HSTForm7,AGFormTot7,HPFormTot7,ASTWForm,HGWFormTot,AGWFormTot,APWFormTot,STWFormDiff4,GWFormTotDiff4,HPWFormTot4,PWFormTotDiff4,HSTWForm7,STWFormDiff7,HSTWFormTot7,HGWForm7,PWFormTotDiff7,Team1GoalXg,Team2GoalXg,Team1SeasonGoalXg,Team2SeasonGoalXg,Team2AttackStrength";
            Debug.WriteLine($"");
            Debug.WriteLine($"BaseLine");
            var baseline = await TestBestFeatures(allFeaturesToTestRows, labelName, modelFeaturesStr, testSeason, seasonToIgnore, workingDirectory, minSaveScore, trainTime, (modelFeatures.Count()), trainerId, mainSeed, seed, 1);
            Debug.WriteLine($"");

            List<string> filteredFeatures = modelFeatures.ToList().Where(x => x != labelName).ToList();

            var featureIterationBaseline = new BestFeatureTestBestResults();
             bool featureRemoved = true;

            var highestValidation = baseline.Validation;
            var highestTest = baseline.Test;
            var highestAverage = baseline.Average;


       
               

                foreach (var featureToRemove in filteredFeatures.Where(p => p != labelName).ToList())
                {


                    BestFeatureTestBestResults testResult = new BestFeatureTestBestResults();
                    List<string> featuresToTestList = new List<string>();
                    featuresToTestList = filteredFeatures.Where(x => x != featureToRemove).ToList();

                    Debug.WriteLine($"Removed: {featureToRemove}");

                    string featuresToTestStr = string.Join(",", featuresToTestList);

                    testResult = await TestBestFeatures(allFeaturesToTestRows, labelName, featuresToTestStr, testSeason, seasonToIgnore, workingDirectory, minSaveScore, trainTime, (featuresToTestList.Count()), trainerId, mainSeed, seed, noSeedsToTest);

                    if (testResult.Train == featureIterationBaseline.Train && testResult.Validation == featureIterationBaseline.Validation && testResult.Test == featureIterationBaseline.Test && testResult.Average == featureIterationBaseline.Average)
                    {
                        Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} NO CHANGE");
                        Debug.WriteLine($"");
                    }
                else if (( testResult.Validation >= minScore) && (testResult.Test >= minScore))
                // else if (testResult.Validation >= featureIterationBaseline.Validation && testResult.Test >= featureIterationBaseline.Test && testResult.Average >= featureIterationBaseline.Average)
                //else if (  (testResult.Validation >= highestValidation && testResult.Validation >= baseline.Validation) &&  (testResult.Test >= highestTest && testResult.Test >= baseline.Test)  )
                //else if ((testResult.Validation >= bas && testResult.Validation >= baseline.Validation) && (testResult.Test >= highestTest && testResult.Test >= baseline.Test))

                // else if ((testResult.Average >= highestAverage && testResult.Average >= baseline.Average))
                {
                    Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE IMPROVED");
                        filteredFeatures.Remove(featureToRemove);
                        featureRemoved = true;
                        featureIterationBaseline = testResult;


                        if (testResult.Validation > highestValidation)
                        {
                            highestValidation = testResult.Validation;
                        }
                        if (testResult.Test > highestTest)
                        {
                            highestTest = testResult.Test;
                        }
                        if (testResult.Average > highestAverage)
                        {
                            highestAverage = testResult.Average;
                        }
                        Debug.WriteLine($"");
                        break;  // Exit the loop and restart as a feature has been removed
                    }
                    else
                    {
                        Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE NOT IMPROVED");
                        Debug.WriteLine($"");
                    }


                }
       


            while (featureRemoved)
            {
                featureRemoved = false;
                string filteredFeaturesStr = string.Join(",", filteredFeatures);

                foreach (var featureToRemove in filteredFeatures.Where(p => p != labelName).ToList())
                {


                    BestFeatureTestBestResults testResult = new BestFeatureTestBestResults();
                    List<string> featuresToTestList = new List<string>();
                    featuresToTestList = filteredFeatures.Where(x => x != featureToRemove).ToList();

                    Debug.WriteLine($"Removed: {featureToRemove}");

                    string featuresToTestStr = string.Join(",", featuresToTestList);

                    testResult = await TestBestFeatures(allFeaturesToTestRows, labelName, featuresToTestStr, testSeason, seasonToIgnore, workingDirectory, minSaveScore, trainTime, (featuresToTestList.Count()), trainerId, mainSeed, seed, noSeedsToTest);

                    if (testResult.Train == featureIterationBaseline.Train && testResult.Validation == featureIterationBaseline.Validation && testResult.Test == featureIterationBaseline.Test && testResult.Average == featureIterationBaseline.Average)
                    {
                        Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} NO CHANGE");
                        Debug.WriteLine($"");
                    }
                   // else if (testResult.Validation >= featureIterationBaseline.Validation && testResult.Test >= featureIterationBaseline.Test && testResult.Average >= featureIterationBaseline.Average)
                   // else if (  (testResult.Validation >= highestValidation && testResult.Validation >= baseline.Validation) &&  (testResult.Test >= highestTest && testResult.Test >= baseline.Test)  )
                   else if ((testResult.Average >= highestAverage && testResult.Average >= baseline.Average))
                            {
                        Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE IMPROVED");
                        filteredFeatures.Remove(featureToRemove);
                        featureRemoved = true;
                        featureIterationBaseline = testResult;


                        if (testResult.Validation > highestValidation)
                        {
                            highestValidation = testResult.Validation;
                        }
                        if (testResult.Test > highestTest)
                        {
                            highestTest = testResult.Test;
                        }
                        if (testResult.Average > highestAverage)
                        {
                            highestAverage = testResult.Average;
                        }
                        Debug.WriteLine($"");
                        break;  // Exit the loop and restart as a feature has been removed
                    }
                    else
                    {
                        Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE NOT IMPROVED");
                        Debug.WriteLine($"");
                    }


                }
            }




            //string filteredFeaturesToTestStr = "EuropeanHandicapDrawProbability,EuropeanHandicapAwayWinProbability,AsianHandicapHomeWinProbability,AsianHandicapAwayWinProbability,Team1GoalsConcededForm4,Team2GoalsConcededForm4,Team2SeasonAvgAwayGoalsConceded,Team2FormWeightedAwayGoals4,Team2FormWeightedAwayGoalsConceded4,Team1HomeCleanSheetForm4,Team11Xg,DnBSampleStdDevTeam2Odds,DnBTeam2OddsSpread,DnBMaxTeam2Odds,DnBAvgTeam1Odds,DnBAvgTeam2Odds,OneTwoMinTeam1Odds,OneTwoMaxDrawOdds,OneTwoAvgTeam1Odds,HGDCum,HGDCum,HGDCumTot,GDCumTotDiff,AGForm4,GWFormDiff,GWFormTotDiff,GWFormDiff,GWFormDiff4,PWFormDiff,PWFormDiff4,HPWForm,HPWFormTot,HPWFormTot4,APWFormTot,APWFormTot4,PWFormTotDiff,PWFormTotDiff4,AGWForm,AGWForm7,HGWForm,HGWFormTot,HGWFormTot7,HPWForm,HPWFormTot,HPWFormTot7,Team1GoalXg,Team2GoalXg,Team1AttackStrength,Team2DefenseStrength,Team1SeasonGoalXg,Team2SeasonGoalXg,Team2AttackStrength,Team1DefenseStrength"; ;
            // string filteredFeaturesToTestStr = string.Join(",", filteredFeatures);
              //var filteredFeaturesTest = new List<string>(filteredFeatures.Split(','));

             List<string> addedFeaturesList = filteredFeatures.ToList();

                   foreach (var featureToAdd in allStoredProcedureFieldNames.Where(p => !filteredFeatures.Any(p2 => p2 == p)).ToList())
                    {

                    BestFeatureTestBestResults testResult = new BestFeatureTestBestResults();
                    List<string> featuresToTestList = new List<string>();

                    featuresToTestList.Add(featureToAdd);
                    featuresToTestList.AddRange(modelFeatures);

                    Debug.WriteLine($"Added: {featureToAdd}");

                    string featuresToTestStr = string.Join(",", featuresToTestList);

                    testResult = await TestBestFeatures(allFeaturesToTestRows, labelName, featuresToTestStr, testSeason, seasonToIgnore, workingDirectory, minSaveScore, trainTime, (featuresToTestList.Count()), trainerId, mainSeed, seed, noSeedsToTest); //1718
   
 

                if (testResult.Train == featureIterationBaseline.Train && testResult.Validation == featureIterationBaseline.Validation && testResult.Test == featureIterationBaseline.Test && testResult.Average == featureIterationBaseline.Average)
                {
                    Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} NO CHANGE");
                    Debug.WriteLine($"");
                }
                // else if (testResult.Validation >= featureIterationBaseline.Validation && testResult.Test >= featureIterationBaseline.Test && testResult.Average >= featureIterationBaseline.Average)
                else if (((testResult.Validation >= highestValidation && testResult.Validation >= baseline.Validation) || (testResult.Test >= highestTest && testResult.Test >= baseline.Test)) && testResult.Average >= featureIterationBaseline.Average)
                {
                    Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE IMPROVED");
                    addedFeaturesList.Add(featureToAdd);
                    featureRemoved = true;
                    featureIterationBaseline = testResult;


                    if (testResult.Validation > highestValidation)
                    {
                        highestValidation = testResult.Validation;
                    }
                    if (testResult.Test > highestTest)
                    {
                        highestTest = testResult.Test;
                    }
                    if (testResult.Average > highestAverage)
                    {
                        highestAverage = testResult.Average;
                    }
                    Debug.WriteLine($"");
                   /// break;  // Exit the loop and restart as a feature has been removed
                }
                else
                {
                    Debug.WriteLine($"Average: {testResult.Average} - {testResult.WeightedScore} SCORE NOT IMPROVED");
                    Debug.WriteLine($"");
                }
            }

            var derp = addedFeaturesList;


            Random random = new Random();

            //for (int i = 0; i < 1; i++)
            //{


            //testSeason = GetBestTestSeason(allFeaturesToTestRows, featuresToTestBaselineStr, workingDirectory, labelName, 10, seasonToIgnore, 8, i);


            List<string> allStoredprocedureFeatures = new List<string>();
                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
                {
                    //if (prop.Name != "FullTimeResult" && prop.Name != "SeasonId" && prop.Name != "LeagueId" && !bestFeatures.Contains(prop.Name))
                    //{
                    //    allStoredprocedureFeatures.Add(prop.Name);
                    //}

                    if (prop.Name != "GoalScore" && prop.Name != "SeasonId" && prop.Name != "LeagueId" && !modelFeatures.Contains(prop.Name))
                    {
                        allStoredprocedureFeatures.Add(prop.Name);
                    }
                }

                  var currentBestScoreAsync = await TestBestFeatures(allFeaturesToTestRows, labelName, string.Join(",", modelFeatures), "1819", seasonToIgnore, workingDirectory, minSaveScore, 10, (modelFeatures.Count() + 1), trainerId, 0, seed, noSeedsToTest); //1718
                  var currentBestScore = currentBestScoreAsync.WeightedScore;



                //List<Tuple<int, int>> bestSeeds = null;
                //var bestSeedsAsync = await GetBestSeeds(allFeaturesToTestRows, labelName, $"{string.Join(",", bestFeatures)}", testSeason, seasonToIgnore, workingDirectory, trainTime,
                //                                    (bestFeatures.Count()), trainerId, 5, 50, 0.11);
                //bestSeeds = bestSeedsAsync;

               
                allStoredprocedureFeatures = allStoredprocedureFeatures.Distinct().OrderBy(_ => random.Next()).ToList();
                //double currentBestScore = 0.0;
                double currentBestAverage = 0.0;




            //    foreach (var feature in allStoredprocedureFeatures.Distinct().ToList())
            //    {
            //        BestFeatureTestBestResults bestResult = new BestFeatureTestBestResults();

            //        var featuresToTest = $"{string.Join(",", modelFeatures)},{feature}";

            //        Debug.WriteLine($"Testing Feature: {feature}");

            //        //testSeason = GetBestTestSeason(allFeaturesToTestRows, featuresToTest, workingDirectory, labelName, 10, seasonToIgnore, 8, i);
            //        var bestResultAsync = await TestBestFeatures(allFeaturesToTestRows, labelName, featuresToTest, "1819", seasonToIgnore, workingDirectory, minSaveScore, trainTime, (modelFeatures.Count() + 1), trainerId, i, noSeedsToTest); //1718
            //        bestResult = bestResultAsync;

            //        //var bestResultAsync = await GetBestFeaturesWithBestSeeds(allFeaturesToTestRows, labelName, featuresToTest, testSeason,  seasonToIgnore, workingDirectory, minSaveScore, trainTime,  (bestFeatures.Count() + 1), trainerId, bestSeeds);
            //        //bestResult = bestResultAsync;

            //        double result = bestResult.WeightedScore - currentBestScore;
            //        double resultAvg = bestResult.Average - currentBestAverage;

            //        //if (bestResult.WeightedScore >= currentBestScore && bestResult.Train < 0.17
            //            //&& bestResult.Average >= currentBestAverage
            //          //  )
            //        if (bestResult.ModelSaved)
            //        {
            //            currentBestScore = bestResult.WeightedScore;
            //            currentBestAverage = bestResult.Average;
            //           // modelFeatures.Add(feature);

            //            Debug.WriteLine($"Average: {bestResult.Average} - {result} Increase {feature} Added");
            //        }
            //        else
            //        {
            //            Debug.WriteLine($"Average: {bestResult.Average} - {result} Decrease {feature} Ignored");
            //        }

            //        Debug.WriteLine($"");
            //    }

            //    var finalFeatures = string.Join(",", modelFeatures);
            //    Debug.WriteLine($"Final Features: {finalFeatures}");
            //}

            // string featuresToTestStr = string.Join(",", featuresToTestList);

            //Debug.WriteLine($"Adding: { string.Join(",", selectedFeatures)} ({selectedFeatures.Count()})");
            // int numberOfFeaturesToSelect = random.Next(1, 1);
            //List<string> selectedFeatures = bestFeatures.Except(coreFeatures).OrderBy(_ => random.Next()).Take(numberOfFeaturesToSelect).ToList();


            List<BestFeatureTestBestResults> bestfeaturesTestResults = new List<BestFeatureTestBestResults>();


            //foreach (int pfiTrainerId in pfiTrainerIds)
            //{
            //    PFITest pfiTest = new PFITest();
               

            //    try
            //    {

            //        int randomSeed = new Random().Next(0, 10000);

            //        pfiTest = PFITest(allFeaturesToTestRows, pfiTrainerId, workingDirectory, labelName, pfiIterations, randomSeed);

            //        //List<dynamic> firstpassFeatures = FilterDynamicList(allFeaturesToTestRows, pfiTestOne.BestFeatures, "FullTimeResult");
            //        //PFITest secondPass = PFITest(firstpassFeatures, pfiTrainerId, workingDirectory, labelName, pfiIterations);


            //        //List<dynamic> secondpassFeatures = FilterDynamicList(allFeaturesToTestRows, secondPass.BestFeatures, "FullTimeResult");
            //        //PFITest thirdPass = PFITest(secondpassFeatures, pfiTrainerId, workingDirectory, labelName, pfiIterations);

            //        //List<dynamic> thirdpassFeatures = FilterDynamicList(allFeaturesToTestRows, thirdPass.BestFeatures, "FullTimeResult");
            //        //pfiTest = PFITest(thirdpassFeatures, pfiTrainerId, workingDirectory, labelName, pfiIterations);


            //        if (pfiTest.BestFeatures.Contains("AverageAsianHandicap"))
            //        {
            //            pfiTest.BestFeatures = string.Join(",", new[] { "AverageAsianHandicap" }
            //                .Concat(pfiTest.BestFeatures.Split(',').Where(e => e != "AverageAsianHandicap")));
            //        }
            //        else
            //        {
            //            pfiTest.BestFeatures = "AverageAsianHandicap," + pfiTest.BestFeatures;
            //        }


                


            //        testSeason = GetBestTestSeason(allFeaturesToTestRows, pfiTest.BestFeatures, workingDirectory, labelName, 10, seasonToIgnore, 8, randomSeed);

                  

            //            //int bestfeature = GetPFITopFeature(allFeaturesToTestRows, labelName, pfiTest.BestFeatures, testSeason, seasonToIgnore, workingDirectory, 10, 8, randomSeed);

            //            foreach (var trainer in trainerIds)
            //            {
            //                try
            //                {
            //                BestFeatureTestBestResults bestResult = new BestFeatureTestBestResults();

            //                     bestResult = await TestBestFeatures(allFeaturesToTestRows, labelName, pfiTest.BestFeatures, testSeason, seasonToIgnore,
            //                                workingDirectory, minSaveScore, 30, 20, trainer, randomSeed, seed, noSeedsToTest);

            //                    bestResult.PfiTrainer = pfiTrainerId;

            //                    bestfeaturesTestResults.Add(bestResult);
            //                }
            //                catch (Exception ex)
            //                {
            //                    var err = ex;
            //                }
            //            }

            //            QualityControlTest test = new QualityControlTest();
            //            test.PFITest = pfiTest;
            //            test.Top5Results = bestfeaturesTestResults.OrderByDescending(x => x.Average).Take(5).ToList();

            //            //qualityControlTestResults.Add(test);
                    

            //    }
            //    catch (Exception ex)
            //    {
            //        var errro = ex;
            //    }
            //}

            //var derp = qualityControlTestResults;

          // List<QualityControlTest> bestQualityControlTests = qualityControlTestResults.OrderByDescending(qcTest => qcTest.Top5Results.Max(result => result.Average)).ToList();

            //GenerateInsertSQLAndSaveToFile(bestQualityControlTests.Select(x => x.PFITest).ToList(), @$"D:\FootballScorePrediction\QualityControl\{workingDirectory}\insertquery.txt");

            return true;
        }


        //List<string> bestFeaturesForResult = new List<string> { /// do not delete good result features
        //    "AverageAsianHandicap"
        //    ,"AverageEuropeanHandicap",
        //    //"Team1GoalsScoredForm4",
        //    //"HeadToHeadTeam2AvgAwayGoalsScored",
        //    //"OneTwoPopulationStdDevTeam2Odds",
        //    "RankDiff",
        //    "GCumDiff",
        //    "HeadToHeadTeam2AvgGoalsScored", //55%
        //   // "HPWFormTot"
        //};







        public Task<BestFeatureTestBestResults> GetBestFeaturesWithBestSeeds(List<dynamic> allFeaturesToTestRows, string labelName, string bestFeatures, string testSeason,
                                                  string ignoreSeason, string workingDirectory, double minSaveScore, int trainTime,
                                                  int noFeaturesToTrainWith, int trainerId, List<Tuple<int, int>> seedsToTest)
        {

            List<BestFeatureTestBestResults> bestresults = new List<BestFeatureTestBestResults>();

            string directoryName = @$"D:\FootballScorePrediction\QualityControl\{workingDirectory}";
            Directory.CreateDirectory(directoryName);
            string randomCsvFileName = @$"{directoryName}\{Guid.NewGuid().ToString()}";

            allFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

            List<dynamic> trainFeaturesToTestRows = allFeaturesToTestRows.Where(x => !(x.SeasonId == testSeason) && !(x.SeasonId == ignoreSeason)).ToList();
            List<dynamic> testFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId == testSeason).ToList();


            List<string> allStoredprocedureFeatures = new List<string>();
            foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
            {
                allStoredprocedureFeatures.Add(prop.Name);
            }

            var featuresToTest = bestFeatures.Split(",").Take(noFeaturesToTrainWith).ToList();


            //convert dynamic list to json
            JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
            var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);
            var testDataJson = System.Text.Json.JsonSerializer.Serialize(testFeaturesToTestRows, _options);

            var experimentSettings = new MulticlassExperimentSettings();
            experimentSettings.MaxExperimentTimeInSeconds = (uint)trainTime;

            uint numberOfCVFolds = 4;
            experimentSettings.CacheDirectoryName = null;
            experimentSettings.Trainers.Clear();
            experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(trainerId));
            experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;
            experimentSettings.CacheBeforeTrainer = CacheBeforeTrainer.On;

            MLContext mlContext = new MLContext(seed: 0);

            //remove  features that were not selected in the PFI Test 
            DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
            var trainColumnsToRemove = bestPFIResultsTrainTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
            DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;

            DataTable bestPFIResultsTestTable = JsonConvert.DeserializeObject<DataTable>(testDataJson);
            var testColumnsToRemove = bestPFIResultsTestTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
            DataColumnCollection testColumns = bestPFIResultsTestTable.Columns;

            //create train data csv
            foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != labelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
            string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
            File.WriteAllText(@$"{randomCsvFileName}-train.csv", trainDataCsv);

            //create test data csv
            foreach (var col in testColumnsToRemove) { if (testColumns.Contains(col) && col != labelName) { bestPFIResultsTestTable.Columns.Remove(col); } }
            string testDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTestTable, char.Parse(","));
            File.WriteAllText(@$"{randomCsvFileName}-test.csv", testDataCsv);


            var inference = mlContext.Auto().InferColumns(@$"{randomCsvFileName}-train.csv", labelColumnName: labelName, separatorChar: ',', groupColumns: false);


            var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

            IDataView trainDataView = loader.Load(@$"{randomCsvFileName}-train.csv");
            IDataView testDataView = loader.Load(@$"{randomCsvFileName}-test.csv");

            Dictionary<int, List<Tuple<int, int>>> groupedSeeds = new Dictionary<int, List<Tuple<int, int>>>();

            foreach (Tuple<int, int> seedToTest in seedsToTest)
            {
                int mainSeed = seedToTest.Item1;
                int seed = seedToTest.Item2;

                if (!groupedSeeds.ContainsKey(mainSeed))
                {
                    groupedSeeds[mainSeed] = new List<Tuple<int, int>>();
                }

                groupedSeeds[mainSeed].Add(seedToTest);
            }



            foreach (var seedGroup in groupedSeeds)
            {
                int mainSeed = seedGroup.Key;
                var seedsToTestForMainSeed = seedGroup.Value;
                var noSeedsToTest = seedGroup.Value.Count();

            MLContext mlSeedContext = new MLContext(seed: mainSeed);

            CancellationToken cancelToken = new CancellationToken();

            List<PFIJobSavedModel> mainSeedSavedModels = new List<PFIJobSavedModel>();

            CountdownEvent countdown = new CountdownEvent(noSeedsToTest);


            Parallel.ForEach(seedsToTestForMainSeed, new ParallelOptions { MaxDegreeOfParallelism = 5, CancellationToken = cancelToken }, (seedToTest) =>
            {
                List<List<double>> existingSeedSaves = new List<List<double>>();
                BestFeatureTestBestResults results = new BestFeatureTestBestResults();

                int seed = seedToTest.Item2; // Get the seed from the tuple

                try
                {
                    var seededTrainData = mlSeedContext.Data.ShuffleRows(trainDataView, seed: seed, shuffleSource: false);
                    var seededTestData = mlSeedContext.Data.ShuffleRows(testDataView, seed: seed, shuffleSource: false);


                    CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlSeedContext.Auto()
                    .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: seededTrainData, numberOfCVFolds, labelName);

                    CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;

                    IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTrainData);
                    IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTestData);

                    MulticlassClassificationMetrics trainMetrics = mlSeedContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: labelName);
                    MulticlassClassificationMetrics testMetrics = mlSeedContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: labelName);

                    double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy + testMetrics.MacroAccuracy + trainMetrics.MacroAccuracy) / 3.0;

                    double median = GetMedian(new double[] { bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy, trainMetrics.MacroAccuracy });

                    var unixTimeSeconds = new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();

                    bool saveModel = (trainMetrics.MacroAccuracy >= minSaveScore && bestRun.Results.First().ValidationMetrics.MacroAccuracy >= minSaveScore && testMetrics.MacroAccuracy >= minSaveScore);

                    var seedResult = new List<double> { average, trainMetrics.MacroAccuracy, bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy };
                    bool exists = existingSeedSaves.Any(b => b.OrderBy(x => x).SequenceEqual(seedResult.OrderBy(x => x)));


                    var validationScore = bestRun.Results.First().ValidationMetrics.MacroAccuracy;
                    var trainScore = trainMetrics.MacroAccuracy;
                    var testScore = testMetrics.MacroAccuracy;

                    //calculate composite weight
                    var weight = 0.75;
                    double weightedAverage = (2 * validationScore + trainScore + 2 * testScore) / 5;
                    double stdDev = Math.Sqrt(((Math.Pow(validationScore - weightedAverage, 2) + Math.Pow(trainScore - weightedAverage, 2) + Math.Pow(testScore - weightedAverage, 2)) / 3));
                    double compositeWeightedScore = weight * weightedAverage - (1 - weight) * stdDev;




                    var output = $"Main Seed: {mainSeed} - Seed: {seed} Overall Avg: {average} - Median: {median} - Train: {trainMetrics.MacroAccuracy} - Validation: {bestRun.Results.First().ValidationMetrics.MacroAccuracy} - Test: {testMetrics.MacroAccuracy}";
                    if (saveModel) { output += "- Model Saved"; results.ModelSaved = true; }
                    System.Diagnostics.Debug.WriteLine(output);


                    results.MainSeed = mainSeed;
                    results.Seed = seed;
                    results.Average = average;
                    results.Train = trainMetrics.MacroAccuracy;
                    results.Validation = bestRun.Results.First().ValidationMetrics.MacroAccuracy;
                    results.Test = testMetrics.MacroAccuracy;
                    results.Trainer = trainerId;
                    results.WeightedScore = compositeWeightedScore;

                    bestresults.Add(results);


                    if (!exists)
                    {
                        existingSeedSaves.Add(seedResult);
                    }
                    else
                    {
                        if (saveModel)
                        {
                            saveModel = false;
                        }
                    }

                    if (saveModel)
                    {

                        try
                        {
                            PFIJobSavedModel model = new PFIJobSavedModel
                            {
                                OverallAccuracy = Math.Round(average, 4),
                                OverallMedianAccuracy = Math.Round(median, 4),
                                TrainAccuracy = Math.Round(trainMetrics.MacroAccuracy, 4),
                                ValidationAccuracy = Math.Round(bestRun.Results.First().ValidationMetrics.MacroAccuracy, 4),
                                TestAccuracy = Math.Round(testMetrics.MacroAccuracy, 4),
                                MainSeed = mainSeed,
                                Seed = seed
                            };
                            model.ModelName = $"{labelName}-SeedTest-Average{model.OverallAccuracy} -Train-{model.TrainAccuracy}-Validation{model.ValidationAccuracy}-Test{model.TestAccuracy}-Excluded{testSeason}-TrainingTime{trainTime}-Main-seed{mainSeed}-seed{seed}-{unixTimeSeconds}.zip";
                            model.ModelPath = $"{directoryName}\\{ model.ModelName}";


                            if (!File.Exists(model.ModelPath))
                            {
                                using (FileStream fs = File.Create(model.ModelPath)) mlSeedContext.Model.Save(bestRun.Results.First().Model, trainDataView.Schema, fs);
                                using (var stream = new MemoryStream())
                                {
                                    mlSeedContext.Model.Save(bestRun.Results.First().Model, trainDataView.Schema, stream);
                                    model.Model = stream.ToArray();
                                }

                                mainSeedSavedModels.Add(model);
                            }
                        }
                        catch (Exception ex)
                        {
                            var error = ex;
                            File.Delete($"{randomCsvFileName}-train.csv");
                            File.Delete($"{randomCsvFileName}-test.csv");


                        }
                    }




                }
                catch (Exception ex)
                {
                    var overAllException = ex;
                }

                countdown.Signal();

            });


            countdown.Wait();

            System.Diagnostics.Debug.WriteLine("");
            mainSeedSavedModels.Clear();


             }

            var anyModelSaved = bestresults.Any(x => x.ModelSaved);
            var bestResult = bestresults.OrderByDescending(x => x.WeightedScore).FirstOrDefault();
            bestResult.ModelSaved = anyModelSaved;
            bestResult.Average = bestresults.Select(x => x.Average).Average();

            File.Delete($"{randomCsvFileName}-train.csv");
            File.Delete($"{randomCsvFileName}-test.csv");

            return Task.FromResult(bestResult);
        }






        public int GetPFITopFeature(List<dynamic> allFeaturesToTestRows, string labelName, string bestFeatures, string testSeason, string ignoreSeason, string workingDirectory, int trainTime, int trainerId, int mainSeed)
        {
            List<BestFeatureTestBestResults> bestresults = new List<BestFeatureTestBestResults>();

            string directoryName = @$"D:\FootballScorePrediction\QualityControl\{workingDirectory}";
            Directory.CreateDirectory(directoryName);
           

            allFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there


            var bestPFIFeaturesToTest = bestFeatures.Split(",").ToList();




            List<dynamic> trainFeaturesToTestRows = allFeaturesToTestRows.Where(x => !(x.SeasonId == testSeason) && !(x.SeasonId == ignoreSeason)).ToList();
            List<dynamic> testFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId == testSeason).ToList();

            List<string> allStoredprocedureFeatures = new List<string>();

            foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
            {
                allStoredprocedureFeatures.Add(prop.Name);
            }

            List<string> featuresNotInPFIresults = allStoredprocedureFeatures.Except(bestFeatures.Split(",")).ToList();

            //convert dynamic list to json
            JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
            var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);
            var testDataJson = System.Text.Json.JsonSerializer.Serialize(testFeaturesToTestRows, _options);


            var results = new List<PFITopFeatureTestingResultDto>();

            int firstFeatureToTest = 1; //change this back to lower
            int lastFeatureToTest = 15;

  

            Tuple<int, double, double, double, double> topTestFeature = Tuple.Create(0, 0.00, 0.00, 0.00, 0.00);

            int featureTestSinceLastTopFeature = 0;
            var mlContext = new MLContext(seed: mainSeed);

            for (int i = firstFeatureToTest; i <= lastFeatureToTest; i++) //need to calculate percentage
           { 
                string randomCsvFileName = @$"{directoryName}\{Guid.NewGuid().ToString()}";

              

                var experimentSettings = new MulticlassExperimentSettings();

                int noFeaturesToRemove = bestPFIFeaturesToTest.Count() - i;
                var featuresToRemove = bestPFIFeaturesToTest.Skip(Math.Max(0, bestPFIFeaturesToTest.Count() - noFeaturesToRemove)).ToList();

                //remove  features that were not selected in the PFI Test 
                DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
                var trainColumnsToRemove = bestPFIResultsTrainTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(bestFeatures.Split(",")).ToList();
                trainColumnsToRemove.AddRange(featuresToRemove);
                DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;

                DataTable bestPFIResultsTestTable = JsonConvert.DeserializeObject<DataTable>(testDataJson);
                var testColumnsToRemove = bestPFIResultsTestTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(bestFeatures.Split(",")).ToList();
                testColumnsToRemove.AddRange(featuresToRemove);
                DataColumnCollection testColumns = bestPFIResultsTestTable.Columns;

                //create train data csv
                foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != labelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
                string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
                File.WriteAllText($"{randomCsvFileName}-train.csv", trainDataCsv);

                //create test data csv
                foreach (var col in testColumnsToRemove) { if (testColumns.Contains(col) && col != labelName) { bestPFIResultsTestTable.Columns.Remove(col); } }
                string testDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTestTable, char.Parse(","));
                File.WriteAllText($"{randomCsvFileName}-test.csv", testDataCsv);


                var inference = mlContext.Auto().InferColumns($"{randomCsvFileName}-train.csv", labelColumnName: labelName, separatorChar: ',', groupColumns: false);
                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                IDataView trainDataView = loader.Load($"{randomCsvFileName}-train.csv");
                IDataView testDataView = loader.Load($"{randomCsvFileName}-test.csv");

                var currentFeature = bestPFIFeaturesToTest[i - 1];

                // int secondsToTest = 60;
                experimentSettings.MaxExperimentTimeInSeconds = (uint)trainTime;                                                                             // int secondsToTest = 45; //calculate ratio of 100 features = eg 10 seconds training



                uint cvFoldNo = 4;

                experimentSettings.CacheDirectoryName = null; //save models to this directory
                experimentSettings.Trainers.Clear();
                experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(trainerId));
                experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;
                experimentSettings.CacheBeforeTrainer = CacheBeforeTrainer.On;

                List<double> overAllAccuracy = new List<double>();
                List<double> validationAccuracy = new List<double>();
                List<double> trainAccuracy = new List<double>();
                List<double> testAccuracy = new List<double>();


                CountdownEvent countdown = new CountdownEvent(6);

                Parallel.For(0, 6, new ParallelOptions { MaxDegreeOfParallelism = 5}, seed =>
                {
 

                    try
                    {
                        Stopwatch stopwatch = new Stopwatch();
                        stopwatch.Restart();

                        var shuffledTrainData = mlContext.Data.ShuffleRows(trainDataView, seed: seed, shuffleSource: false);
                        var shuffledTestData = mlContext.Data.ShuffleRows(testDataView, seed: seed, shuffleSource: false);

                        // Perform the AutoML experiment synchronously
                        CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlContext.Auto()
                        .CreateMulticlassClassificationExperiment(experimentSettings)
                        .Execute(trainData: shuffledTrainData, numberOfCVFolds: cvFoldNo, labelColumnName: labelName);

                        CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;

                        IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(shuffledTrainData);
                        IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(shuffledTestData);

                        MulticlassClassificationMetrics trainMetrics = mlContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: labelName);
                        MulticlassClassificationMetrics testMetrics = mlContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: labelName);

                        double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy
                       + testMetrics.MacroAccuracy
                       + trainMetrics.MacroAccuracy) / 3.0;

                        overAllAccuracy.Add(average);
                        validationAccuracy.Add(bestRun.Results.First().ValidationMetrics.MacroAccuracy);
                        trainAccuracy.Add(trainMetrics.MacroAccuracy);
                        testAccuracy.Add(testMetrics.MacroAccuracy);


                        stopwatch.Stop();
                        var output = $"{seed} - Time: {trainTime} Ran: {stopwatch.ElapsedMilliseconds} - Validation: {bestRun.Results.First().ValidationMetrics.MacroAccuracy} Train: {trainMetrics.MacroAccuracy} Test: {testMetrics.MacroAccuracy} ";

                        var validationScore = bestRun.Results.First().ValidationMetrics.MacroAccuracy;
                        var trainScore = trainMetrics.MacroAccuracy;
                        var testScore = testMetrics.MacroAccuracy;
                        var weight = 0.75;

                        //calculate composite weight

                        double weightedAverage = (2 * validationScore + trainScore + 2 * testScore) / 5;
                        double stdDev = Math.Sqrt(((Math.Pow(validationScore - weightedAverage, 2) + Math.Pow(trainScore - weightedAverage, 2) + Math.Pow(testScore - weightedAverage, 2)) / 3));
                        double compositeWeightedScore = weight * weightedAverage - (1 - weight) * stdDev;


                        if (compositeWeightedScore > topTestFeature.Item5)
                        {
                            topTestFeature = Tuple.Create(i - 1, bestRun.Results.First().ValidationMetrics.MacroAccuracy, trainMetrics.MacroAccuracy, testMetrics.MacroAccuracy, compositeWeightedScore);
                            output += "* Top Feature *";
                            featureTestSinceLastTopFeature = 0;
                        }

                      
                        System.Diagnostics.Debug.WriteLine(output);
                        // Indicate that this iteration has completed its work


                    }
                    catch (Exception ex)
                    {
                        //add logging here to identify if error occured likely test returnede no model
                        var exception = ex;
                        countdown.Signal();

                    }


                    countdown.Signal();

                });
                countdown.Wait();



                featureTestSinceLastTopFeature++;

                PFITopFeatureTestingResultDto featureTestingResult = new PFITopFeatureTestingResultDto();
                featureTestingResult.OverallAverageAverage = overAllAccuracy.Average();
                featureTestingResult.OverallMedian = overAllAccuracy.OrderBy(item => item).Skip((overAllAccuracy.Count - 1) / 2).Take(2 - overAllAccuracy.Count % 2).Average();
                featureTestingResult.OverallMode = overAllAccuracy.GroupBy(v => v).OrderByDescending(g => g.Count()).First().Key;

                featureTestingResult.ValidationAverageAverage = validationAccuracy.Average();
                featureTestingResult.ValidationMedian = validationAccuracy.OrderBy(item => item).Skip((validationAccuracy.Count - 1) / 2).Take(2 - validationAccuracy.Count % 2).Average();
                featureTestingResult.ValidationMode = validationAccuracy.GroupBy(v => v).OrderByDescending(g => g.Count()).First().Key;

                featureTestingResult.TrainAverageAverage = trainAccuracy.Average();
                featureTestingResult.TrainMedian = trainAccuracy.OrderBy(item => item).Skip((trainAccuracy.Count - 1) / 2).Take(2 - trainAccuracy.Count % 2).Average();
                featureTestingResult.TrainMode = trainAccuracy.GroupBy(v => v).OrderByDescending(g => g.Count()).First().Key;

                featureTestingResult.TestAverageAverage = testAccuracy.Average();
                featureTestingResult.TestMedian = testAccuracy.OrderBy(item => item).Skip((testAccuracy.Count - 1) / 2).Take(2 - testAccuracy.Count % 2).Average();
                featureTestingResult.TestMode = testAccuracy.GroupBy(v => v).OrderByDescending(g => g.Count()).First().Key;

                featureTestingResult.Position = i;
                featureTestingResult.FeatureName = currentFeature;
                var outputFin = $"{currentFeature}-{i}, {featureTestingResult.OverallAverageAverage}";
                System.Diagnostics.Debug.WriteLine(outputFin);



                results.Add(featureTestingResult);


              
                File.Delete($"{randomCsvFileName}-train.csv");
                File.Delete($"{randomCsvFileName}-test.csv");

            }



            var highestFeature = results.OrderByDescending(x => x.OverallAverageAverage).First();

            int peakFeaturePosition = topTestFeature.Item1;


            return peakFeaturePosition + 1;

        }


        public Task<List<Tuple<int, int>>> GetBestSeeds(List<dynamic> allFeaturesToTestRows, string labelName, string bestFeatures, string testSeason,
                                                    string ignoreSeason, string workingDirectory, int trainTime,
                                                    int noFeaturesToTrainWith, int trainerId, int noMainSeedsToTest, int noSeedsToTest, double minSaveScore)
        {

            List<Tuple<int, int>> bestSeeds = new List<Tuple<int, int>>();

            string directoryName = @$"D:\FootballScorePrediction\QualityControl\{workingDirectory}";
            Directory.CreateDirectory(directoryName);
            string randomCsvFileName = @$"{directoryName}\{Guid.NewGuid().ToString()}";

            allFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

            List<dynamic> trainFeaturesToTestRows = allFeaturesToTestRows.Where(x => !(x.SeasonId == testSeason) && !(x.SeasonId == ignoreSeason)).ToList();
            List<dynamic> testFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId == testSeason).ToList();


            List<string> allStoredprocedureFeatures = new List<string>();
            foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
            {
                allStoredprocedureFeatures.Add(prop.Name);
            }

            var featuresToTest = bestFeatures.Split(",").Take(noFeaturesToTrainWith).ToList();


            //convert dynamic list to json
            JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
            var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);
            var testDataJson = System.Text.Json.JsonSerializer.Serialize(testFeaturesToTestRows, _options);

            var experimentSettings = new MulticlassExperimentSettings();
            experimentSettings.MaxExperimentTimeInSeconds = (uint)trainTime;

            uint numberOfCVFolds = 4;
            experimentSettings.CacheDirectoryName = null;
            experimentSettings.Trainers.Clear();
            experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(trainerId));
            experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;
            experimentSettings.CacheBeforeTrainer = CacheBeforeTrainer.On;

            MLContext mlContext = new MLContext(seed: 0);

            //remove  features that were not selected in the PFI Test 
            DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
            var trainColumnsToRemove = bestPFIResultsTrainTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
            DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;

            DataTable bestPFIResultsTestTable = JsonConvert.DeserializeObject<DataTable>(testDataJson);
            var testColumnsToRemove = bestPFIResultsTestTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
            DataColumnCollection testColumns = bestPFIResultsTestTable.Columns;

            //create train data csv
            foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != labelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
            string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
            File.WriteAllText(@$"{randomCsvFileName}-train.csv", trainDataCsv);

            //create test data csv
            foreach (var col in testColumnsToRemove) { if (testColumns.Contains(col) && col != labelName) { bestPFIResultsTestTable.Columns.Remove(col); } }
            string testDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTestTable, char.Parse(","));
            File.WriteAllText(@$"{randomCsvFileName}-test.csv", testDataCsv);


            var inference = mlContext.Auto().InferColumns(@$"{randomCsvFileName}-train.csv", labelColumnName: labelName, separatorChar: ',', groupColumns: false);


            var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

            IDataView trainDataView = loader.Load(@$"{randomCsvFileName}-train.csv");
            IDataView testDataView = loader.Load(@$"{randomCsvFileName}-test.csv");

            HashSet<int> processedMainSeeds = new HashSet<int>(); // Create a collection to track processed mainSeed values

            for (int mainSeed = 0; mainSeed < noMainSeedsToTest; mainSeed++)
            {
                if (processedMainSeeds.Contains(mainSeed))
                    continue; // Skip processing if mainSeed has already been processed

                MLContext mlSeedContext = new MLContext(seed: mainSeed);

            CancellationToken cancelToken = new CancellationToken();

            List<PFIJobSavedModel> mainSeedSavedModels = new List<PFIJobSavedModel>();

            CountdownEvent countdown = new CountdownEvent(noSeedsToTest);


                List<int> numbersList = Enumerable.Range(0, noSeedsToTest).ToList();

                Parallel.ForEach(numbersList, new ParallelOptions { MaxDegreeOfParallelism = 5, CancellationToken = cancelToken }, (seed) =>
            {
                List<List<double>> existingSeedSaves = new List<List<double>>();
                BestFeatureTestBestResults results = new BestFeatureTestBestResults();

                try
                {
           

                        var seededTrainData = mlSeedContext.Data.ShuffleRows(trainDataView, seed: seed, shuffleSource: false);
                        var seededTestData = mlSeedContext.Data.ShuffleRows(testDataView, seed: seed, shuffleSource: false);


                        CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlSeedContext.Auto()
                        .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: seededTrainData, numberOfCVFolds, labelName);

                        CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;

                        IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTrainData);
                        IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTestData);

                        MulticlassClassificationMetrics trainMetrics = mlSeedContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: labelName);
                        MulticlassClassificationMetrics testMetrics = mlSeedContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: labelName);

                        double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy + testMetrics.MacroAccuracy + trainMetrics.MacroAccuracy) / 3.0;

                        double median = GetMedian(new double[] { bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy, trainMetrics.MacroAccuracy });

                        var unixTimeSeconds = new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();



                        bool saveSeed = (trainMetrics.MacroAccuracy >= minSaveScore && bestRun.Results.First().ValidationMetrics.MacroAccuracy >= minSaveScore && testMetrics.MacroAccuracy >= minSaveScore);

                        var seedResult = new List<double> { average, trainMetrics.MacroAccuracy, bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy };
                        bool exists = existingSeedSaves.Any(b => b.OrderBy(x => x).SequenceEqual(seedResult.OrderBy(x => x)));


                        var validationScore = bestRun.Results.First().ValidationMetrics.MacroAccuracy;
                        var trainScore = trainMetrics.MacroAccuracy;
                        var testScore = testMetrics.MacroAccuracy;

                        //calculate composite weight
                        var weight = 0.75;
                        double weightedAverage = (2 * validationScore + trainScore + 2 * testScore) / 5;
                        double stdDev = Math.Sqrt(((Math.Pow(validationScore - weightedAverage, 2) + Math.Pow(trainScore - weightedAverage, 2) + Math.Pow(testScore - weightedAverage, 2)) / 3));
                        double compositeWeightedScore = weight * weightedAverage - (1 - weight) * stdDev;




                        var output = $"Main Seed: {mainSeed} - Seed: {seed} Overall Avg: {average} - Median: {median} - Train: {trainMetrics.MacroAccuracy} - Validation: {bestRun.Results.First().ValidationMetrics.MacroAccuracy} - Test: {testMetrics.MacroAccuracy}";
                        if (saveSeed)
                        {

                            output += "- Seed Saved"; results.ModelSaved = true;

                            Tuple<int, int> seedToSave = new Tuple<int, int>(mainSeed, seed);

                            bestSeeds.Add(seedToSave);

                        }

                        System.Diagnostics.Debug.WriteLine(output);


                        //File.Delete($"{randomCsvFileName}-train.csv");
                        //File.Delete($"{randomCsvFileName}-test.csv");

    
                }
                catch (Exception ex)
                {
                    var overAllException = ex;
                }

                countdown.Signal();

            });

                processedMainSeeds.Add(mainSeed);
                countdown.Wait();

            System.Diagnostics.Debug.WriteLine("");
            mainSeedSavedModels.Clear();

           
            }

            File.Delete($"{randomCsvFileName}-train.csv");
            File.Delete($"{randomCsvFileName}-test.csv");



            return Task.FromResult(bestSeeds);
        }


        public Task<BestFeatureTestBestResults> TestBestFeatures(List<dynamic> allFeaturesToTestRows, string labelName, string bestFeatures, string testSeason, 
                                                       string ignoreSeason, string workingDirectory, double minSaveScore, int trainTime, 
                                                       int noFeaturesToTrainWith, int trainerId, int mainSeed, int seed, int noSeedsToTest)
        {

        List<BestFeatureTestBestResults> bestresults = new List<BestFeatureTestBestResults>();

            string directoryName = @$"D:\FootballScorePrediction\QualityControl\{workingDirectory}";
            Directory.CreateDirectory(directoryName);
            string randomCsvFileName = @$"{directoryName}\{Guid.NewGuid().ToString()}";

            string csvpath = @$"{directoryName}\{randomCsvFileName}";

            allFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

                List<dynamic> trainFeaturesToTestRows = allFeaturesToTestRows.Where(x => !(x.SeasonId == testSeason) && !(x.SeasonId == ignoreSeason)).ToList();
                List<dynamic> testFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId == testSeason).ToList();


                List<string> allStoredprocedureFeatures = new List<string>();
                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
                {
                    allStoredprocedureFeatures.Add(prop.Name);
                }

               // var featuresToTest = bestFeatures.Split(",").Take(noFeaturesToTrainWith).ToList();
               var featuresToTest = bestFeatures.Split(",").ToList();


            //convert dynamic list to json
            JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
                var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);
                var testDataJson = System.Text.Json.JsonSerializer.Serialize(testFeaturesToTestRows, _options);

                var experimentSettings = new MulticlassExperimentSettings();
                experimentSettings.MaxExperimentTimeInSeconds = (uint)trainTime;

                uint numberOfCVFolds = 4;
                experimentSettings.CacheDirectoryName = null;
                experimentSettings.Trainers.Clear();
                experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(trainerId));
                experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;
                experimentSettings.CacheBeforeTrainer = CacheBeforeTrainer.On;

                MLContext mlContext = new MLContext(seed: mainSeed);
            //MLContext mlSeedContext = new MLContext(seed: mainSeed);

            //remove  features that were not selected in the PFI Test 
            DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
                var trainColumnsToRemove = bestPFIResultsTrainTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
                DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;

                DataTable bestPFIResultsTestTable = JsonConvert.DeserializeObject<DataTable>(testDataJson);
                var testColumnsToRemove = bestPFIResultsTestTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
                DataColumnCollection testColumns = bestPFIResultsTestTable.Columns;

                //create train data csv
                foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != labelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
                string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
                File.WriteAllText(@$"{randomCsvFileName}-train.csv", trainDataCsv);

                //create test data csv
                foreach (var col in testColumnsToRemove) { if (testColumns.Contains(col) && col != labelName) { bestPFIResultsTestTable.Columns.Remove(col); } }
                string testDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTestTable, char.Parse(","));
                File.WriteAllText(@$"{randomCsvFileName}-test.csv", testDataCsv);


                var inference = mlContext.Auto().InferColumns(@$"{randomCsvFileName}-train.csv", labelColumnName: labelName, separatorChar: ',', groupColumns: false);


                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                IDataView trainDataView = loader.Load(@$"{randomCsvFileName}-train.csv");
                IDataView testDataView = loader.Load(@$"{randomCsvFileName}-test.csv");


                //for (int mainSeed = 0; mainSeed < 2; mainSeed++)
                //{
                 

                   // CancellationToken cancelToken = new CancellationToken();

                    List<PFIJobSavedModel> mainSeedSavedModels = new List<PFIJobSavedModel>();

               // CountdownEvent countdown = new CountdownEvent(noSeedsToTest);
            HashSet<int> processedSeeds = new HashSet<int>(); // Create a collection to track processed mainSeed values

            //Parallel.For(0, noSeedsToTest, new ParallelOptions { MaxDegreeOfParallelism = 5, CancellationToken = cancelToken }, (seed) =>
            //{
               // if (!processedSeeds.Contains(seed))
                      //  {

                            List<List<double>> existingSeedSaves = new List<List<double>>();
                            BestFeatureTestBestResults results = new BestFeatureTestBestResults();

                            try
                            {



                                var seededTrainData = mlContext.Data.ShuffleRows(trainDataView, seed: seed, shuffleSource: false); //change 4 back to seed
                                var seededTestData = mlContext.Data.ShuffleRows(testDataView, seed: seed, shuffleSource: false);//change 4 back to seed


                                CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlContext.Auto()
                                .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: seededTrainData, numberOfCVFolds, labelName);

                                CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;

                                IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTrainData);
                                IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTestData);

                                MulticlassClassificationMetrics trainMetrics = mlContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: labelName);
                                MulticlassClassificationMetrics testMetrics = mlContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: labelName);

                                double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy + testMetrics.MacroAccuracy + trainMetrics.MacroAccuracy) / 3.0;

                                double median = GetMedian(new double[] { bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy, trainMetrics.MacroAccuracy });

                                var unixTimeSeconds = new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();

                                // var minimumSaveScore = ((double)minSaveScore / 100.00) * 96.5;

                                bool saveModel = (trainMetrics.MacroAccuracy >= minSaveScore && bestRun.Results.First().ValidationMetrics.MacroAccuracy >= minSaveScore && testMetrics.MacroAccuracy >= minSaveScore);

                                var seedResult = new List<double> { average, trainMetrics.MacroAccuracy, bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy };
                                bool exists = existingSeedSaves.Any(b => b.OrderBy(x => x).SequenceEqual(seedResult.OrderBy(x => x)));


                                var validationScore = bestRun.Results.First().ValidationMetrics.MacroAccuracy;
                                var trainScore = trainMetrics.MacroAccuracy;
                                var testScore = testMetrics.MacroAccuracy;

                                //calculate composite weight
                                var weight = 0.75;
                                double weightedAverage = (2 * validationScore + trainScore + 2 * testScore) / 5;
                                double stdDev = Math.Sqrt(((Math.Pow(validationScore - weightedAverage, 2) + Math.Pow(trainScore - weightedAverage, 2) + Math.Pow(testScore - weightedAverage, 2)) / 3));
                                double compositeWeightedScore = weight * weightedAverage - (1 - weight) * stdDev;




                                var output = $"Main Seed: {mainSeed} - Seed: {seed} Overall Avg: {average} - Median: {median} - Train: {trainMetrics.MacroAccuracy} - Validation: {bestRun.Results.First().ValidationMetrics.MacroAccuracy} - Test: {testMetrics.MacroAccuracy}";
                                if (saveModel) { output += "- Model Saved"; results.ModelSaved = true; }
                                System.Diagnostics.Debug.WriteLine(output);


                                results.MainSeed = mainSeed;
                                results.Seed = seed;
                                results.Average = average;
                                results.Train = trainMetrics.MacroAccuracy;
                                results.Validation = bestRun.Results.First().ValidationMetrics.MacroAccuracy;
                                results.Test = testMetrics.MacroAccuracy;
                                results.Trainer = trainerId;
                                results.WeightedScore = compositeWeightedScore;

                                bestresults.Add(results);


                                if (!exists)
                                {
                                    existingSeedSaves.Add(seedResult);
                                }
                                else
                                {
                                    if (saveModel)
                                    {
                                        saveModel = false;
                                    }
                                }

                                if (saveModel)
                                {

                                    try
                                    {
                                        PFIJobSavedModel model = new PFIJobSavedModel
                                        {
                                            OverallAccuracy = Math.Round(average, 4),
                                            OverallMedianAccuracy = Math.Round(median, 4),
                                            TrainAccuracy = Math.Round(trainMetrics.MacroAccuracy, 4),
                                            ValidationAccuracy = Math.Round(bestRun.Results.First().ValidationMetrics.MacroAccuracy, 4),
                                            TestAccuracy = Math.Round(testMetrics.MacroAccuracy, 4),
                                            MainSeed = mainSeed,
                                            Seed = seed
                                        };
                                        model.ModelName = $"{labelName}-SeedTest-Average{model.OverallAccuracy} -Train-{model.TrainAccuracy}-Validation{model.ValidationAccuracy}-Test{model.TestAccuracy}-Excluded{testSeason}-TrainingTime{trainTime}-Main-seed{mainSeed}-seed{seed}-{unixTimeSeconds}.zip";
                                        model.ModelPath = $"{directoryName}\\{ model.ModelName}";


                                        if (!File.Exists(model.ModelPath))
                                        {
                                            using (FileStream fs = File.Create(model.ModelPath)) mlContext.Model.Save(bestRun.Results.First().Model, trainDataView.Schema, fs);
                                            using (var stream = new MemoryStream())
                                            {
                                mlContext.Model.Save(bestRun.Results.First().Model, trainDataView.Schema, stream);
                                                model.Model = stream.ToArray();
                                            }

                                            mainSeedSavedModels.Add(model);
                                        }

                                      
                                    }
                                    catch (Exception ex)
                                    {
                                        var error = ex;
                                        File.Delete($"{randomCsvFileName}-train.csv");
                                        File.Delete($"{randomCsvFileName}-test.csv");


                                    }
                                }




                            }
                            catch (Exception ex)
                            {
                                var overAllException = ex;
                            }

                            //countdown.Signal();
                       // }

                        processedSeeds.Add(seed);
                    //});
            

               //countdown.Wait();

               // System.Diagnostics.Debug.WriteLine("");
                mainSeedSavedModels.Clear();

               
            // }

           var anyModelSaved = bestresults.Any(x => x.ModelSaved);
           var bestResult = bestresults.OrderByDescending(x => x.WeightedScore).FirstOrDefault();
            bestResult.ModelSaved = anyModelSaved;
            bestResult.Average = bestresults.Select(x => x.Average).Average();

            File.Delete($"{randomCsvFileName}-train.csv");
            File.Delete($"{randomCsvFileName}-test.csv");

            return Task.FromResult(bestResult);
        }




    



        //[Queue("alienware-dev")]
        public PFITest PFITest(List<dynamic> allFeaturesToTestRows, int pfiTrainerId, string workingDirectory, string labelName, int noIterations, int randomSeed)
        {
            PFITest pfiTest = new PFITest();
            MLContext mlContext = new MLContext(seed: randomSeed);

            string directoryName = @$"D:\FootballScorePrediction\QualityControl\{workingDirectory}";
            Directory.CreateDirectory(directoryName);
            string randomCsvFileName = @$"{directoryName}\{Guid.NewGuid().ToString()}.csv";

            var featuresToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

            try
            {
                List<string> allStoredprocedureFeatures = new List<string>();
                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
                {
                    allStoredprocedureFeatures.Add(prop.Name);
                }

                //convert dynamic list to json
                JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
                var trainDataJson = System.Text.Json.JsonSerializer.Serialize(allFeaturesToTestRows, _options);
                DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);

                //bestPFIResultsTrainTable.Columns.Remove("LeagueId");
                //bestPFIResultsTrainTable.Columns.Remove("SeasonId");

                string[] columnsToRemove = { "LeagueId", "SeasonId" };

                foreach (string columnName in columnsToRemove)
                {
                    if (bestPFIResultsTrainTable.Columns.Contains(columnName))
                    {
                        bestPFIResultsTrainTable.Columns.Remove(columnName);
                    }
                }


                Directory.CreateDirectory(workingDirectory);

                //create train data csv
                string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
                File.WriteAllText(randomCsvFileName, trainDataCsv);

                

                var inference = mlContext.Auto().InferColumns(randomCsvFileName, labelColumnName: labelName, separatorChar: ',', groupColumns: false);
                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);
                IDataView trainDataView = loader.Load(randomCsvFileName);

                var featureColumnNames = trainDataView.Schema.Select(column => column.Name).Where(columnName => columnName != labelName && columnName != "SeasonId" && columnName != "LeagueId").ToArray();

                IEstimator<ITransformer> dataPrepEstimator =
                     mlContext.Transforms
                          .Concatenate("Features", trainDataView.Schema.Select(column => column.Name).Where(columnName => columnName != labelName && columnName != "SeasonId" && columnName != "LeagueId").ToArray())
                          .Append(mlContext.Transforms.NormalizeMinMax("Features"))
                          .Append(mlContext.Transforms.Conversion.MapValueToKey(outputColumnName: labelName, inputColumnName: labelName));

                ITransformer dataPrepTransformer = dataPrepEstimator.Fit(trainDataView);
                IDataView preprocessedTrainData = dataPrepTransformer.Transform(trainDataView);

                ImmutableArray<MulticlassClassificationMetricsStatistics> permutationFeatureImportance = GetPfiByTrainer(mlContext, pfiTrainerId, labelName, noIterations, preprocessedTrainData);


                var featureImportanceMetrics = permutationFeatureImportance.Select((metric, index) => new { index, metric.MicroAccuracy.Mean }).OrderByDescending(myFeatures => Math.Abs(myFeatures.Mean));

                var pfiResults = new List<Tuple<string, double>>();

                foreach (var feature in featureImportanceMetrics)
                {
                    System.Diagnostics.Debug.WriteLine($"{featureColumnNames[feature.index],-20}|\t{feature.Mean:F6}");
                    pfiResults.Add(new Tuple<string, double>(featureColumnNames[feature.index], feature.Mean));
                }

                pfiTest.BestFeatures = string.Join(",", pfiResults.Where(x => x.Item2 < 0.0).Select(x => x.Item1).ToList());
                pfiTest.NeutralFeatures = string.Join(",", pfiResults.Where(x => x.Item2 == 0.0).Select(x => x.Item1).ToList());
                pfiTest.NegativeFeatures = string.Join(",", pfiResults.Where(x => x.Item2 > 0.0).Select(x => x.Item1).ToList());


                if (pfiTest.BestFeatures.Length == 0)
                {
                    Log.Warning("Quality Control PFI Test Found No Best Features so Cancelled - PFI Trainer: {pfiTrainerId}", pfiTrainerId);
                    return null;
                }


               
            }
            catch (Exception ex)
            {
                var derp = ex;
                File.Delete(randomCsvFileName);
                throw;
            }

            File.Delete(randomCsvFileName);
            return pfiTest;
        }

        [Queue("alienware-dev")]
        public string GetBestTestSeason(List<dynamic> allFeaturesToTestRows, string bestFeatures, string workingDirectory, string labelName, int secondsToTest, string seasonToIgnore, int trainerId, int randomSeed)
        {
            MLContext mlContext = new MLContext(seed: randomSeed);
            string directoryName = @$"D:\FootballScorePrediction\QualityControl\{workingDirectory}";
            Directory.CreateDirectory(directoryName);
            string randomCsvFileName = @$"{directoryName}\{Guid.NewGuid().ToString()}";



            List<string> seasons = new List<string> { "1415", "1516", "1617", "1718", "1819", "1920", "2021","2122" };
            seasons = seasons.Where(x => x != seasonToIgnore).ToList();

            var featuresToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there


            var experimentSettings = new MulticlassExperimentSettings();
            experimentSettings.MaxExperimentTimeInSeconds = (uint)secondsToTest;
            uint numberOfCVFolds = 4;
            experimentSettings.CacheDirectoryName = null;
            experimentSettings.Trainers.Clear();
            experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(trainerId));
            experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;



            List<Tuple<string, double>> seasonTestResults = new List<Tuple<string, double>>();

            ColumnInformation columnInfo = new ColumnInformation();
            columnInfo.LabelColumnName = labelName;

            foreach (var seasonToTest in seasons.Where(x => x != seasonToIgnore))
            {
                List<dynamic> trainFeaturesToTestRows = featuresToTestRows.Where(x => !(x.SeasonId == seasonToTest) && !(x.SeasonId == seasonToIgnore)).ToList();
                List<dynamic> testFeaturesToTestRows = featuresToTestRows.Where(x => x.SeasonId == seasonToTest).ToList();


                List<string> allStoredprocedureFeatures = new List<string>();
                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(featuresToTestRows.First()))
                {
                    allStoredprocedureFeatures.Add(prop.Name);
                }

                //var noOfBestFeaturesToTrainWith = bestFeatures.Split(",").Count() * 0.1; //10%
                var noOfBestFeaturesToTrainWith = bestFeatures.Split(",").Count(); //10%
                var featuresToTest = bestFeatures.Split(",").Take(Convert.ToInt32(noOfBestFeaturesToTrainWith)).ToList();
                //var featuresToTest = 10;

                JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
                var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);
                var testDataJson = System.Text.Json.JsonSerializer.Serialize(testFeaturesToTestRows, _options);

                //remove  features that were not selected in the PFI Test 
                DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
                var trainColumnsToRemove = bestPFIResultsTrainTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
                DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;

                DataTable bestPFIResultsTestTable = JsonConvert.DeserializeObject<DataTable>(testDataJson);
                var testColumnsToRemove = bestPFIResultsTestTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
                DataColumnCollection testColumns = bestPFIResultsTestTable.Columns;

                //create train data csv
                foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != labelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
                string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
                File.WriteAllText($"{randomCsvFileName}-train.csv", trainDataCsv);

                //create test data csv
                foreach (var col in testColumnsToRemove) { if (testColumns.Contains(col) && col != labelName) { bestPFIResultsTestTable.Columns.Remove(col); } }
                string testDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTestTable, char.Parse(","));
                File.WriteAllText($"{randomCsvFileName}-test.csv", testDataCsv);


                var inference = mlContext.Auto().InferColumns($"{randomCsvFileName}-train.csv", labelColumnName: labelName, separatorChar: ',', groupColumns: false);
                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                IDataView trainDataView = loader.Load($"{randomCsvFileName}-train.csv");
                IDataView testDataView = loader.Load($"{randomCsvFileName}-test.csv");

                CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlContext.Auto()
                           .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: trainDataView, numberOfCVFolds, columnInfo);

                CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;


                IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(trainDataView);
                IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(testDataView);

                MulticlassClassificationMetrics trainMetrics = mlContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: labelName);
                MulticlassClassificationMetrics testMetrics = mlContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: labelName);


                List<double> values = new List<double>
                    {
                         bestRun.Results.First().ValidationMetrics.MacroAccuracy,
                         trainMetrics.MacroAccuracy,
                         testMetrics.MacroAccuracy
                    };

                double mean = values.Average();
                double squaredDifferencesSum = values.Select(val => (val - mean) * (val - mean)).Sum();
                double standardDeviation = Math.Sqrt(squaredDifferencesSum / values.Count);

                seasonTestResults.Add(Tuple.Create(seasonToTest, standardDeviation));

                var output = $"Season {seasonToTest} - StdDev: {standardDeviation}";
                System.Diagnostics.Debug.WriteLine(output);


            }

            var bestTestSeason = seasonTestResults.OrderBy(x => x.Item2).First().Item1;

            File.Delete($"{randomCsvFileName}-train.csv");
            File.Delete($"{randomCsvFileName}-test.csv");

            return bestTestSeason;

        }

        //find best algorithm to use
        //[Queue("alienware-dev")]
        //public int GetBestTrainer(int fFIProccessingJobId)
        //{

        //    var pfiJob = _pfiJobRepository.GetPfiProccessingJobById(fFIProccessingJobId);
        //    Log.Information("Job: {0} - PFI Best Season Test Started", pfiJob.PFIProccessingJobId);

        //    int bestTrainerId = 0;

        //    try
        //    {

        //        Tuple<int, string>[] trainers = {
        //            // Tuple.Create(1, "LbfgsMaximumEntropy" ),
        //             Tuple.Create(2, "FastForestOva"),
        //             Tuple.Create(3, "LbfgsLogisticRegressionOva"),
        //             Tuple.Create(8, "LightGbm"),
        //             Tuple.Create(9, "SdcaMaximumEntropy"),

        //             Tuple.Create(1008, "FastTreeOva"),
        //           //  Tuple.Create(1011, "AveragedPerceptronOva"),
        //             //Tuple.Create(1012, "LbfgsMaximumEntropy"),
        //            // Tuple.Create(1013, "SgdCalibratedOva"),
        //           //  Tuple.Create(1014, "SymbolicSgdLogisticRegressionOva"),
        //            // Tuple.Create(1015, "LinearSupportVectorMachinesOva"),
        //        };

        //        List<dynamic> featuresToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);

        //        //featuresToTestRows = featuresToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

        //        pfiJob.PFITopFeatureStartedAt = DateTime.Now;
        //        _pfiJobRepository.UpdatePFIJob(pfiJob);



        //        var experimentSettings = new MulticlassExperimentSettings();
        //        //experimentSettings.MaxExperimentTimeInSeconds = (uint)pfiJob.DefaultTrainTime;
        //        experimentSettings.MaxExperimentTimeInSeconds = 120;
        //        experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;
        //        uint numberOfCVFolds = 4;
        //        experimentSettings.CacheDirectoryName = null;



        //        // List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
        //        List<dynamic> trainFeaturesToTestRows = featuresToTestRows.Where(x => !(x.SeasonId == testSeason) && !(x.SeasonId == ignoreSeason)).ToList();
        //        List<dynamic> testFeaturesToTestRows = featuresToTestRows.Where(x => x.SeasonId == testSeason).ToList();

        //        List<string> allStoredprocedureFeatures = new List<string>();
        //        foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(featuresToTestRows.First()))
        //        {
        //            allStoredprocedureFeatures.Add(prop.Name);
        //        }

        //        var noOfBestFeatures = bestFeatures.Split(",").Count(); //just over half
        //        var noOfBestFeaturesToTrainWith = bestFeatures.Split(",").Count() * 0.4; //just under half

        //        var featuresToTest = bestFeatures.Split(",").Take(Convert.ToInt32(noOfBestFeaturesToTrainWith)).ToList();

        //        JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
        //        var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);

        //        //remove  features that were not selected in the PFI Test 
        //        DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
        //        var trainColumnsToRemove = bestPFIResultsTrainTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
        //        DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;


        //        //create train data csv
        //        foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != labelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
        //        string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
        //        File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", trainDataCsv);


        //        MLContext mlContext = new MLContext(seed: 0);
        //        var inference = mlContext.Auto().InferColumns(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", labelColumnName: labelName, separatorChar: ',', groupColumns: false);
        //        var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

        //        IDataView trainDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv");


        //        List<Tuple<int, double>> trainerTestResults = new List<Tuple<int, double>>();

        //        ColumnInformation columnInfo = new ColumnInformation();
        //        columnInfo.LabelColumnName = labelName;

        //        foreach (var trainer in trainers)
        //        {

        //            experimentSettings.Trainers.Clear();

        //            //if (trainer.Item2 == "LbfgsMaximumEntropy")
        //            //{
        //            //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LbfgsMaximumEntropy);
        //            //}
        //            //else
        //            if
        //                (trainer.Item2 == "FastForestOva")
        //            {
        //                experimentSettings.Trainers.Add(MulticlassClassificationTrainer.FastForestOva);
        //            }
        //            else if (trainer.Item2 == "LbfgsLogisticRegressionOva")
        //            {
        //                experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LbfgsLogisticRegressionOva);
        //            }
        //            else if (trainer.Item2 == "LightGbm")
        //            {
        //                experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LightGbm);
        //            }
        //            else if (trainer.Item2 == "SdcaMaximumEntropy")
        //            {
        //                experimentSettings.Trainers.Add(MulticlassClassificationTrainer.SdcaMaximumEntropy);
        //            }
        //            //else if (trainer.Item2 == "AveragedPerceptronOva")
        //            //{
        //            //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.AveragedPerceptronOva);
        //            //}
        //            else if (trainer.Item2 == "FastTreeOva")
        //            {
        //                experimentSettings.Trainers.Add(MulticlassClassificationTrainer.FastTreeOva);
        //            }
        //            //else if (trainer.Item2 == "LbfgsMaximumEntropy")
        //            //{
        //            //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LbfgsMaximumEntropy);
        //            //}
        //            //else if (trainer.Item2 == "SgdCalibratedOva")
        //            //{
        //            //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.SgdCalibratedOva);
        //            //}
        //            //else if (trainer.Item2 == "SymbolicSgdLogisticRegressionOva")
        //            //{
        //            //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.SymbolicSgdLogisticRegressionOva);
        //            //}
        //            //else if (trainer.Item2 == "LinearSupportVectorMachinesOva")
        //            //{
        //            //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LinearSupportVectorMachinesOva);
        //            //}

        //            CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = null;

        //            try
        //            {

        //                experimentResult = mlContext.Auto()
        //                           .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: trainDataView, numberOfCVFolds, columnInfo);
        //            }
        //            catch (Exception ex)
        //            {
        //                var derp = ex;
        //                var trainerInUse = trainer.Item2;
        //            }


        //            //mlContext.Auto().MultiClassification().BuildSweepableEstimatorPipeline()

        //            CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;


        //            IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(trainDataView);

        //            MulticlassClassificationMetrics trainMetrics = mlContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: labelName);

        //            List<double> values = new List<double>();

        //            //double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy + testMetrics.MacroAccuracy + trainMetrics.MacroAccuracy) / 2.0;
        //            //overAllAccuracy.Add(average);
        //            values.Add(bestRun.Results.First().ValidationMetrics.MacroAccuracy);
        //            //values.Add(trainMetrics.MacroAccuracy);


        //            var output = $"Trainer {trainer.Item2} - Score: {bestRun.Results.First().ValidationMetrics.MacroAccuracy}";
        //            System.Diagnostics.Debug.WriteLine(output);
        //            trainerTestResults.Add(new Tuple<int, double>(trainer.Item1, bestRun.Results.First().ValidationMetrics.MacroAccuracy));

        //        }

        //        bestTrainerId = trainerTestResults.OrderByDescending(x => x.Item2).First().Item1;
        //    }
        //    catch (Exception ex)
        //    {
        //        var error = ex;
        //    }

        //    pfiJob.TrainerId = bestTrainerId;
        //    _pfiJobRepository.UpdatePFIJob(pfiJob);



        //    return bestTrainerId;

        //}

        //[Queue("alienware-dev")]
        //public async Task<int> GetOptimumTrainingTime(int fFIProccessingJobId)
        //{
        //    MLContext mlContext = new MLContext(seed: 0);
        //    var pfiJob = _pfiJobRepository.GetPfiProccessingJobById(fFIProccessingJobId);
        //    Log.Information("Job: {0} - PFI Best Season Test Started", pfiJob.PFIProccessingJobId);


        //    List<dynamic> featuresToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
        //    //featuresToTestRows = featuresToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

        //    pfiJob.PFITopFeatureStartedAt = DateTime.Now;
        //    _pfiJobRepository.UpdatePFIJob(pfiJob);



        //    var experimentSettings = new MulticlassExperimentSettings();

        //    uint numberOfCVFolds = 4;
        //    experimentSettings.CacheDirectoryName = null;
        //    experimentSettings.Trainers.Clear();
        //    experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(pfiJob.TrainerId));
        //    experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;



        //    List<Tuple<int, double>> secondsTestResults = new List<Tuple<int, double>>();

        //    ColumnInformation columnInfo = new ColumnInformation();
        //    columnInfo.LabelColumnName = labelName;

        //    var initialSecondsToTest = 100;
        //    var minSecondsTotest = 8;
        //    var stepPercentage = 0.10; // 10% step down

        //    for (int secondsToTest = initialSecondsToTest; secondsToTest > minSecondsTotest;)
        //    {
        //        secondsToTest = secondsToTest > 30 ? (int)Math.Round(secondsToTest * (1 - stepPercentage)) : secondsToTest - 2;


        //        experimentSettings.MaxExperimentTimeInSeconds = (uint)secondsToTest;
        //        // List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
        //        List<dynamic> trainFeaturesToTestRows = featuresToTestRows.Where(x => !(x.SeasonId == testSeason) && !(x.SeasonId == ignoreSeason)).ToList();
        //        List<dynamic> testFeaturesToTestRows = featuresToTestRows.Where(x => x.SeasonId == testSeason).ToList();


        //        List<string> allStoredprocedureFeatures = new List<string>();
        //        foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(featuresToTestRows.First()))
        //        {
        //            allStoredprocedureFeatures.Add(prop.Name);
        //        }

        //        var featureToTestPosition = 0;

        //        if (pfiJob.PFITest.PeakFeaturePosition == 0)
        //        {
        //            featureToTestPosition = Convert.ToInt32(bestFeatures.Split(",").Count() * 0.5); //half of the best features
        //        }
        //        else
        //        {
        //            featureToTestPosition = pfiJob.PFITest.PeakFeaturePosition;
        //        }

        //        var featuresToTest = bestFeatures.Split(",").Take(featureToTestPosition).ToList();

        //        JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
        //        var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);
        //        var testDataJson = System.Text.Json.JsonSerializer.Serialize(testFeaturesToTestRows, _options);

        //        //remove  features that were not selected in the PFI Test 
        //        DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
        //        var trainColumnsToRemove = bestPFIResultsTrainTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
        //        DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;

        //        DataTable bestPFIResultsTestTable = JsonConvert.DeserializeObject<DataTable>(testDataJson);
        //        var testColumnsToRemove = bestPFIResultsTestTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
        //        DataColumnCollection testColumns = bestPFIResultsTestTable.Columns;

        //        //create train data csv
        //        foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != labelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
        //        string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
        //        File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", trainDataCsv);

        //        //create test data csv
        //        foreach (var col in testColumnsToRemove) { if (testColumns.Contains(col) && col != labelName) { bestPFIResultsTestTable.Columns.Remove(col); } }
        //        string testDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTestTable, char.Parse(","));
        //        File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\testDataCsv-{pfiJob.PFIProccessingJobId}.csv", testDataCsv);


        //        var inference = mlContext.Auto().InferColumns(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", labelColumnName: labelName, separatorChar: ',', groupColumns: false);
        //        var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

        //        IDataView trainDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv");
        //        IDataView testDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\testDataCsv-{pfiJob.PFIProccessingJobId}.csv");

        //        CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlContext.Auto()
        //                   .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: trainDataView, numberOfCVFolds, columnInfo);

        //        CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;


        //        IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(trainDataView);
        //        IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(testDataView);

        //        MulticlassClassificationMetrics trainMetrics = mlContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: labelName);
        //        MulticlassClassificationMetrics testMetrics = mlContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: labelName);



        //         double average = (
        //            bestRun.Results.First().ValidationMetrics.MacroAccuracy + 
        //            testMetrics.MacroAccuracy
        //            //+ 
        //            // trainMetrics.MacroAccuracy
        //            ) / 2.0;


        //        secondsTestResults.Add(Tuple.Create(secondsToTest, average));

        //        var output = $"Seconds {secondsToTest} - Avg: {average}  Train: {trainMetrics.MacroAccuracy} Validation: {bestRun.Results.First().ValidationMetrics.MacroAccuracy} Test: {testMetrics.MacroAccuracy }";
        //        System.Diagnostics.Debug.WriteLine(output);


        //    }

        //    var highestScore = secondsTestResults.OrderByDescending(x => x.Item2).First().Item2;

        //    var bestTestTimeNo = secondsTestResults.Where(x => x.Item2 == highestScore).OrderBy(x => x.Item1).First().Item1;

        //    pfiJob.DefaultTrainTime = bestTestTimeNo;
        //    _pfiJobRepository.UpdatePFIJob(pfiJob);


        //    return bestTestTimeNo;



        //}




        public double CalcMinSaveScore(double score, double MinSaveScorePercentIncrease)
        {
             return score += MinSaveScorePercentIncrease * (score * .10);
        }

        public static double CalculateCompositeScore(double validationScore, double trainScore, double testScore, double weight = 0.75)
        {
            double weightedAverage = (2 * validationScore + trainScore + 2 * testScore) / 5;
            double stdDev = Math.Sqrt(((Math.Pow(validationScore - weightedAverage, 2) + Math.Pow(trainScore - weightedAverage, 2) + Math.Pow(testScore - weightedAverage, 2)) / 3));
            return weight * weightedAverage - (1 - weight) * stdDev;
        }


        public ImmutableArray<MulticlassClassificationMetricsStatistics> GetPfiByTrainer(MLContext mlContext, int pfiTrainerId, string labelName, int iterations, IDataView trainingData) {

            ImmutableArray<MulticlassClassificationMetricsStatistics> permutationFeatureImportance = new ImmutableArray<MulticlassClassificationMetricsStatistics>();



            if (pfiTrainerId == 1)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.AveragedPerceptron(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 2) 
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.FastForest(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 3)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.LbfgsLogisticRegression(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 4)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.SdcaNonCalibrated(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 5)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 6) 
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.FastTree(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 7)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.Gam(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 8)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.LdSvm(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 9) 
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.LightGbm(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 10)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.LinearSvm(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 11)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.SgdCalibrated(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 12)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.PairwiseCoupling(mlContext.BinaryClassification.Trainers.SymbolicSgdLogisticRegression(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }

            else if (pfiTrainerId == 13)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.AveragedPerceptron(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 14) 
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.FastForest(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 15)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.LbfgsLogisticRegression(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 16)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.SdcaNonCalibrated(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 17)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            //else if (pfiTrainerId == 18)
            //{
            //    var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.FastTree(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
            //    var sdcaModel = estimator.Fit(trainingData);
            //    permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            //}
            else if (pfiTrainerId == 19)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.Gam(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 20)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.LdSvm(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 21)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.LightGbm(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 22)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.LinearSvm(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 23)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.SgdCalibrated(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 24)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.SymbolicSgdLogisticRegression(labelColumnName: labelName, featureColumnName: "Features"), labelColumnName: labelName);
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 26)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.LightGbm(labelColumnName: labelName, featureColumnName: "Features");
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 27)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(labelColumnName: labelName, featureColumnName: "Features");
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 28)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.NaiveBayes(labelColumnName: labelName, featureColumnName: "Features");
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 29)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(labelColumnName: labelName, featureColumnName: "Features");
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
            else if (pfiTrainerId == 30)
            {
                var estimator = mlContext.MulticlassClassification.Trainers.SdcaNonCalibrated(labelColumnName: labelName, featureColumnName: "Features");
                var sdcaModel = estimator.Fit(trainingData);
                permutationFeatureImportance = mlContext.MulticlassClassification.PermutationFeatureImportance(sdcaModel, trainingData, permutationCount: iterations, labelColumnName: labelName);
            }
 

            return permutationFeatureImportance;
        }

        public static double GetMedian(double[] sourceNumbers)
        {
            //Framework 2.0 version of this method. there is an easier way in F4        
            if (sourceNumbers == null || sourceNumbers.Length == 0)
                throw new System.Exception("Median of empty array not defined.");

            //make sure the list is sorted, but use a new array
            double[] sortedPNumbers = (double[])sourceNumbers.Clone();
            Array.Sort(sortedPNumbers);

            //get the median
            int size = sortedPNumbers.Length;
            int mid = size / 2;
            double median = (size % 2 != 0) ? (double)sortedPNumbers[mid] : ((double)sortedPNumbers[mid] + (double)sortedPNumbers[mid - 1]) / 2;
            return median;
        }

        public static List<dynamic> FilterDynamicList(List<dynamic> dynamicList, string csvColumns, string keepColumn)
        {
            return dynamicList.Select(item =>
            {
                IDictionary<string, object> newItemDict = new ExpandoObject();
                var itemDict = (IDictionary<string, object>)item;
                string[] columns = csvColumns.Split(',');

                foreach (var column in columns)
                {
                    if (itemDict.ContainsKey(column) && itemDict[column] != null && column != keepColumn)
                    {
                        newItemDict[column] = itemDict[column];
                    }
                }

                newItemDict[keepColumn] = itemDict[keepColumn];

                return (dynamic)newItemDict;
            })
            .ToList();
        }

        public static void GenerateInsertSQLAndSaveToFile(List<PFITest> tests, string filePath)
        {
            var sb = new StringBuilder();

            sb.AppendLine("-- Generated SQL Insert Statements for #pfitesttemp");
            sb.AppendLine();
            sb.Append("INSERT INTO #pfitesttemp (");
            sb.Append("PFITestId, PFIProccessingJobId, BestFeatures, NeutralFeatures, NegativeFeatures, ");
            sb.AppendLine("NullIgnoredFeatures, PeakFeaturePosition, PeakFeature, PeakFeatureAverage, MinSaveScore)");
            sb.AppendLine("VALUES");

            for (int i = 0; i < tests.Count; i++)
            {
                var test = tests[i];
                sb.Append($"(");
                sb.Append($"{test.PFITestId}, {test.PFIProccessingJobId}, '{test.BestFeatures}', '{test.NeutralFeatures}', '{test.NegativeFeatures}', ");
                sb.Append($"'{test.NullIgnoredFeatures}', {test.PeakFeaturePosition}, '{test.PeakFeature}', {test.PeakFeatureAverage}, {test.MinSaveScore})");

                if (i < tests.Count - 1)
                    sb.AppendLine(",");
                else
                    sb.AppendLine(";");
            }

            sb.AppendLine();
            sb.AppendLine("-- End of generated insert statements");

            File.WriteAllText(filePath, sb.ToString());
        }

        public class BestFeatureTestBestResults
        {
            public int PfiTrainer { get; set; }
            public int Trainer { get; set; }
            public int MainSeed { get; set; }
            public int Seed { get; set; }
            public double Average { get; set; }
            public double Validation { get; set; }
            public double Train { get; set; }
            public double Test { get; set; }
            public double WeightedScore { get; set; }
            public bool ModelSaved { get; set; }
        }

        
        public class QualityControlTest
        {
            public PFITest PFITest { get; set; }
            public List<BestFeatureTestBestResults> Top5Results { get; set; }
        }

    }
    }

