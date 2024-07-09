using Dapper;
using FootballScorePrediction.Data.Local.Context;
using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Data.Local.IRepos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.Repos
{
    public class PFIProccessingJobRepository : Repository<PFIProccessingJob>, IPFIProccessingJobRepository
    {
        private readonly IConfiguration configuration;
        private readonly FootballScorePredictionContext _dbContext;

        public PFIProccessingJobRepository(IConfiguration configuration, FootballScorePredictionContext dbContext) : base(dbContext)
        {
            this.configuration = configuration;
            _dbContext = dbContext;
        }

        public PFIProccessingJob UpdatePFIJob(PFIProccessingJob pfiJob)
        {

            try
            {
                _dbContext.Update(pfiJob);

                _dbContext.SaveChanges();
            } catch (Exception ex)
            {
                var derp = ex;
            }

            return pfiJob;
        }

        public PFIProccessingJob AddPFIJob(PFIProccessingJob pfiJob)
        {
            pfiJob.Trainer = _dbContext.Trainers.Where(x => x.TrainerId == pfiJob.TrainerId).FirstOrDefault();
            _dbContext.Add(pfiJob);
            _dbContext.SaveChanges();
            return pfiJob;
        }


        public  PFIProccessingJob GetPfiProccessingJobById(int id)
        {
            PFIProccessingJob pFIProccessingJob =  _dbContext.PFIProccessingJobs.Where(x => x.PFIProccessingJobId == id)
                 .Include(x => x.PFITest)
                 .Include(x => x.PFIJobSavedModels)
                .Include(x => x.Trainer).FirstOrDefault();

            return pFIProccessingJob;
        }



        ////public dynamic GetFeaturesByStoredProcedure(string storedProcedureName)
        ////{

        ////    var sql = $"EXECUTE {storedProcedureName}";
        ////    using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
        ////    {
        ////        connection.Open();
        ////        var result = connection.Query<dynamic>(sql);
        ////        return result;
        ////    }

        ////}

    }
}
