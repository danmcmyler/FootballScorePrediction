using Dapper;
using FootballScorePrediction.Data.Local.Context;
using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Data.Local.IRepos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.Repos
{
    public class PFIJobSavedResultModelRepository : Repository<PFIJobSavedModel>, IPFIJobSavedResultModelRepository
    {
        private readonly IConfiguration configuration;
        private readonly FootballScorePredictionContext _dbContext;

        public PFIJobSavedResultModelRepository(IConfiguration configuration, FootballScorePredictionContext dbContext) : base(dbContext)
        {
            this.configuration = configuration;
            _dbContext = dbContext;
        }


        public List<PFIJobSavedModel> GetUntestedModels()
        {
            List<PFIJobSavedModel> pfijobs = new List<PFIJobSavedModel>();
            try
            {
                pfijobs = _dbContext.PFIJobSavedModels
                    .Include(x => x.PFIProccessingJob).ToList()
                   //.Where(x => x.TestingInProgress == false && x.FullyTested == false && x.TestingFailed == false)
                   .ToList();
            }
            catch (Exception ex)
            {
                var error = ex;
            }

            return pfijobs;
        }

        public  PFIJobSavedModel  AddSavedModel(PFIJobSavedModel savedModel)
        {

            try
            {
                var pfiJob = _dbContext.PFIProccessingJobs.Where(x => x.PFIProccessingJobId == savedModel.PFIProccessingJobId).First();
                savedModel.PFIProccessingJob = pfiJob;
                 _dbContext.Add(savedModel);

                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                var derp = ex;
            }

            return savedModel;
        }

    

        public PFIJobSavedModel UpdateSavedModel(PFIJobSavedModel savedModel)
        {

            try
            {
                _dbContext.Update(savedModel);

                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                var derp = ex;
            }

            return savedModel;
        }

        public List<PFIJobSavedModel> AddSavedModels(List<PFIJobSavedModel> savedModels)
        {
            try
            {
                var pfiJob = _dbContext.PFIProccessingJobs.Where(x => x.PFIProccessingJobId == savedModels.First().PFIProccessingJobId).First();
              
                foreach(var savedModel in savedModels)
                {
                    savedModel.PFIProccessingJob = pfiJob;
                    _dbContext.Add(savedModel);
                }
                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                var derp = ex;
            }

            return savedModels;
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
