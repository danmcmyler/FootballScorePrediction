using Dapper;
using FootballScorePrediction.Data.Local.Context;
using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Data.Local.IRepos;
using FootballScorePrediction.Services.Dtos.OddsPortal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.Repos
{
    public class OddsPortalRepository : IOddsPortalRepository
    {
        private readonly IConfiguration configuration;
        private readonly FootballScorePredictionContext _dbContext;

        public OddsPortalRepository(IConfiguration configuration, FootballScorePredictionContext dbContext)
        {
            this.configuration = configuration;
            _dbContext = dbContext;
        }




        public OddsPortalMatch AddOddsPortalMatch(OddsPortalMatch match)
        {

            try
            {

                _dbContext.Add(match);

                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"An error occurred: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return match;
        }

        public List<OddsPortalMatch> GetAllMatches()
        {
            return _dbContext.OddsPortalMatches.AsNoTracking().ToList();
        }

        public List<OddsPortalBookMaker> GetBookies()
        {
            List<OddsPortalBookMaker> bookies = new List<OddsPortalBookMaker>();
            bookies =  _dbContext.BookMakers.ToList();
            return bookies;
        }

        public void DeleteOddsPortalMatchById(int id)
        {
            try
            {
                var entity = GetById(id);
                _dbContext.OddsPortalMatches.Remove(entity);
                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                var derp = ex;
            }
        }

        public OddsPortalMatch GetById(int id)
        {

            return  _dbContext.OddsPortalMatches.Find(id);
        }


    }
}
