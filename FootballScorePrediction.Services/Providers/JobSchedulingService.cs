using AutoMapper;
using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Data.Local.IRepos;
using FootballScorePrediction.Services.Interfaces;
using FootballScorePrediction.Services.Ml.Dtos;
using FootballScorePrediction.Services.Ml.Interfaces;
using FootballScorePrediction.Services.Ml.Providers;
using Hangfire;
using Hangfire.Storage;
using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Providers
{
    public class JobSchedulingService : IJobSchedulingService
    {
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IFeatureTestingService _featureTestingService;
        private readonly IModelTrainingService _modelTrainingService;
        private readonly IModelTestingService _modelTestingService;
        private readonly IBackgroundJobClient _backgroundJobClient;

        private readonly IPFIProccessingJobRepository _dataSetTrainingJobRepository;
       
        public JobSchedulingService(IConfiguration configuration, IMapper mapper, IPFIProccessingJobRepository dataSetTrainingJobRepository, IFeatureTestingService featureTestingService, IModelTrainingService modelTrainingService, IModelTestingService modelTestingService, IBackgroundJobClient backgroundJobClient)
        {
            _mapper = mapper;
            _configuration = configuration;
            _backgroundJobClient = backgroundJobClient;
            _featureTestingService = featureTestingService;
            _modelTrainingService = modelTrainingService;
            _modelTestingService = modelTestingService;
            _dataSetTrainingJobRepository = dataSetTrainingJobRepository;
        }


         
        public async Task InitializeJobs()
        {

            //await _modelTestingService.FullyTestUntestedSavedGoalScoreModelsFromStoredProcedure(null);







            //string serverInstance = _configuration["AppSettings:ServerInstance"];


            PFIProccessingJob testPfiJob = new PFIProccessingJob
            {
                LabelName = "Team2CleanSheet",
                StoredProcedureName = "OP_Team2CleanSheet_Stats_Train_WithShots",
                TestDirectoryPath = @$"D:\FootballScorePrediction\Working-Directory\Team2CleanSheetWithShots",
                PFIIterations = 3,
                NoMainSeedsToTest = 5,
                NoSeedsToTest = 5,
                DefaultTrainTime = 10,
                TrainerId = 3,
                LeagueId = "E0",
                BlindTestSeasonId = "2223",
                TestSeasonId = "1819",
                IgnoreSeasonId = "2021",
                Name = "Odds Portal New Stats Team2CleanSheet",
                Description = "Odds Portal New Stats Team2CleanSheet",
                PfiTrainerId = 2,
                MinSaveScorePercentIncrease = 0.001, //1 percent increase,
                TopFeatureSecondsToTest = 15,
                NoTimesTestTopFeature = 10,
                FineTuneTestPercentEitherSide = 4,
                //FineTuneMaxParalellThreads = 4,
                MainSeedTestMaxParalellThreads = 2,
                MinSaveScore = 0.60,
                OutCome = "NA",
            };

            //PFIProccessingJob testPfiJob = new PFIProccessingJob
            //{
            //    LabelName = "GoalScore",
            //    StoredProcedureName = "OP_GoalScore_Stats_Train_CleanSheet",
            //    TestDirectoryPath = @$"D:\FootballScorePrediction\Working-Directory\OddsPortalStatsGoalsScoreWithCleansheet",
            //    PFIIterations = 3,
            //    NoMainSeedsToTest = 20,
            //    NoSeedsToTest = 20,
            //    DefaultTrainTime = 30,
            //    TrainerId = 3,
            //    LeagueId = "E0",
            //    BlindTestSeasonId = "2223",
            //    TestSeasonId = "1819",
            //    IgnoreSeasonId = "",
            //    Name = "Odds Portal New Stats Goalscore CleanSheet",
            //    Description = "Odds Portal New Stats Goalscore CleanSheet",
            //    PfiTrainerId = 3,
            //    MinSaveScorePercentIncrease = 0.001, //1 percent increase,
            //    TopFeatureSecondsToTest = 15,
            //    NoTimesTestTopFeature = 10,
            //    FineTuneTestPercentEitherSide = 4,
            //    //FineTuneMaxParalellThreads = 4,
            //    MainSeedTestMaxParalellThreads = 2,
            //    MinSaveScore = 0.15,
            //    OutCome = "NA",
            //};

            //PFIProccessingJob testPfiJob = new PFIProccessingJob
            //{
            //    LabelName = "FullTimeResult",
            //    StoredProcedureName = "OP_Result_Stats_Train",
            //    TestDirectoryPath = @$"D:\FootballScorePrediction\Working-Directory\OPNewStatsResultWhitepaper",
            //    PFIIterations = 200,
            //    NoMainSeedsToTest = 50,
            //    NoSeedsToTest = 50,
            //    DefaultTrainTime = 60,
            //    TrainerId = 2,
            //    LeagueId = "E0",
            //    BlindTestSeasonId = "2223",
            //    TestSeasonId = "1819",
            //    IgnoreSeasonId = "",
            //    Name = "OP New Stats Result",
            //    Description = "OP New Stats Result",
            //    PfiTrainerId = 9,
            //    MinSaveScorePercentIncrease = 0.001, //1 percent increase,
            //    TopFeatureSecondsToTest = 30,
            //    NoTimesTestTopFeature = 10,
            //    FineTuneTestPercentEitherSide = 5,
            //    //FineTuneMaxParalellThreads = 4,
            //    MainSeedTestMaxParalellThreads = 2,
            //    MinSaveScore = 0.52,
            //    OutCome = "R",
            //};

            //  await _dataSetTrainingJobRepository.Create(testPfiJob);



            //start model testing reccuring job
            //RecurringJob.AddOrUpdate<ModelTestingService>($"FullyTestModels-{serverInstance}", f => f.FullyTestUntestedSavedResultModels(null), "*/45 * * * * *");
            //RecurringJob.AddOrUpdate<ModelTestingService>($"FullyTestModels-{serverInstance}", f => f.FullyTestUntestedSavedGoalScoreModels(null), "*/45 * * * * *");

            var unstartedJobs = _dataSetTrainingJobRepository.GetAll().Where(x => x.PFITestStartedAt == new DateTime()).ToList();
            //var unstartedJobs = _dataSetTrainingJobRepository.GetAll().Where(x => x.PFIProccessingJobId == 4185).ToList(); //need to fix this can not use pfi test as a test as if it's failed will keep adding 

            //var unstartedJobs = _dataSetTrainingJobRepository.GetAll().Where(x => x.PFIProccessingJobId == 3168).ToList();
            //List<PFIProccessingJob> unstartedJobs = null;
            ////jobs that have yet to start at all
            foreach (var pfiJob in unstartedJobs)
            {
                var pfiJobId = BackgroundJob.Enqueue<FeatureTestingService>(f => f.PFITest(pfiJob.PFIProccessingJobId, null));

                var pfiBestTrainerJobId = BackgroundJob.ContinueJobWith<FeatureTestingService>(pfiJobId, f => f.GetBestTrainer(pfiJob.PFIProccessingJobId));

                var pfiTrainingTimeJobId = BackgroundJob.ContinueJobWith<FeatureTestingService>(pfiBestTrainerJobId, f => f.GetOptimumTrainingTime(pfiJob.PFIProccessingJobId));

                var pfiBestTestseasonJobId = BackgroundJob.ContinueJobWith<FeatureTestingService>(pfiTrainingTimeJobId, f => f.GetBestTestSeason(pfiJob.PFIProccessingJobId));

                var pfiTopFeatureJobId = BackgroundJob.ContinueJobWith<FeatureTestingService>(pfiBestTestseasonJobId, f => f.GetPFITopFeature(pfiJob.PFIProccessingJobId, null));
                // var pfiTopFeatureJobId = BackgroundJob.Enqueue<FeatureTestingService>(f => f.GetPFITopFeature(3168, null));

                var pfiSeedTestJobId = BackgroundJob.ContinueJobWith<ModelTrainingService>(pfiTopFeatureJobId, f => f.RunPFISeedTest(pfiJob.PFIProccessingJobId, null));
                // var pfiSeedTestJobId = BackgroundJob.Enqueue<ModelTrainingService>(f => f.RunPFISeedTest(4185, null));

                var pfiFineTuneTestJobId = BackgroundJob.ContinueJobWith<ModelTrainingService>(pfiSeedTestJobId, f => f.RunPFIFineTuneTest(pfiJob.PFIProccessingJobId, null));
            }

            //var pfiBestTrainerJobId = BackgroundJob.Enqueue<FeatureTestingService>(f => f.GetBestTrainer(1058));
            //var pfiTrainingTimeJobId = BackgroundJob.ContinueJobWith<FeatureTestingService>(pfiBestTrainerJobId, f => f.GetOptimumTrainingTime(1058));
            //var pfiBestTestseasonJobId = BackgroundJob.ContinueJobWith<FeatureTestingService>(pfiTrainingTimeJobId, f => f.GetBestTestSeason(1058));
            //var pfiTopFeatureJobId = BackgroundJob.ContinueJobWith<FeatureTestingService>(pfiBestTestseasonJobId, f => f.GetPFITopFeature(1058, null));
            //var pfiSeedTestJobId = BackgroundJob.Enqueue<ModelTrainingService>(f => f.RunPFISeedTest(1100, null));
            //var pfiFineTuneTestJobId = BackgroundJob.ContinueJobWith<ModelTrainingService>(pfiSeedTestJobId, f => f.RunPFIFineTuneTest(1100, null));

            // var pfiFineTuneTestJobId = _modelTrainingService.RunPFIFineTuneTest(2, null);

        }


        private bool IsJobInHangfire(string jobId)
        {
            using (var connection = JobStorage.Current.GetConnection())
            {
                if (connection.GetRecurringJobs().Where(x => x.Id == jobId).Count() == 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }


    }
}
