using Dapper;
using FootballScorePrediction.Data.Local.Context;
using FootballScorePrediction.Data.Local.Domain.ModelTesting;
using FootballScorePrediction.Data.Local.IRepos;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.Repos
{
    public class ModelTestingRepository : IModelTestingRepository
    {
        private readonly IConfiguration configuration;

        public ModelTestingRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task<List<AllStatsForResultTesting>> GetAllStatsForResultTestingByLeagueSeasonId(string leagueId, string seasonId)
        {
           
            var parameters = new DynamicParameters();
            parameters.Add("@LeagueId", leagueId);
            parameters.Add("@SeasonId", seasonId);

            using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();
                var result = connection.Query<AllStatsForResultTesting>("dbo.Sp_FD_AllStatsAllMatchesForResultTestingByLeagueAndSeason", new { leagueId, seasonId }, commandType: CommandType.StoredProcedure).ToList();

                return result;
            }

        }

        public async Task<List<dynamic>> GetDynamicStatsForTestingByStoredProcedureName(string storedProcedureName)
        {
            List<dynamic> result = new List<dynamic>();
            var parameters = new DynamicParameters();

            try
            {

                using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
                {
                    connection.Open();

                    var commandDefinition = new CommandDefinition(
                        storedProcedureName,
                        commandType: CommandType.StoredProcedure,
                        commandTimeout: 240 // timeout in seconds, so 4 minutes = 240 seconds
                    );

                    result = connection.Query<dynamic>(commandDefinition).ToList();

                }
            }
            catch (Exception ex)
            {
                var error = ex;
            }

            return result;
        }

        public async Task<List<AllStatsForResultTesting>> GetAllStatsForResultTestingByLeagueId(string leagueId)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@LeagueId", leagueId);

            using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();
                 var result = connection.Query<AllStatsForResultTesting>("dbo.Sp_FD_AllStatsAllMatchesForResultTestingByLeague", new { leagueId }, commandType: CommandType.StoredProcedure).ToList();

                return result;
            }

        }


        public async Task<List<AllStatsForGoalScoreTesting>> GetAllStatsForGoalScoreTestingByLeagueSeasonId(string leagueId, string seasonId)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@LeagueId", leagueId);
            parameters.Add("@SeasonId", seasonId);

            using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();
                var result = connection.Query<AllStatsForGoalScoreTesting>("dbo.Sp_FD_AllStatsAllMatchesForGoalScoreTestingByLeagueAndSeason", new { leagueId, seasonId }, commandType: CommandType.StoredProcedure).ToList();

                return result;
            }

        }

        public async Task<List<AllStatsForGoalScoreTesting>> GetAllStatsForGoalScoreTestingByLeagueId(string leagueId)
        {
            List<AllStatsForGoalScoreTesting> result = new List<AllStatsForGoalScoreTesting>();
            var parameters = new DynamicParameters();
            parameters.Add("@LeagueId", leagueId);

            try
            {

                using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
                {
                    connection.Open();
                    result = connection.Query<AllStatsForGoalScoreTesting>("dbo.Sp_FD_AllStatsAllMatchesForGoalScoreTestingByLeague", new { leagueId }, commandType: CommandType.StoredProcedure).ToList();

                    return result;
                }
            }
            catch (Exception ex)
            {
                var error = ex;
            }

            return result;
        }

        //public async Task<List<dynamic>> GetDynamicStatsForTestingByStoredProcedureName(string storedProcedureName)
        //{
        //    List<dynamic> result = new List<dynamic>();
        //    var parameters = new DynamicParameters();

        //    try
        //    {

        //        using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
        //        {
        //            connection.Open();

        //            var commandDefinition = new CommandDefinition(
        //                storedProcedureName,
        //                commandType: CommandType.StoredProcedure,
        //                commandTimeout: 240 // timeout in seconds, so 4 minutes = 240 seconds
        //            );

        //            result = connection.Query<dynamic>(commandDefinition).ToList();

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        var error = ex;
        //    }

        //    return result;
        //}
    }
}
