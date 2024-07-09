using AutoMapper;
using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Data.Local.Domain.ModelTesting;
using FootballScorePrediction.Data.Local.IRepos;
using FootballScorePrediction.Data.Local.Repos;
using FootballScorePrediction.Services.Ml.Dtos;
using FootballScorePrediction.Services.Ml.Helpers;
using FootballScorePrediction.Services.Ml.Interfaces;
using Hangfire.Server;
using Microsoft.ML;
using Microsoft.ML.AutoML;
using Microsoft.ML.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Hangfire;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Dynamic;
using CsvHelper;
using System.Globalization;
using Newtonsoft.Json;
using System.Xml;
using System.Data;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;

namespace FootballScorePrediction.Services.Ml.Providers
{
    public class FeatureTestingService : IFeatureTestingService
    {
        private IFeatureRepository _featureRepository;
        private readonly IPFITestRepository _pfiTestRepository;
        private readonly IModelTestingRepository _modelTestingRepository; 
        private readonly IPFIProccessingJobRepository _pfiJobRepository;
        private IMapper _mapper;
        private readonly IMlHelpers _mlHelpers;

       public FeatureTestingService(IFeatureRepository featureRepository, IMapper mapper, IMlHelpers mlHelpers, IModelTestingRepository modelTestingRepository, IPFIProccessingJobRepository pfiJobRepository, IPFITestRepository pfiTestRepository)
        {
            _mapper = mapper;
            _mlHelpers = mlHelpers;
            _pfiTestRepository = pfiTestRepository;
            _featureRepository = featureRepository;
            _modelTestingRepository = modelTestingRepository;
            _pfiJobRepository = pfiJobRepository;
        }

        [Queue("alienware-dev")]
        public PFITest PFITest(int fFIProccessingJobId, PerformContext context)
        {
            PFITest pfiTest = new PFITest();
            MLContext mlContext = new MLContext(seed: 0);
            PFIProccessingJob pfiJob = new PFIProccessingJob();

        
                Log.Information("Job: {0} - PFI Test Started", pfiJob.PFIProccessingJobId);
                pfiJob =  _pfiJobRepository.GetPfiProccessingJobById(fFIProccessingJobId);

                pfiJob.JobStartedAt = DateTime.Now;
                pfiJob.PFITestStartedAt = DateTime.Now;
                pfiJob.HangfireJobId = context.BackgroundJob.Id;
                _pfiJobRepository.UpdatePFIJob(pfiJob);

            System.IO.Directory.CreateDirectory(pfiJob.TestDirectoryPath);


            try
            {

                List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
                allFeaturesToTestRows = allFeaturesToTestRows.Where(x => !(x.SeasonId == pfiJob.IgnoreSeasonId)).ToList();

                List<string> allStoredprocedureFeatures = new List<string>();
                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
                {
                    allStoredprocedureFeatures.Add(prop.Name);
                }

                //convert dynamic list to json
                JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
                var trainDataJson = System.Text.Json.JsonSerializer.Serialize(allFeaturesToTestRows, _options);


                //remove  features that were not selected in the PFI Test 
                DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
                //DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;

                bestPFIResultsTrainTable.Columns.Remove("LeagueId");
                bestPFIResultsTrainTable.Columns.Remove("SeasonId");

                //create train data csv
                string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
                File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", trainDataCsv);

                var inference = mlContext.Auto().InferColumns(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", labelColumnName: pfiJob.LabelName, separatorChar: ',', groupColumns: false);
                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);
                IDataView trainDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv");




                var featureColumnNames = trainDataView.Schema.Select(column => column.Name).Where(columnName => columnName != pfiJob.LabelName && columnName != "SeasonId" && columnName != "LeagueId").ToArray();

                IEstimator<ITransformer> dataPrepEstimator =
                     mlContext.Transforms
                          .Concatenate("Features", trainDataView.Schema.Select(column => column.Name).Where(columnName => columnName != pfiJob.LabelName && columnName != "SeasonId" && columnName != "LeagueId").ToArray())
                          .Append(mlContext.Transforms.NormalizeMinMax("Features"))
                          .Append(mlContext.Transforms.Conversion.MapValueToKey(outputColumnName: pfiJob.LabelName, inputColumnName: pfiJob.LabelName));

                ITransformer dataPrepTransformer = dataPrepEstimator.Fit(trainDataView);
                IDataView preprocessedTrainData = dataPrepTransformer.Transform(trainDataView);

                ImmutableArray<MulticlassClassificationMetricsStatistics> permutationFeatureImportance = GetPfiByTrainer(mlContext, pfiJob.PfiTrainerId, pfiJob.LabelName, pfiJob.PFIIterations, preprocessedTrainData);


                var featureImportanceMetrics = permutationFeatureImportance.Select((metric, index) => new { index, metric.MacroAccuracy.Mean }).OrderByDescending(myFeatures => Math.Abs(myFeatures.Mean));

                var pfiResults = new List<Tuple<string, double>>();

                foreach (var feature in featureImportanceMetrics)
                {
                    System.Diagnostics.Debug.WriteLine($"{featureColumnNames[feature.index],-20}|\t{feature.Mean:F6}");
                    pfiResults.Add(new Tuple<string, double>(featureColumnNames[feature.index], feature.Mean));
                }

                pfiTest.BestFeatures = string.Join(",", pfiResults.Where(x => x.Item2 < 0.0).Select(x => x.Item1).ToList());
                pfiTest.NeutralFeatures = string.Join(",", pfiResults.Where(x => x.Item2 == 0.0).Select(x => x.Item1).ToList());
                pfiTest.NegativeFeatures = string.Join(",", pfiResults.Where(x => x.Item2 > 0.0).Select(x => x.Item1).ToList());


                pfiJob.PFITestCompleted = true;
                pfiJob.PFITest = pfiTest;

                if (pfiTest.BestFeatures.Length == 0)
                {
                    pfiJob.JobCompletedSuccessfully = false;
                    pfiJob.JobCompletedAt = DateTime.Now;
                    pfiJob.PFITestCompleted = true;
                    pfiJob.Notes = "PFI TEST FOUND NO FEATURES";
                    Log.Warning("Job: {0} - PFI Test Found No Best Features so Cancelled", pfiJob.PFIProccessingJobId);

                    BackgroundJob.Delete(pfiJob.HangfireJobId);
                }

                _pfiJobRepository.UpdatePFIJob(pfiJob);



                Log.Information("Job: {0} - PFI Test Finished", pfiJob.PFIProccessingJobId);

            }
            catch (Exception ex)
            {
                var derp = ex;
                throw;
            }

            return pfiTest;
        }

        //find best algorithm to use
        [Queue("alienware-dev")]
        public int GetBestTrainer(int fFIProccessingJobId)
        {

            var pfiJob = _pfiJobRepository.GetPfiProccessingJobById(fFIProccessingJobId);
            Log.Information("Job: {0} - PFI Best Season Test Started", pfiJob.PFIProccessingJobId);

            int bestTrainerId = 0;

            try
            {

                Tuple<int, string>[] trainers = {
                    // Tuple.Create(1, "LbfgsMaximumEntropy" ),
                     Tuple.Create(2, "FastForestOva"),
                     Tuple.Create(3, "LbfgsLogisticRegressionOva"),
                     Tuple.Create(8, "LightGbm"),
                     Tuple.Create(9, "SdcaMaximumEntropy"),

                     Tuple.Create(1008, "FastTreeOva"),
                   //  Tuple.Create(1011, "AveragedPerceptronOva"),
                     //Tuple.Create(1012, "LbfgsMaximumEntropy"),
                    // Tuple.Create(1013, "SgdCalibratedOva"),
                   //  Tuple.Create(1014, "SymbolicSgdLogisticRegressionOva"),
                    // Tuple.Create(1015, "LinearSupportVectorMachinesOva"),
                };

                List<dynamic> featuresToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);

                //featuresToTestRows = featuresToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

                pfiJob.PFITopFeatureStartedAt = DateTime.Now;
                _pfiJobRepository.UpdatePFIJob(pfiJob);



                var experimentSettings = new MulticlassExperimentSettings();
                //experimentSettings.MaxExperimentTimeInSeconds = (uint)pfiJob.DefaultTrainTime;
                experimentSettings.MaxExperimentTimeInSeconds = 120;
                experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;
                uint numberOfCVFolds = 4;
                experimentSettings.CacheDirectoryName = null;



                // List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
                List<dynamic> trainFeaturesToTestRows = featuresToTestRows.Where(x => !(x.SeasonId == pfiJob.TestSeasonId) && !(x.SeasonId == pfiJob.IgnoreSeasonId)).ToList();
                List<dynamic> testFeaturesToTestRows = featuresToTestRows.Where(x => x.SeasonId == pfiJob.TestSeasonId).ToList();

                List<string> allStoredprocedureFeatures = new List<string>();
                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(featuresToTestRows.First()))
                {
                    allStoredprocedureFeatures.Add(prop.Name);
                }

                var noOfBestFeatures = pfiJob.PFITest.BestFeatures.Split(",").Count(); //just over half
                var noOfBestFeaturesToTrainWith = pfiJob.PFITest.BestFeatures.Split(",").Count() * 0.4; //just under half

                var featuresToTest = pfiJob.PFITest.BestFeatures.Split(",").Take(Convert.ToInt32(noOfBestFeaturesToTrainWith)).ToList();

                JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
                var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);

                //remove  features that were not selected in the PFI Test 
                DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
                var trainColumnsToRemove = bestPFIResultsTrainTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(featuresToTest).ToList();
                DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;


                //create train data csv
                foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != pfiJob.LabelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
                string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
                File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", trainDataCsv);


                MLContext mlContext = new MLContext(seed: 0);
                var inference = mlContext.Auto().InferColumns(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", labelColumnName: pfiJob.LabelName, separatorChar: ',', groupColumns: false);
                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                IDataView trainDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv");


                List<Tuple<int, double>> trainerTestResults = new List<Tuple<int, double>>();

                ColumnInformation columnInfo = new ColumnInformation();
                columnInfo.LabelColumnName = pfiJob.LabelName;

                foreach (var trainer in trainers)
                {

                    experimentSettings.Trainers.Clear();

                    //if (trainer.Item2 == "LbfgsMaximumEntropy")
                    //{
                    //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LbfgsMaximumEntropy);
                    //}
                    //else
                    if
                        (trainer.Item2 == "FastForestOva")
                    {
                        experimentSettings.Trainers.Add(MulticlassClassificationTrainer.FastForestOva);
                    }
                    else if (trainer.Item2 == "LbfgsLogisticRegressionOva")
                    {
                        experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LbfgsLogisticRegressionOva);
                    }
                    else if (trainer.Item2 == "LightGbm")
                    {
                        experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LightGbm);
                    }
                    else if (trainer.Item2 == "SdcaMaximumEntropy")
                    {
                        experimentSettings.Trainers.Add(MulticlassClassificationTrainer.SdcaMaximumEntropy);
                    }
                    //else if (trainer.Item2 == "AveragedPerceptronOva")
                    //{
                    //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.AveragedPerceptronOva);
                    //}
                    else if (trainer.Item2 == "FastTreeOva")
                    {
                        experimentSettings.Trainers.Add(MulticlassClassificationTrainer.FastTreeOva);
                    }
                    //else if (trainer.Item2 == "LbfgsMaximumEntropy")
                    //{
                    //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LbfgsMaximumEntropy);
                    //}
                    //else if (trainer.Item2 == "SgdCalibratedOva")
                    //{
                    //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.SgdCalibratedOva);
                    //}
                    //else if (trainer.Item2 == "SymbolicSgdLogisticRegressionOva")
                    //{
                    //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.SymbolicSgdLogisticRegressionOva);
                    //}
                    //else if (trainer.Item2 == "LinearSupportVectorMachinesOva")
                    //{
                    //    experimentSettings.Trainers.Add(MulticlassClassificationTrainer.LinearSupportVectorMachinesOva);
                    //}

                    CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = null;

                    try
                    {

                        experimentResult = mlContext.Auto()
                                   .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: trainDataView, numberOfCVFolds, columnInfo);
                    }
                    catch (Exception ex)
                    {
                        var derp = ex;
                        var trainerInUse = trainer.Item2;
                    }


                    //mlContext.Auto().MultiClassification().BuildSweepableEstimatorPipeline()

                    CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;


                    IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(trainDataView);

                    MulticlassClassificationMetrics trainMetrics = mlContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: pfiJob.LabelName);

                    List<double> values = new List<double>();

                    //double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy + testMetrics.MacroAccuracy + trainMetrics.MacroAccuracy) / 2.0;
                    //overAllAccuracy.Add(average);
                    values.Add(bestRun.Results.First().ValidationMetrics.MacroAccuracy);
                    //values.Add(trainMetrics.MacroAccuracy);


                    var output = $"Trainer {trainer.Item2} - Score: {bestRun.Results.First().ValidationMetrics.MacroAccuracy}";
                    System.Diagnostics.Debug.WriteLine(output);
                    trainerTestResults.Add(new Tuple<int, double>(trainer.Item1, bestRun.Results.First().ValidationMetrics.MacroAccuracy));

                }

                bestTrainerId = trainerTestResults.OrderByDescending(x => x.Item2).First().Item1;
            }
            catch (Exception ex)
            {
                var error = ex;
            }

            pfiJob.TrainerId = bestTrainerId;
            _pfiJobRepository.UpdatePFIJob(pfiJob);



            return bestTrainerId;

        }


        //find best season to train with
        //loop through each season to find the best test season

        [Queue("alienware-dev")]
        public async Task<string> GetBestTestSeason(int fFIProccessingJobId)
        {
            MLContext mlContext = new MLContext(seed: 0);
            var pfiJob = _pfiJobRepository.GetPfiProccessingJobById(fFIProccessingJobId);
            Log.Information("Job: {0} - PFI Best Season Test Started", pfiJob.PFIProccessingJobId);

            List<string> seasons = new List<string> {"1415", "1516", "1617", "1718", "1819", "1920", "2122"};
            seasons = seasons.Where (x => x != pfiJob.IgnoreSeasonId).ToList();

            List<dynamic> featuresToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
            featuresToTestRows = featuresToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

            pfiJob.PFITopFeatureStartedAt = DateTime.Now;
            _pfiJobRepository.UpdatePFIJob(pfiJob);



            var experimentSettings = new MulticlassExperimentSettings();
            experimentSettings.MaxExperimentTimeInSeconds = (uint)pfiJob.DefaultTrainTime+30;
            uint numberOfCVFolds = 4;
            experimentSettings.CacheDirectoryName = null;
            experimentSettings.Trainers.Clear();
            experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(pfiJob.TrainerId));
            experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;



            List<Tuple<string, double>> seasonTestResults = new List<Tuple<string, double>>();

            ColumnInformation columnInfo = new ColumnInformation();
            columnInfo.LabelColumnName = pfiJob.LabelName;

            foreach (var seasonToTest in seasons.Where(x => x != pfiJob.IgnoreSeasonId))
            {

               // List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
                List<dynamic> trainFeaturesToTestRows = featuresToTestRows.Where(x => !(x.SeasonId == seasonToTest) && !(x.SeasonId == pfiJob.IgnoreSeasonId)).ToList();
                List<dynamic> testFeaturesToTestRows = featuresToTestRows.Where(x => x.SeasonId == seasonToTest).ToList();


                List<string> allStoredprocedureFeatures = new List<string>();
                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(featuresToTestRows.First()))
                {
                    allStoredprocedureFeatures.Add(prop.Name);
                }

                var noOfBestFeaturesToTrainWith = pfiJob.PFITest.BestFeatures.Split(",").Count() * 0.4; //half

                var featuresToTest = pfiJob.PFITest.BestFeatures.Split(",").Take(Convert.ToInt32(noOfBestFeaturesToTrainWith)).ToList();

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
                foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != pfiJob.LabelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
                string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
                File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", trainDataCsv);

                //create test data csv
                foreach (var col in testColumnsToRemove) { if (testColumns.Contains(col) && col != pfiJob.LabelName) { bestPFIResultsTestTable.Columns.Remove(col); } }
                string testDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTestTable, char.Parse(","));
                File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\testDataCsv-{pfiJob.PFIProccessingJobId}.csv", testDataCsv);


                var inference = mlContext.Auto().InferColumns(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", labelColumnName: pfiJob.LabelName, separatorChar: ',', groupColumns: false);
                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                IDataView trainDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv");
                IDataView testDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\testDataCsv-{pfiJob.PFIProccessingJobId}.csv");

                CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlContext.Auto()
                           .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: trainDataView, numberOfCVFolds, columnInfo);

                    CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;
             

                IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(trainDataView);
                IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(testDataView);

                MulticlassClassificationMetrics trainMetrics = mlContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: pfiJob.LabelName);
                MulticlassClassificationMetrics testMetrics = mlContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: pfiJob.LabelName);

               // List<double> values = new List<double>();

                // double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy + testMetrics.MacroAccuracy + trainMetrics.MacroAccuracy) / 3.0;
                //overAllAccuracy.Add(average);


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

            pfiJob.TestSeasonId = bestTestSeason;
            _pfiJobRepository.UpdatePFIJob(pfiJob);


            return bestTestSeason;



        }

        //find best season to train with
        //loop through each season to find the best test season

        [Queue("alienware-dev")]
        public async Task<int> GetOptimumTrainingTime(int fFIProccessingJobId)
        {
            MLContext mlContext = new MLContext(seed: 0);
            var pfiJob = _pfiJobRepository.GetPfiProccessingJobById(fFIProccessingJobId);
            Log.Information("Job: {0} - PFI Best Season Test Started", pfiJob.PFIProccessingJobId);


            List<dynamic> featuresToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
            //featuresToTestRows = featuresToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

            pfiJob.PFITopFeatureStartedAt = DateTime.Now;
            _pfiJobRepository.UpdatePFIJob(pfiJob);



            var experimentSettings = new MulticlassExperimentSettings();
          
            uint numberOfCVFolds = 4;
            experimentSettings.CacheDirectoryName = null;
            experimentSettings.Trainers.Clear();
            experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(pfiJob.TrainerId));
            experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;



            List<Tuple<int, double>> secondsTestResults = new List<Tuple<int, double>>();

            ColumnInformation columnInfo = new ColumnInformation();
            columnInfo.LabelColumnName = pfiJob.LabelName;

            var initialSecondsToTest = 60;
            var minSecondsTotest = 8;
            var stepPercentage = 0.10; // 10% step down

            for (int secondsToTest = initialSecondsToTest; secondsToTest > minSecondsTotest;)
            {
                secondsToTest = secondsToTest > 30 ? (int)Math.Round(secondsToTest * (1 - stepPercentage)) : secondsToTest - 2;


                experimentSettings.MaxExperimentTimeInSeconds = (uint)secondsToTest;
                // List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
                List<dynamic> trainFeaturesToTestRows = featuresToTestRows.Where(x => !(x.SeasonId == pfiJob.TestSeasonId) && !(x.SeasonId == pfiJob.IgnoreSeasonId)).ToList();
                List<dynamic> testFeaturesToTestRows = featuresToTestRows.Where(x => x.SeasonId == pfiJob.TestSeasonId).ToList();


                List<string> allStoredprocedureFeatures = new List<string>();
                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(featuresToTestRows.First()))
                {
                    allStoredprocedureFeatures.Add(prop.Name);
                }

                var featureToTestPosition = 0;

                if (pfiJob.PFITest.PeakFeaturePosition == 0)
                {
                    featureToTestPosition = Convert.ToInt32(pfiJob.PFITest.BestFeatures.Split(",").Count() * 0.5); //half of the best features
                }
                else
                {
                    featureToTestPosition = pfiJob.PFITest.PeakFeaturePosition;
                }

                var featuresToTest = pfiJob.PFITest.BestFeatures.Split(",").Take(featureToTestPosition).ToList();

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
                foreach (var col in trainColumnsToRemove) { if (trainColumns.Contains(col) && col != pfiJob.LabelName) { bestPFIResultsTrainTable.Columns.Remove(col); } }
                string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
                File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", trainDataCsv);

                //create test data csv
                foreach (var col in testColumnsToRemove) { if (testColumns.Contains(col) && col != pfiJob.LabelName) { bestPFIResultsTestTable.Columns.Remove(col); } }
                string testDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTestTable, char.Parse(","));
                File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\testDataCsv-{pfiJob.PFIProccessingJobId}.csv", testDataCsv);


                var inference = mlContext.Auto().InferColumns(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", labelColumnName: pfiJob.LabelName, separatorChar: ',', groupColumns: false);
                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                IDataView trainDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv");
                IDataView testDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\testDataCsv-{pfiJob.PFIProccessingJobId}.csv");

                CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlContext.Auto()
                           .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: trainDataView, numberOfCVFolds, columnInfo);

                CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;


                IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(trainDataView);
                IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(testDataView);

                MulticlassClassificationMetrics trainMetrics = mlContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: pfiJob.LabelName);
                MulticlassClassificationMetrics testMetrics = mlContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: pfiJob.LabelName);



                 double average = (
                    bestRun.Results.First().ValidationMetrics.MacroAccuracy + 
                    testMetrics.MacroAccuracy
                    //+ 
                    // trainMetrics.MacroAccuracy
                    ) / 2.0;


                secondsTestResults.Add(Tuple.Create(secondsToTest, average));

                var output = $"Seconds {secondsToTest} - Avg: {average}  Train: {trainMetrics.MacroAccuracy} Validation: {bestRun.Results.First().ValidationMetrics.MacroAccuracy} Test: {testMetrics.MacroAccuracy }";
                System.Diagnostics.Debug.WriteLine(output);


            }

            var highestScore = secondsTestResults.OrderByDescending(x => x.Item2).First().Item2;

            var bestTestTimeNo = secondsTestResults.Where(x => x.Item2 == highestScore).OrderBy(x => x.Item1).First().Item1;

            pfiJob.DefaultTrainTime = bestTestTimeNo;
            _pfiJobRepository.UpdatePFIJob(pfiJob);


            return bestTestTimeNo;



        }


        [Queue("alienware-dev")]
        public async Task<PFIProccessingJob> GetPFITopFeature(int fFIProccessingJobId, PerformContext context)
        {
            Log.Information("Job:{0} - Top Feature Test Started", fFIProccessingJobId);
       
            //to do add top 3 check between top 3 features

 

            var pfiJob =  _pfiJobRepository.GetPfiProccessingJobById(fFIProccessingJobId);

            if (pfiJob == null)
            {
                BackgroundJob.Delete(context.BackgroundJob.Id);
            }
            else
            {

                pfiJob.PFITopFeatureStartedAt = DateTime.Now;
                _pfiJobRepository.UpdatePFIJob(pfiJob);

                var bestPFIFeaturesToTest = pfiJob.PFITest.BestFeatures.Split(",").ToList();

                List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
                allFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there



                List<dynamic> trainFeaturesToTestRows = allFeaturesToTestRows.Where(x => !(x.SeasonId == pfiJob.TestSeasonId) && !(x.SeasonId == pfiJob.IgnoreSeasonId)).ToList();
                List<dynamic> testFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId == pfiJob.TestSeasonId).ToList();

                List<string> allStoredprocedureFeatures = new List<string>();

                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
                {
                    allStoredprocedureFeatures.Add(prop.Name);
                }

                List<string> featuresNotInPFIresults = allStoredprocedureFeatures.Except(pfiJob.PFITest.BestFeatures.Split(",")).ToList();

                //convert dynamic list to json
                JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
                var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);
                var testDataJson = System.Text.Json.JsonSerializer.Serialize(testFeaturesToTestRows, _options);


                var results = new List<PFITopFeatureTestingResultDto>();

                int firstFeatureToTest = 1; //change this back to lower
                int lastFeatureToTest;

                if (bestPFIFeaturesToTest.Count() < 100) {
                    
                    lastFeatureToTest = bestPFIFeaturesToTest.Count();
                } else if (bestPFIFeaturesToTest.Count() >= 100 && bestPFIFeaturesToTest.Count() <= 200)
                {
                    lastFeatureToTest = Convert.ToInt32(bestPFIFeaturesToTest.Count() * 0.65); //end at a 3 quarters 0.65
                } else {
                    lastFeatureToTest = Convert.ToInt32(bestPFIFeaturesToTest.Count() * 0.35); //end at a 3 quarters 0.75
                }

                Tuple<int, double, double, double, double> topTestFeature = Tuple.Create(0, 0.00, 0.00, 0.00, 0.00);

                int featureTestSinceLastTopFeature = 0;
             

                for (int i = firstFeatureToTest; i <= lastFeatureToTest; i++) //need to calculate percentage
                {

                    var mlContext = new MLContext(seed: 0);

                    var experimentSettings = new MulticlassExperimentSettings();

                    int noFeaturesToRemove = bestPFIFeaturesToTest.Count() - i;
                    var featuresToRemove = bestPFIFeaturesToTest.Skip(Math.Max(0, bestPFIFeaturesToTest.Count() - noFeaturesToRemove)).ToList();

                    //remove  features that were not selected in the PFI Test 
                    DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
                    var trainColumnsToRemove = bestPFIResultsTrainTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(pfiJob.PFITest.BestFeatures.Split(",")).ToList();
                    trainColumnsToRemove.AddRange(featuresToRemove);
                    DataColumnCollection trainColumns = bestPFIResultsTrainTable.Columns;

                    DataTable bestPFIResultsTestTable = JsonConvert.DeserializeObject<DataTable>(testDataJson);
                    var testColumnsToRemove = bestPFIResultsTestTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).Except(pfiJob.PFITest.BestFeatures.Split(",")).ToList();
                    testColumnsToRemove.AddRange(featuresToRemove);
                    DataColumnCollection testColumns = bestPFIResultsTestTable.Columns;

                    //create train data csv
                    foreach (var col in trainColumnsToRemove)  {   if (trainColumns.Contains(col) && col != pfiJob.LabelName)  {  bestPFIResultsTrainTable.Columns.Remove(col);  }  }
                    string trainDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));
                    File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", trainDataCsv);

                    //create test data csv
                    foreach (var col in testColumnsToRemove) { if (testColumns.Contains(col) && col != pfiJob.LabelName) { bestPFIResultsTestTable.Columns.Remove(col); } }
                    string testDataCsv = _mlHelpers.DataTableToCSV(bestPFIResultsTestTable, char.Parse(","));
                    File.WriteAllText(@$"D:\FootballScorePrediction\Working-Directory\testDataCsv-{pfiJob.PFIProccessingJobId}.csv", testDataCsv);


                    var inference = mlContext.Auto().InferColumns(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv", labelColumnName: pfiJob.LabelName, separatorChar: ',', groupColumns: false);
                    var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                    IDataView trainDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv");
                    IDataView testDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\testDataCsv-{pfiJob.PFIProccessingJobId}.csv");

                    var currentFeature = bestPFIFeaturesToTest[i - 1];

                   // int secondsToTest = 60;
                    int secondsToTest = Convert.ToInt32((pfiJob.TopFeatureSecondsToTest) + (i * 0.05)); //calculate ratio of 100 features = eg 10 seconds training
                     experimentSettings.MaxExperimentTimeInSeconds = (uint)secondsToTest;                                                                             // int secondsToTest = 45; //calculate ratio of 100 features = eg 10 seconds training
 


                    uint cvFoldNo = 4;

                    experimentSettings.CacheDirectoryName = null; //save models to this directory
                    experimentSettings.Trainers.Clear();
                    experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(pfiJob.TrainerId));
                    experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;
                    experimentSettings.CacheBeforeTrainer = CacheBeforeTrainer.On;

                    List<double> overAllAccuracy = new List<double>();
                    List<double> validationAccuracy = new List<double>();
                    List<double> trainAccuracy = new List<double>();
                    List<double> testAccuracy = new List<double>();


                    CountdownEvent countdown = new CountdownEvent(10);

                    Parallel.For(0, 10, new ParallelOptions { MaxDegreeOfParallelism = 10 }, seed =>
                    {
                        //if gone 50 features without a new top feature it's time to call it
                        //if (featureTestSinceLastTopFeature > 50)
                        //{
                        //    cts.Cancel();
                        //     cts.Dispose();
                        //}

                        try
                        {
                            Stopwatch stopwatch = new Stopwatch();
                            stopwatch.Restart();

                            var shuffledTrainData = mlContext.Data.ShuffleRows(trainDataView, seed: seed, shuffleSource: false);
                            var shuffledTestData = mlContext.Data.ShuffleRows(testDataView, seed: seed, shuffleSource: false);

                            // Perform the AutoML experiment synchronously
                            CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlContext.Auto()
                                .CreateMulticlassClassificationExperiment(experimentSettings)
                                .Execute(trainData: shuffledTrainData, numberOfCVFolds: cvFoldNo, labelColumnName: pfiJob.LabelName);

                            CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;

                            IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(shuffledTrainData);
                            IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(shuffledTestData);

                            MulticlassClassificationMetrics trainMetrics = mlContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: pfiJob.LabelName);
                            MulticlassClassificationMetrics testMetrics = mlContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: pfiJob.LabelName);

                            double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy
                           + testMetrics.MacroAccuracy
                           + trainMetrics.MacroAccuracy) / 3.0;

                            overAllAccuracy.Add(average);
                            validationAccuracy.Add(bestRun.Results.First().ValidationMetrics.MacroAccuracy);
                            trainAccuracy.Add(trainMetrics.MacroAccuracy);
                            testAccuracy.Add(testMetrics.MacroAccuracy);


                            stopwatch.Stop();
                            var output = $"{seed} - Time: {secondsToTest} Ran: {stopwatch.ElapsedMilliseconds} - Validation: {bestRun.Results.First().ValidationMetrics.MacroAccuracy} Train: {trainMetrics.MacroAccuracy} Test: {testMetrics.MacroAccuracy} ";

                            var validationScore = bestRun.Results.First().ValidationMetrics.MacroAccuracy;
                            var trainScore = trainMetrics.MacroAccuracy;
                            var testScore = testMetrics.MacroAccuracy;
                            var weight = 0.75;

                            //calculate composite weight
                            
                            double weightedAverage = (2 * validationScore + trainScore + 2 * testScore) / 5;
                            double stdDev = Math.Sqrt(((Math.Pow(validationScore - weightedAverage, 2) + Math.Pow(trainScore - weightedAverage, 2) + Math.Pow(testScore - weightedAverage, 2)) / 3));
                            double compositeWeightedScore = weight * weightedAverage - (1 - weight) * stdDev;

      
                            if (compositeWeightedScore > topTestFeature.Item5) {

  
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

                 
                  

                }

                 

                var highestFeature = results.OrderByDescending(x => x.OverallAverageAverage).First();

                pfiJob.PFITest.PeakFeaturePosition = topTestFeature.Item1; //need to + 1 here
                pfiJob.PFITest.PeakFeature = bestPFIFeaturesToTest[topTestFeature.Item1];
                pfiJob.PFITest.PeakFeatureAverage = Math.Round(topTestFeature.Item2 - 0.05, 2); //round down
                pfiJob.PFITest.MinSaveScore = Math.Round(topTestFeature.Item2 - 0.01, 2);


                //pfiJob.PFITest.PeakFeaturePosition = highestFeature.Position;
                //pfiJob.PFITest.PeakFeature = highestFeature.FeatureName;
                //pfiJob.PFITest.PeakFeatureAverage = highestFeature.OverallAverageAverage;
                //pfiJob.PFITest.MinSaveScore = CalcMinSaveScore(highestFeature.OverallAverageAverage, pfiJob.MinSaveScorePercentIncrease);

                pfiJob.PFITopFeatureCompleted = true;
                _pfiJobRepository.UpdatePFIJob(pfiJob);

                Log.Information("Job:{0} - Top Feature Test Finished", fFIProccessingJobId);
            }
            return pfiJob;

            }
        public static double CalculateCompositeScore(double validationScore, double trainScore, double testScore, double weight = 0.75)
        {
            double weightedAverage = (2 * validationScore + trainScore + 2 * testScore) / 5;
            double stdDev = Math.Sqrt(((Math.Pow(validationScore - weightedAverage, 2) + Math.Pow(trainScore - weightedAverage, 2) + Math.Pow(testScore - weightedAverage, 2)) / 3));
            return weight * weightedAverage - (1 - weight) * stdDev;
        }


        public double CalcMinSaveScore(double score, double MinSaveScorePercentIncrease)
        {
             return score += MinSaveScorePercentIncrease * (score * .10);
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

    }
    }

