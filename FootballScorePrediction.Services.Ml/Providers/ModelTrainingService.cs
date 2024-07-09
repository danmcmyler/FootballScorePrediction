using AutoMapper;
using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Data.Local.Domain.ModelTesting;
using FootballScorePrediction.Data.Local.IRepos;
using FootballScorePrediction.Services.Ml.Dtos;
using FootballScorePrediction.Services.Ml.Helpers;
using FootballScorePrediction.Services.Ml.Interfaces;
using Hangfire;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.Server;
using Hangfire.States;
using Microsoft.ML;
using Microsoft.ML.AutoML;
using Microsoft.ML.Data;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Providers
{
    public class ModelTrainingService : IModelTrainingService
    {
        private IFeatureRepository _featureRepository;
        private IPFIJobSavedResultModelRepository _savedResultModelRepository;
        private IPFIProccessingJobRepository _pfiJobRepository;
        private IMapper _mapper;
        private readonly IMlHelpers _mlHelpers;

        public ModelTrainingService(IMapper mapper, IMlHelpers mlHelpers, IFeatureRepository featureRepository, IPFIProccessingJobRepository pfiJobRepository, IPFIJobSavedResultModelRepository savedResultModelRepository)
        {
            _featureRepository = featureRepository;
            _pfiJobRepository = pfiJobRepository;
            _savedResultModelRepository = savedResultModelRepository;
            _mlHelpers = mlHelpers;
            _mapper = mapper;
        }



        [Queue("alienware-dev")]
        public PFIProccessingJob RunPFISeedTest(int pfiProccessingjobId, PerformContext context)
        {

            var pfiJob = _pfiJobRepository.GetPfiProccessingJobById(pfiProccessingjobId);


            if (pfiJob == null)
            {
                BackgroundJob.Delete(context.BackgroundJob.Id);
            }
            else
            {
                Log.Information("Job:{0} - PFI Seed Test Started", pfiProccessingjobId);
                pfiJob.MainSeedTestStartedAt = DateTime.Now;
                _pfiJobRepository.UpdatePFIJob(pfiJob);


                List<dynamic> allFeaturesToTestRows = _featureRepository.GetFeaturesByStoredProcedure(pfiJob.StoredProcedureName);
                allFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId != "2324").ToList(); // ensure 2022 is not in there

                List<dynamic> trainFeaturesToTestRows = allFeaturesToTestRows.Where(x => !(x.SeasonId == pfiJob.TestSeasonId) && !(x.SeasonId == pfiJob.IgnoreSeasonId)).ToList();
                List<dynamic> testFeaturesToTestRows = allFeaturesToTestRows.Where(x => x.SeasonId == pfiJob.TestSeasonId).ToList();


                List<string> allStoredprocedureFeatures = new List<string>();
                foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(allFeaturesToTestRows.First()))
                {
                    allStoredprocedureFeatures.Add(prop.Name);
                }

                var featuresToTest = pfiJob.PFITest.BestFeatures.Split(",").Take(pfiJob.PFITest.PeakFeaturePosition).ToList();

    


                //convert dynamic list to json
                JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
                var trainDataJson = System.Text.Json.JsonSerializer.Serialize(trainFeaturesToTestRows, _options);
                var testDataJson = System.Text.Json.JsonSerializer.Serialize(testFeaturesToTestRows, _options);

                var experimentSettings = new MulticlassExperimentSettings();
                experimentSettings.MaxExperimentTimeInSeconds = (uint)pfiJob.DefaultTrainTime +30;
      
                uint numberOfCVFolds = 4;
                experimentSettings.CacheDirectoryName = null;
                experimentSettings.Trainers.Clear();
                experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(pfiJob.TrainerId));
                experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;
                experimentSettings.CacheBeforeTrainer = CacheBeforeTrainer.On;

                MLContext mlContext = new MLContext();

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


                // Modify column inference results
                //inference.ColumnInformation.NumericColumnNames.Remove("FullTimeResult");
                //inference.ColumnInformation.CategoricalColumnNames.Add("FullTimeResult");


                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                IDataView trainDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\trainDataCsv-{pfiJob.PFIProccessingJobId}.csv");
                IDataView testDataView = loader.Load(@$"D:\FootballScorePrediction\Working-Directory\testDataCsv-{pfiJob.PFIProccessingJobId}.csv");


                for (int mainSeed = pfiJob.MainSeedUpTo; mainSeed < pfiJob.NoMainSeedsToTest; mainSeed++)
                {
                    MLContext mlSeedContext = new MLContext(seed: mainSeed);

                    pfiJob.MainSeedUpTo = mainSeed;
                    _pfiJobRepository.UpdatePFIJob(pfiJob);


                    CancellationToken cancelToken = new CancellationToken();

                    List<PFIJobSavedModel> mainSeedSavedModels = new List<PFIJobSavedModel>();

                    Parallel.For(0, pfiJob.NoSeedsToTest, new ParallelOptions { MaxDegreeOfParallelism = pfiJob.MainSeedTestMaxParalellThreads, CancellationToken = cancelToken }, (seed) =>
                    {
                        List<List<double>> existingSeedSaves = new List<List<double>>();

                        var seededTrainData = mlSeedContext.Data.ShuffleRows(trainDataView, seed: seed, shuffleSource: false);
                        var seededTestData = mlSeedContext.Data.ShuffleRows(testDataView, seed: seed, shuffleSource: false);

                        CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlSeedContext.Auto()
                        .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: seededTrainData, numberOfCVFolds, pfiJob.LabelName);

                        CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;

                        IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTrainData);
                        IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTestData);

                        MulticlassClassificationMetrics trainMetrics = mlSeedContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: pfiJob.LabelName);
                        MulticlassClassificationMetrics testMetrics = mlSeedContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: pfiJob.LabelName);

                        double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy + testMetrics.MacroAccuracy + trainMetrics.MacroAccuracy) / 3.0;

                        double median = GetMedian(new double[] { bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy, trainMetrics.MacroAccuracy });

                        var unixTimeSeconds = new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();

                        var minSaveScore = ((double)pfiJob.PFITest.MinSaveScore / 100.00) * 96.5;

                       bool saveModel =  (trainMetrics.MacroAccuracy >= pfiJob.MinSaveScore && bestRun.Results.First().ValidationMetrics.MacroAccuracy >= pfiJob.MinSaveScore  && testMetrics.MacroAccuracy >= pfiJob.MinSaveScore);

                        var seedResult = new List<double> { average, trainMetrics.MacroAccuracy, bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy };
                        bool exists = existingSeedSaves.Any(b => b.OrderBy(x => x).SequenceEqual(seedResult.OrderBy(x => x)));


                        var output = $"Main Seed: {mainSeed} - Seed: {seed} Overall Avg: {average} - Median: {median} - Train: {trainMetrics.MacroAccuracy} - Validation: {bestRun.Results.First().ValidationMetrics.MacroAccuracy} - Test: {testMetrics.MacroAccuracy}";
                        if (saveModel) { output += "- Model Saved"; }
                        System.Diagnostics.Debug.WriteLine(output);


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

                        if ((saveModel))
                        {
                            try
                            {
                                PFIJobSavedModel model = new PFIJobSavedModel();
                                model.OverallAccuracy = Math.Round(average, 4);
                                model.OverallMedianAccuracy = Math.Round(median, 4);
                                model.TrainAccuracy = Math.Round(trainMetrics.MacroAccuracy, 4);
                                model.ValidationAccuracy = Math.Round(bestRun.Results.First().ValidationMetrics.MacroAccuracy, 4);
                                model.TestAccuracy = Math.Round(testMetrics.MacroAccuracy, 4);
                                model.MainSeed = mainSeed;
                                model.Seed = seed;
                                model.ModelName = $"{pfiJob.OutCome}-SeedTest-Average{model.OverallAccuracy} -Train-{model.TrainAccuracy}-Validation{model.ValidationAccuracy}-Test{model.TestAccuracy}-Excluded{pfiJob.TestSeasonId}-TrainingTime{pfiJob.DefaultTrainTime}-Main-seed{mainSeed}-seed{seed}-{unixTimeSeconds}.zip";
                                model.ModelPath = $"{pfiJob.TestDirectoryPath}\\{ model.ModelName}";
                                model.Type = "Seed-Test";
                                model.PFIProccessingJobId = pfiJob.PFIProccessingJobId;
                                model.ProccessingTime = pfiJob.DefaultTrainTime;
                                model.LabelName = pfiJob.LabelName;
                                model.StoredProcedureName = pfiJob.StoredProcedureName;
                                model.Outcome = pfiJob.OutCome;

                                if (!File.Exists(model.ModelPath))
                                {
                                    using (FileStream fs = File.Create(model.ModelPath)) mlSeedContext.Model.Save(bestRun.Results.First().Model, trainDataView.Schema, fs);
                                    model.PFIProccessingJobId = pfiJob.PFIProccessingJobId;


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
                                Log.Error("Job:{0} - PFI Seed Test - Error saving model: {1} ", pfiProccessingjobId, ex);
                            }
                        }

                    });

                  

                        _savedResultModelRepository.AddSavedModels(mainSeedSavedModels);
                        mainSeedSavedModels.Clear();
                  

                    Log.Information("Job:{0} - PFI Seed Test - Main Seed {1} Done", pfiProccessingjobId, mainSeed);
                }
            try
            {
                pfiJob.MainSeedTestCompleted = true;
                _pfiJobRepository.UpdatePFIJob(pfiJob);
                }
                catch (Exception ex)
                {
                    var error = ex;
                    var teser = pfiJob;
                }

                Log.Information("Job:{0} - PFI Seed Test Finished", pfiProccessingjobId);
            }


            return pfiJob;
        }




        [Queue("alienware-dev")]
        public PFIProccessingJob RunPFIFineTuneTest(int pFIProccessingJobId, PerformContext context)
        {
            var pfiJob = _pfiJobRepository.GetPfiProccessingJobById(pFIProccessingJobId);

            if (pfiJob == null)
            {
                BackgroundJob.Delete(context.BackgroundJob.Id);
            }
            else
            {

                pfiJob.FineTuneTestStartedAt = DateTime.Now;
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

            

                    var experimentSettings = new MulticlassExperimentSettings();

                    uint numberOfCVFolds = 4;
                    experimentSettings.CacheDirectoryName = null;
                    experimentSettings.Trainers.Clear();
                    experimentSettings.Trainers.Add(_mlHelpers.GetTrainer(pfiJob.TrainerId));
                    experimentSettings.OptimizingMetric = MulticlassClassificationMetric.MacroAccuracy;
                    experimentSettings.CacheBeforeTrainer = CacheBeforeTrainer.On;

                    var noToTestEitherSideByPercent = (int)Math.Ceiling(((double)pfiJob.PFITest.BestFeatures.Split(",").Count() / 100) * 20); //need to add logic here if 1000 features 200 either side too much
                    var noToTestEitherSideMaximum = 15; //need to add logic here. What if 20 exceeds no either side?
                    var noToTestEitherSide = noToTestEitherSideMaximum;

                    var startFeaturePosition = pfiJob.PFITest.PeakFeaturePosition - noToTestEitherSide;
                   var finishFeaturePosition = pfiJob.PFITest.PeakFeaturePosition + noToTestEitherSide;
                   // finishFeaturePosition = finishFeaturePosition <= featuresToTest.Count() ? finishFeaturePosition : featuresToTest.Count(); //ensure don't exceed max no features


                   var startTrainingTime = pfiJob.DefaultTrainTime;
                   var finishTrainingTime = pfiJob.DefaultTrainTime + 30;

                    MLContext mlContext = new MLContext();

                    var untestedSavedModels = pfiJob.PFIJobSavedModels.Where(x => x.Type == "Seed-Test" && x.PFIProccessingJobId == pFIProccessingJobId && x.FineTuneTested == false).ToList();


                    foreach (var savedModel in untestedSavedModels.Where(x => x.FineTuneTested == false).OrderByDescending(x => x.PFIJobSavedModelId))
                    {

                        int seed = savedModel.MainSeed;
                        MLContext mlSeedContext = new MLContext(seed: seed);
                        List<PFIJobSavedModel> fineTuneSavedModels = new List<PFIJobSavedModel>();

                        //test either side of pfi feature position
                        for (int i = startFeaturePosition; i <= finishFeaturePosition; i++) // start 20 percent before peak feature and ten after
                        {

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


                            var currentFeature = bestPFIFeaturesToTest[i - 1];

                            var seededTrainData = mlSeedContext.Data.ShuffleRows(trainDataView, seed: savedModel.Seed, shuffleSource: false);
                            var seededTestData = mlSeedContext.Data.ShuffleRows(testDataView, seed: savedModel.Seed, shuffleSource: false);

                        //var trainTime = savedModel.ProccessingTime ;
                        ////test either side of default train time
                        for (int trainTime = startTrainingTime; trainTime <= finishTrainingTime; trainTime += 15)
                        {
                            experimentSettings.MaxExperimentTimeInSeconds = (uint)trainTime;

                                List<List<double>> existingSeedSaves = new List<List<double>>();

                                CrossValidationExperimentResult<MulticlassClassificationMetrics> experimentResult = mlSeedContext.Auto()
                                .CreateMulticlassClassificationExperiment(experimentSettings).Execute(trainData: seededTrainData, numberOfCVFolds, pfiJob.LabelName);

                                CrossValidationRunDetail<MulticlassClassificationMetrics> bestRun = experimentResult.BestRun;

                                IDataView trainDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTrainData);
                                IDataView testDataViewWithBestScore = bestRun.Results.First().Model.Transform(seededTestData);

                                MulticlassClassificationMetrics trainMetrics = mlSeedContext.MulticlassClassification.Evaluate(trainDataViewWithBestScore, labelColumnName: pfiJob.LabelName);
                                MulticlassClassificationMetrics testMetrics = mlSeedContext.MulticlassClassification.Evaluate(testDataViewWithBestScore, labelColumnName: pfiJob.LabelName);

                                double average = (bestRun.Results.First().ValidationMetrics.MacroAccuracy + testMetrics.MacroAccuracy + trainMetrics.MacroAccuracy) / 3.0;

                                double median = GetMedian(new double[] { bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy, trainMetrics.MacroAccuracy });

                                var unixTimeSeconds = new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();

                                var derp = bestRun.Results.First().ValidationMetrics.MacroAccuracy;

                                bool saveModel = Math.Round(average, 4) >= savedModel.OverallAccuracy
                                // && Math.Round(trainMetrics.MacroAccuracy, 4) >= savedModel.TrainAccuracy
                                 && Math.Round(bestRun.Results.First().ValidationMetrics.MacroAccuracy, 4) >= savedModel.ValidationAccuracy
                                 && Math.Round(testMetrics.MacroAccuracy, 4) >= savedModel.TestAccuracy;

                                var seedResult = new List<double> { average, trainMetrics.MacroAccuracy, bestRun.Results.First().ValidationMetrics.MacroAccuracy, testMetrics.MacroAccuracy };
                                bool exists = existingSeedSaves.Any(b => b.OrderBy(x => x).SequenceEqual(seedResult.OrderBy(x => x)));

                                var output = $"Time: {trainTime} - Feature {currentFeature} position ({i}) - (Overall Avg: {average} Saved: ({savedModel.OverallAccuracy})) - (Train: {trainMetrics.MacroAccuracy} Saved: ({savedModel.TrainAccuracy})) - (Validation: {bestRun.Results.First().ValidationMetrics.MacroAccuracy} Saved: ({savedModel.ValidationAccuracy})) - (Test: {testMetrics.MacroAccuracy} Saved: ({savedModel.TestAccuracy}))";
                              
                                var potentialModelName = $"{pfiJob.LabelName}-FineTuneTest-Average{Math.Round(average, 4)}-Train-{Math.Round(trainMetrics.MacroAccuracy, 4)}-Validation{Math.Round(bestRun.Results.First().ValidationMetrics.MacroAccuracy, 4)}-Test{Math.Round(testMetrics.MacroAccuracy, 4)}-Excluded{pfiJob.TestSeasonId}-Main-seed{savedModel.MainSeed}-seed{savedModel.Seed}-{savedModel.PFIJobSavedModelId}.zip";
                                var potentialModelPath = $"{pfiJob.TestDirectoryPath}\\{potentialModelName}";


                                if (saveModel && !File.Exists(potentialModelPath))
                                {
                                    try
                                    {
                                        PFIJobSavedModel model = new PFIJobSavedModel();
                                        model.OverallAccuracy = Math.Round(average, 4);
                                        model.TrainAccuracy = Math.Round(trainMetrics.MacroAccuracy, 4);
                                        model.ValidationAccuracy = Math.Round(bestRun.Results.First().ValidationMetrics.MacroAccuracy, 4);
                                        model.TestAccuracy = Math.Round(testMetrics.MacroAccuracy, 4);
                                        model.MainSeed = savedModel.MainSeed;
                                        model.Seed = savedModel.Seed;
                                        model.FineTuneFeature = currentFeature;
                                        model.ProccessingTime = trainTime;
                                        model.ModelName = potentialModelName;
                                        //$"Result-FineTuneTest-Average{model.OverallAccuracy}-Train-{model.TrainAccuracy}-Validation{model.ValidationAccuracy}-Test{model.TestAccuracy}-Excluded{pfiJob.TestSeasonId}-Main-seed{savedModel.MainSeed}-seed{savedModel.Seed}-{savedModel.PFIJobSavedResultModelId}.zip";
                                        model.ModelPath = potentialModelPath;
                                        //$"{pfiJob.TestDirectoryPath}\\{model.ModelName}";
                                        model.Type = "Fine-Tune";
                                        model.PFIProccessingJobId = pfiJob.PFIProccessingJobId;
                                        model.LabelName = pfiJob.LabelName;
                                        model.StoredProcedureName = pfiJob.StoredProcedureName;
                                        model.Outcome = pfiJob.OutCome;

                                    if (!File.Exists(model.ModelPath))
                                        {
                                            using (FileStream fs = File.Create(model.ModelPath)) mlSeedContext.Model.Save(bestRun.Results.First().Model, trainDataView.Schema, fs);
                                            model.PFIProccessingJobId = pfiJob.PFIProccessingJobId;

                                            using (var stream = new MemoryStream())
                                            {
                                                mlSeedContext.Model.Save(bestRun.Results.First().Model, trainDataView.Schema, stream);
                                                model.Model = stream.ToArray();
                                            }

                                            fineTuneSavedModels.Add(model);
                                        }

                                    output += "- Model Saved"; 
                                    
                                }
                                    catch (Exception ex)
                                    {
                                        Log.Error("Job:{0} - PFI Seed Test - Error saving model: {1} ", pFIProccessingJobId, ex);
                                    }
                                }
                            System.Diagnostics.Debug.WriteLine(output);
                        }
                        }

                        savedModel.FineTuneTested = true;
                        _savedResultModelRepository.UpdateSavedModel(savedModel);
                        _savedResultModelRepository.AddSavedModels(fineTuneSavedModels);
                        fineTuneSavedModels.Clear();
                    }

                    pfiJob.FineTuneTestCompleted = true;
                    _pfiJobRepository.UpdatePFIJob(pfiJob);
              
            }
            return pfiJob;
        }


  


        protected virtual bool IsFileLocked(FileInfo file)
        {
            try
            {
                using (FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    stream.Close();
                }
            }
            catch (IOException)
            {
                //the file is unavailable because it is:
                //still being written to
                //or being processed by another thread
                //or does not exist (has already been processed)
                return true;
            }

            //file is not locked
            return false;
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

    }


    public class MLContextWrapper : IDisposable
    {
        private MLContext mlContext;

        public MLContextWrapper(int seed)
        {
            mlContext = new MLContext(seed: seed);
        }

        public MLContext MLContext => mlContext;

        public void Dispose()
        {
            // You can add any cleanup logic here if necessary.
            mlContext = null;
        }
    }


}
